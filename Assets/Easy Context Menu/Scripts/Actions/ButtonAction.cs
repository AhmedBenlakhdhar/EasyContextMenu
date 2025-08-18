namespace PixeLadder.EasyContextMenu
{
    using UnityEngine;
    using UnityEngine.Events;

    [CreateAssetMenu(fileName = "NewButtonAction", menuName = "Easy Context Menu/Button Action")]
    public class ButtonAction : MenuAction
    {
        [Tooltip("If true, this button will only display an icon.")]
        public bool isIconOnly = false;
        [Tooltip("The text displayed on the menu item (if not icon-only).")]
        public string actionName;
        [Tooltip("The icon for the menu item.")]
        public Sprite icon;
        [Tooltip("An optional tooltip text that appears when hovering over this item.")]
        public string tooltip;
        [Space(10)]
        [Tooltip("The event that fires when this button is clicked.")]
        public UnityEvent onClick;
    }
}