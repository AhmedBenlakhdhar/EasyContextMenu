namespace PixeLadder.EasyContextMenu.Helpers
{
    using UnityEngine;

    /// <summary>
    /// A helper component for the SubmenuTrigger prefab. It ensures that the
    /// arrow icon is always positioned correctly on the far right of the item,
    /// even after the parent menu has been resized by a Layout Group.
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(RectTransform))]
    public class SubmenuArrowPositioner : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("The RectTransform of this arrow icon.")]
        [SerializeField] private RectTransform selfRt;
        [Tooltip("The RectTransform of the container that holds the main content (e.g., icon and text).")]
        [SerializeField] private RectTransform containerRt;
        [Tooltip("The RectTransform of the root menu item this arrow belongs to.")]
        [SerializeField] private RectTransform itemRt;

        [Header("Settings")]
        [Tooltip("The margin from the right edge of the menu item.")]
        [SerializeField] private float margin = 10f;

        private void OnEnable()
        {
            RepositionArrow();
        }

        private void LateUpdate()
        {
            // Only reposition if the transform has been changed by the layout system.
            if (transform.hasChanged)
            {
                RepositionArrow();
                transform.hasChanged = false;
            }
        }

        private void RepositionArrow()
        {
            // Failsafe checks for robustness.
            if (selfRt == null || containerRt == null || itemRt == null) return;

            // Your original, precise positioning logic, preserved.
            selfRt.anchoredPosition = new Vector2(itemRt.rect.size.x - containerRt.anchoredPosition.x - margin, selfRt.anchoredPosition.y);
        }
    }
}
