namespace PixeLadder.EasyContextMenu
{
    using System.Collections.Generic;
    using UnityEngine;

    [CreateAssetMenu(fileName = "NewMenuAction", menuName = "Easy Context Menu/Menu Action Data")]
    public class MenuActionData : ScriptableObject
    {
        public MenuItemType type = MenuItemType.Button;
        
        [Tooltip("The text displayed on the menu item.")]
        public string actionName; // Renamed from 'name' to avoid conflicts
        [Tooltip("The optional icon for the menu item.")]
        public Sprite icon;

        [Tooltip("The list of nested Menu Action Data assets for a 'SubmenuTrigger' or 'HorizontalGroup'.")]
        public List<MenuActionData> subActions;
    }
}