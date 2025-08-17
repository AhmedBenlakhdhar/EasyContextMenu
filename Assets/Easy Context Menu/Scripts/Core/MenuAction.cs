using System;

namespace PixeLadder.EasyContextMenu
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.Events;

    /// <summary>
    /// A serializable class that holds the data for a single menu item.
    /// This is configured in the Inspector on the ContextMenuTrigger.
    /// </summary>
    [Serializable]
    public class MenuAction
    {
        [Tooltip("The type of this menu item (e.g., a clickable button or a separator).")]
        public MenuItemType type = MenuItemType.Button;

        [Tooltip("The text displayed on the menu item.")]
        public string name;
        [Tooltip("The optional icon for the menu item.")]
        public Sprite icon;

        [Tooltip("The event that fires when a 'Button' type is clicked.")]
        public UnityEvent onClick;

        [Tooltip("The list of nested actions for a 'SubmenuTrigger' or 'HorizontalGroup'.")]
        public List<MenuAction> subActions;
    }
}