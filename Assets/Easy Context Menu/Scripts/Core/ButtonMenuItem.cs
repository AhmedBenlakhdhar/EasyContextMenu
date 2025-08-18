namespace PixeLadder.EasyContextMenu
{
    using System.Collections;
    using UnityEngine;
    using UnityEngine.UI;
    using TMPro;
    using UnityEngine.EventSystems;

    [RequireComponent(typeof(CanvasGroup))]
    public class ButtonMenuItem : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
    {
        [Header("UI References")]
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private Image iconImage;
        [SerializeField] private CanvasGroup highlightCanvasGroup;
        [Header("Press Effect")]
        [SerializeField] private CanvasGroup pressEffectCanvasGroup;
        [SerializeField] private float pressFadeDuration = 0.05f;
        [Header("Animation")]
        [SerializeField] private float highlightFadeDuration = 0.1f;

        private ButtonAction currentAction;
        private ContextMenuManager manager;
        private int depth;
        private Coroutine highlightCoroutine;
        private Coroutine pressCoroutine;
        private bool isPointerInside = false;
        private CanvasGroup selfCanvasGroup;

        private void Awake()
        {
            selfCanvasGroup = GetComponent<CanvasGroup>();
        }

        private void OnEnable()
        {
            if (highlightCanvasGroup != null) highlightCanvasGroup.alpha = 0;
            if (pressEffectCanvasGroup != null) pressEffectCanvasGroup.alpha = 0;
            isPointerInside = false;
        }

        public void Setup(ButtonAction action, ContextMenuManager menuManager, int itemDepth)
        {
            currentAction = action;
            manager = menuManager;
            depth = itemDepth;

            if (nameText != null)
            {
                nameText.text = action.actionName;
                nameText.gameObject.SetActive(!action.isIconOnly);
            }
            if (iconImage != null)
            {
                iconImage.sprite = action.icon;
                iconImage.gameObject.SetActive(action.icon != null);
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            isPointerInside = true;
            if (!selfCanvasGroup.interactable) return;
            manager.OnButtonHovered(depth);
            FadeHighlight(1f, highlightFadeDuration);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            isPointerInside = false;
            if (!selfCanvasGroup.interactable) return;
            FadeHighlight(0f, highlightFadeDuration);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!selfCanvasGroup.interactable) return;
            // Tell the manager that WE are the pressed item.
            manager.SetPressedItem(this);
            FadePress(1f, pressFadeDuration);
        }

        public void OnPointerUpAsButton()
        {
            FadePress(0f, pressFadeDuration);
            if (isPointerInside) { FadeHighlight(1f, highlightFadeDuration); }
        }

        public void ExecuteClick()
        {
            currentAction.onClick?.Invoke();
            manager.CloseAllMenus();
        }

        public void SetInteractable(bool interactable)
        {
            selfCanvasGroup.interactable = interactable;
        }

        private void FadePress(float targetAlpha, float duration)
        {
            if (pressEffectCanvasGroup == null) return;
            if (pressCoroutine != null) StopCoroutine(pressCoroutine);
            pressCoroutine = StartCoroutine(FadeRoutine(pressEffectCanvasGroup, targetAlpha, duration));
        }

        private void FadeHighlight(float targetAlpha, float duration)
        {
            if (highlightCoroutine != null) StopCoroutine(highlightCoroutine);
            if (highlightCanvasGroup != null) { highlightCoroutine = StartCoroutine(FadeRoutine(highlightCanvasGroup, targetAlpha, duration)); }
        }

        private IEnumerator FadeRoutine(CanvasGroup group, float targetAlpha, float duration)
        {
            float startAlpha = group.alpha;
            float time = 0;
            if (duration <= 0) { group.alpha = targetAlpha; yield break; }
            while (time < duration)
            {
                if (group == null) yield break;
                group.alpha = Mathf.Lerp(startAlpha, targetAlpha, time / duration);
                time += Time.unscaledDeltaTime;
                yield return null;
            }
            if (group != null) group.alpha = targetAlpha;
        }
    }
}