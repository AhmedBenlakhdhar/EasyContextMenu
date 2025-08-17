namespace PixeLadder.EasyContextMenu
{
    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.EventSystems;
    using UnityEngine.UI;

    public class ContextMenuManager : MonoBehaviour
    {
        public static ContextMenuManager Instance;

        [Header("Prefabs")]
        [SerializeField] private RectTransform menuContainerPrefab;
        [SerializeField] private ButtonMenuItem buttonPrefab;
        [SerializeField] private SubmenuMenuItem submenuPrefab;
        [SerializeField] private RectTransform separatorPrefab;
        [SerializeField] private RectTransform horizontalGroupPrefab;
        [Header("Animation")]
        [SerializeField] private float appearDuration = 0.1f;

        public ButtonMenuItem PressedItem { get; private set; }

        private EventSystem eventSystem;
        private List<MenuContainer> activeMenus = new List<MenuContainer>();

        private void Awake()
        {
            if (Instance == null) { Instance = this; } else { Destroy(gameObject); }
            eventSystem = FindFirstObjectByType<EventSystem>();
        }

        private void Update()
        {
            if (activeMenus.Count == 0 && PressedItem == null) return;

            // --- THIS IS THE NEW, ROBUST MOUSE UP HANDLER ---
            if (PressedItem != null && (Input.GetMouseButtonUp(0) || Input.GetMouseButtonUp(1)))
            {
                PointerEventData pointerData = new PointerEventData(eventSystem) { position = Input.mousePosition };
                List<RaycastResult> results = new List<RaycastResult>();
                EventSystem.current.RaycastAll(pointerData, results);

                ButtonMenuItem originalPressedItem = PressedItem;
                ClearPressedState();

                if (results.Count > 0)
                {
                    GameObject hitObject = results[0].gameObject;

                    SubmenuMenuItem submenuTarget = hitObject.GetComponentInParent<SubmenuMenuItem>();
                    if (submenuTarget != null)
                    {
                        submenuTarget.OnPointerEnter(pointerData);
                        return;
                    }

                    ButtonMenuItem buttonTarget = hitObject.GetComponentInParent<ButtonMenuItem>();
                    if (buttonTarget != null)
                    {
                        if (buttonTarget == originalPressedItem)
                        {
                            // If we released over the original button, it's a click.
                            buttonTarget.ExecuteClick();
                        }
                        else
                        {
                            // If we released over a DIFFERENT button, it's a hover.
                            buttonTarget.OnPointerEnter(pointerData);
                        }
                        return;
                    }
                }
            }

            if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
            {
                if (!IsPointerOverAnyActiveMenu()) { CloseAllMenus(); return; }
            }
        }

        private bool IsPointerOverAnyActiveMenu()
        {
            PointerEventData pointerData = new PointerEventData(eventSystem) { position = Input.mousePosition };
            List<RaycastResult> results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(pointerData, results);
            foreach (var result in results) { foreach (var menu in activeMenus) { if (menu != null && result.gameObject.transform.IsChildOf(menu.transform)) return true; } }
            return false;
        }

        public void SetPressedItem(ButtonMenuItem item)
        {
            PressedItem = item;
            foreach (var menu in activeMenus)
            {
                if (menu == null) continue;
                foreach (var button in menu.GetComponentsInChildren<ButtonMenuItem>(true)) { if (button != item) button.SetInteractable(false); }
                foreach (var submenu in menu.GetComponentsInChildren<SubmenuMenuItem>(true)) { submenu.SetInteractable(false); }
            }
        }

        public void ClearPressedState()
        {
            PressedItem?.OnPointerUpAsButton();
            PressedItem = null;
            foreach (var menu in activeMenus)
            {
                if (menu == null) continue;
                foreach (var button in menu.GetComponentsInChildren<ButtonMenuItem>(true)) { button.SetInteractable(true); }
                foreach (var submenu in menu.GetComponentsInChildren<SubmenuMenuItem>(true)) { submenu.SetInteractable(true); }
            }
        }

        public void ShowMenu(List<MenuAction> actions, Vector2 screenPosition)
        { /* Unchanged */
            StopAllCoroutines();
            CloseAllMenus();
            StartCoroutine(CreateAndPositionMenu(actions, screenPosition, 0, null));
        }

        public void OnButtonHovered(int itemDepth)
        { /* Unchanged */
            CloseMenusFromDepth(itemDepth);
        }

        public void OnSubmenuTriggerHovered(SubmenuMenuItem trigger, int itemDepth)
        { /* Unchanged */
            if (itemDepth < activeMenus.Count && activeMenus[itemDepth] != null && activeMenus[itemDepth].GetTrigger() == trigger) { CloseMenusFromDepth(itemDepth + 1); return; }
            StopAllCoroutines();
            CloseMenusFromDepth(itemDepth);
            StartCoroutine(CreateAndPositionMenu(trigger.GetAction().subActions, Vector2.zero, itemDepth, trigger));
        }

        private IEnumerator CreateAndPositionMenu(List<MenuAction> actions, Vector2 screenPosition, int depth, SubmenuMenuItem trigger = null)
        { /* Unchanged */
            RectTransform menuRect = Instantiate(menuContainerPrefab, transform);
            MenuContainer menuContainer = menuRect.GetComponent<MenuContainer>();
            if (activeMenus.Count <= depth) activeMenus.Add(menuContainer);
            else activeMenus[depth] = menuContainer;
            if (trigger != null) { menuContainer.SetTrigger(trigger); }
            var canvasGroup = menuRect.GetComponent<CanvasGroup>();
            if (canvasGroup != null) { canvasGroup.alpha = 0; canvasGroup.blocksRaycasts = false; }
            PopulateMenu(menuRect, actions, depth);
            yield return WaitForLayoutStabilization(menuRect);
            if (menuRect == null) yield break;
            FitAllChildrenToParent(menuRect);
            if (trigger != null) { PositionSubmenu(menuRect, trigger.GetComponent<RectTransform>()); }
            else { PositionMainMenu(menuRect, screenPosition); }
            StartCoroutine(FadeAndScaleIn(menuRect, canvasGroup));
        }

        private IEnumerator FadeAndScaleIn(RectTransform menuRect, CanvasGroup canvasGroup)
        { /* Unchanged */
            if (menuRect == null || canvasGroup == null) yield break;
            menuRect.localScale = new Vector3(1, 0, 1);
            canvasGroup.alpha = 0;
            canvasGroup.blocksRaycasts = true;
            float time = 0;
            while (time < appearDuration)
            {
                if (menuRect == null) yield break;
                float scaleY = Mathf.Lerp(0, 1, time / appearDuration);
                menuRect.localScale = new Vector3(1, scaleY, 1);
                canvasGroup.alpha = Mathf.Lerp(0, 1, time / appearDuration);
                time += Time.unscaledDeltaTime;
                yield return null;
            }
            if (menuRect != null) { menuRect.localScale = Vector3.one; canvasGroup.alpha = 1; }
        }

        private IEnumerator WaitForLayoutStabilization(RectTransform rect)
        { /* Unchanged */
            if (rect == null) yield break;
            Vector2 lastSize = rect.rect.size;
            int safetyCounter = 0;
            const int maxFramesToWait = 10;
            while (safetyCounter < maxFramesToWait)
            {
                yield return new WaitForEndOfFrame();
                if (rect == null) yield break;
                Vector2 currentSize = rect.rect.size;
                if (currentSize == lastSize) { yield break; }
                lastSize = currentSize;
                safetyCounter++;
            }
        }

        private void PositionMainMenu(RectTransform menuRect, Vector2 screenPosition)
        { /* Unchanged */
            float menuWidth = menuRect.rect.width;
            float menuHeight = menuRect.rect.height;
            bool offRight = screenPosition.x + menuWidth > Screen.width;
            bool offBottom = screenPosition.y - menuHeight < 0;
            float pivotX = offRight ? 1f : 0f;
            float pivotY = offBottom ? 0f : 1f;
            menuRect.pivot = new Vector2(pivotX, pivotY);
            menuRect.position = screenPosition;
        }

        private void PositionSubmenu(RectTransform menuRect, RectTransform triggerRect)
        { /* Unchanged */
            Vector3[] triggerCorners = new Vector3[4];
            triggerRect.GetWorldCorners(triggerCorners);
            float menuWidth = menuRect.rect.width;
            float menuHeight = menuRect.rect.height;
            Vector2 triggerTopRight = triggerCorners[2];
            Vector2 triggerBottomRight = triggerCorners[3];
            Vector2 triggerTopLeft = triggerCorners[1];
            Vector2 triggerBottomLeft = triggerCorners[0];
            bool offRight = triggerTopRight.x + menuWidth > Screen.width;
            bool offBottom = triggerTopRight.y - menuHeight < 0;
            if (!offRight && !offBottom) { menuRect.pivot = new Vector2(0, 1); menuRect.position = triggerTopRight; }
            else if (offRight && !offBottom) { menuRect.pivot = new Vector2(1, 1); menuRect.position = triggerTopLeft; }
            else if (!offRight && offBottom) { menuRect.pivot = new Vector2(0, 0); menuRect.position = triggerBottomRight; }
            else { menuRect.pivot = new Vector2(1, 0); menuRect.position = triggerBottomLeft; }
        }

        private void PopulateMenu(RectTransform menuContainer, List<MenuAction> actions, int depth)
        { /* Unchanged */
            foreach (var action in actions)
            {
                switch (action.type)
                {
                    case MenuItemType.Button:
                        Instantiate(buttonPrefab, menuContainer).Setup(action, this, depth + 1);
                        break;
                    case MenuItemType.SubmenuTrigger:
                        Instantiate(submenuPrefab, menuContainer).Setup(action, this, depth + 1);
                        break;
                    case MenuItemType.Separator:
                        Instantiate(separatorPrefab, menuContainer);
                        break;
                    case MenuItemType.HorizontalGroup:
                        RectTransform hGroup = Instantiate(horizontalGroupPrefab, menuContainer);
                        PopulateMenu(hGroup, action.subActions, depth);
                        break;
                }
            }
        }

        private void FitAllChildrenToParent(RectTransform parentMenu)
        { /* Unchanged */
            float parentWidth = parentMenu.rect.width;
            float padding = 0;
            if (parentMenu.TryGetComponent<LayoutGroup>(out var layoutGroup)) { padding = layoutGroup.padding.left + layoutGroup.padding.right; }
            float targetChildWidth = parentWidth - padding;
            for (int i = 0; i < parentMenu.childCount; i++)
            {
                var child = parentMenu.GetChild(i) as RectTransform;
                if (child != null && (child.GetComponent<ButtonMenuItem>() != null || child.GetComponent<SubmenuMenuItem>() != null || child.GetComponent<HorizontalLayoutGroup>() != null))
                {
                    child.sizeDelta = new Vector2(targetChildWidth, child.sizeDelta.y);
                }
            }
        }

        public void CloseMenusFromDepth(int depth)
        { /* Unchanged */
            for (int i = activeMenus.Count - 1; i >= depth; i--)
            {
                if (activeMenus[i] != null)
                {
                    activeMenus[i].GetTrigger()?.ForceUnhighlight();
                    Destroy(activeMenus[i].gameObject);
                }
                activeMenus.RemoveAt(i);
            }
        }

        public void CloseAllMenus()
        {
            CloseMenusFromDepth(0);
        }
    }
}