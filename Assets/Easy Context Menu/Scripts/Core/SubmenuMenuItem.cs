namespace PixeLadder.EasyContextMenu
{
    using UnityEngine;
    using UnityEngine.EventSystems;
    using TMPro;
    using UnityEngine.UI;
    using System.Collections;

    [RequireComponent(typeof(CanvasGroup))]
    public class SubmenuMenuItem : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        [Header("UI References")]
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private Image iconImage;
        [SerializeField] private CanvasGroup highlightCanvasGroup;
        [Header("Animation")]
        [SerializeField, Min(0f)] private float highlightFadeDuration = 0.1f;

        private SubmenuAction currentAction;
        private ContextMenuManager manager;
        private int depth;
        private bool isSubmenuOpen = false;
        private Coroutine highlightCoroutine;
        private CanvasGroup selfCanvasGroup;

        private void Awake()
        {
            selfCanvasGroup = GetComponent<CanvasGroup>();
        }

        private void OnEnable()
        {
            if (highlightCanvasGroup != null) highlightCanvasGroup.alpha = 0;
            isSubmenuOpen = false;
        }

        public void Setup(SubmenuAction action, ContextMenuManager menuManager, int itemDepth)
        {
            currentAction = action;
            manager = menuManager;
            depth = itemDepth;
            nameText.text = action.actionName;
            iconImage.sprite = action.icon;
            iconImage.gameObject.SetActive(action.icon != null);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!selfCanvasGroup.interactable) return;
            manager.OnSubmenuTriggerHovered(this, depth);
            isSubmenuOpen = true;
            FadeHighlight(1f);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (!selfCanvasGroup.interactable) return;
            // The manager's Update loop handles closing, so we just manage the highlight.
            if (!isSubmenuOpen) { FadeHighlight(0f); }
        }

        public void ForceUnhighlight()
        {
            isSubmenuOpen = false;
            FadeHighlight(0f);
        }

        public void OnPointerClick(PointerEventData eventData) { /* Swallows the click */ }
        public SubmenuAction GetAction() { return currentAction; }

        public void SetInteractable(bool interactable)
        {
            selfCanvasGroup.interactable = interactable;
        }

        private void FadeHighlight(float targetAlpha)
        {
            if (highlightCoroutine != null) StopCoroutine(highlightCoroutine);
            if (highlightCanvasGroup != null) { highlightCoroutine = StartCoroutine(FadeRoutine(targetAlpha, highlightFadeDuration)); }
        }

        private IEnumerator FadeRoutine(float targetAlpha, float duration)
        {
            float startAlpha = highlightCanvasGroup.alpha;
            float time = 0;
            while (time < duration)
            {
                if (highlightCanvasGroup == null) yield break;
                highlightCanvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, time / duration);
                time += Time.unscaledDeltaTime;
                yield return null;
            }
            if (highlightCanvasGroup != null) highlightCanvasGroup.alpha = targetAlpha;
        }
    }
}