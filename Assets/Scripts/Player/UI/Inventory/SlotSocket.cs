namespace SlimeyGarden.Player.UI.Inventory
{
    using SlimeyGarden.Player.Inventory;
    using UnityEngine;
    public enum SocketType
    {
        None,
        Equipment,
        Workbench
    }
    public class SlotSocket : MonoBehaviour
    {

        public StorageSlot currentSlot;
        [SerializeField] GameObject emptyUIElement;
        public ItemType itemType;
        public SocketType socketType;

        public bool TrySetSlot(StorageSlot slot)
        {
            if (slot != null)
            {
                if (currentSlot == null)
                {
                    slot.Release(this, 7);
                    currentSlot = slot;
                    slot.currentSocket = this;
                    return true;
                }
            }
            return false;
        }
    }

}