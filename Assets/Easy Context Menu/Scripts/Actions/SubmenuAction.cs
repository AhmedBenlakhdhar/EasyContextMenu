namespace PixeLadder.EasyContextMenu
{
    using System.Collections.Generic;
    using UnityEngine;

    [CreateAssetMenu(fileName = "NewSubmenuAction", menuName = "Easy Context Menu/Submenu Action")]
    public class SubmenuAction : MenuAction
    {
        [Tooltip("The text displayed on the submenu trigger.")]
        public string actionName;
        [Tooltip("The optional icon for the submenu trigger.")]
        public Sprite icon;
        [Tooltip("An optional tooltip text that appears when hovering over this item.")]
        public string tooltip;
        [Space(10)]
        [Tooltip("The list of Menu Action assets to show in the submenu.")]
        public List<MenuAction> subActions;
    }
}