namespace PixeLadder.EasyContextMenu
{
    using UnityEngine;

    /// <summary>
    /// A simple helper component attached to the MenuContainer prefab.
    /// Its only job is to hold a reference to the SubmenuMenuItem that triggered it,
    /// which allows the manager to handle highlight states correctly when closing menus.
    /// </summary>
    public class MenuContainer : MonoBehaviour
    {
        private SubmenuMenuItem trigger;

        /// <summary>
        /// Called by the ContextMenuManager to establish a link between this menu and its trigger.
        /// </summary>
        public void SetTrigger(SubmenuMenuItem submenuTrigger)
        {
            trigger = submenuTrigger;
        }

        /// <summary>
        /// Called by the ContextMenuManager to retrieve the trigger associated with this menu.
        /// </summary>
        public SubmenuMenuItem GetTrigger()
        {
            return trigger;
        }
    }
}