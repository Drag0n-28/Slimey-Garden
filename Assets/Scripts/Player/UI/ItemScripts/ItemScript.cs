namespace SlimeyGarden.Player.Inventory.Item
{
    using UnityEngine;
    public class UseContext
    {
        public GameObject useObject;
        public RaycastHit hit;
        public PlayerController player;
        public UseContext(GameObject _useObject, RaycastHit _hit, PlayerController controller)
        {
            useObject = _useObject;
            hit = _hit;
            player = controller;
        }
    }
    public abstract class ItemScript : MonoBehaviour
    {
        public bool isDroped;
        public abstract void OnPrimaryUse(UseContext context);

        public abstract void OnSecondaryUse(UseContext context);

        public virtual void OnDrop()
        {
            isDroped = true;
        }

        public virtual void OnPickup()
        {
            isDroped = false;
        }
    }

}