namespace PixeLadder.EasyContextMenu.Helpers
{
    using UnityEngine;
    using UnityEngine.UI;

    /// <summary>
    /// An optional helper component that forces a UI element to match the width of its parent Layout Group,
    /// respecting the parent's padding. This uses the ILayoutElement interface.
    /// NOTE: The core Context Menu system uses a different, more robust method, but this component is provided as a general utility.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class FitToParentWidth : MonoBehaviour, ILayoutElement
    {
        // --- ILayoutElement Properties ---
        public float minWidth => -1;
        public float preferredWidth => GetParentWidth();
        public float flexibleWidth => -1;
        public float minHeight => -1;
        public float preferredHeight => -1;
        public float flexibleHeight => -1;
        public int layoutPriority => 1;

        private float GetParentWidth()
        {
            Transform parent = transform.parent;
            if (parent == null) return 0;

            if (parent.TryGetComponent<LayoutGroup>(out var layoutGroup))
            {
                RectTransform parentRect = parent as RectTransform;
                if (parentRect == null) return 0;

                float parentWidth = parentRect.rect.width;
                float horizontalPadding = layoutGroup.padding.left + layoutGroup.padding.right;

                return parentWidth - horizontalPadding;
            }

            return 0;
        }

        public void CalculateLayoutInputHorizontal() { }
        public void CalculateLayoutInputVertical() { }
    }
}