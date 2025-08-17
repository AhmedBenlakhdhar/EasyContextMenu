namespace PixeLadder.EasyContextMenu
{
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.EventSystems;

    /// <summary>
    /// Attach this component to any UI element to make it "right-clickable".
    /// </summary>
    public class ContextMenuTrigger : MonoBehaviour, IPointerClickHandler
    {
        [Tooltip("The list of menu items to show when this object is right-clicked.")]
        public List<MenuAction> menuActions;

        /// <summary>
        /// Called by the EventSystem when a click is detected on this object.
        /// </summary>
        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Right)
            {
                if (ContextMenuManager.Instance != null)
                {
                    ContextMenuManager.Instance.ShowMenu(menuActions, eventData.position);
                }
            }
        }
    }
}