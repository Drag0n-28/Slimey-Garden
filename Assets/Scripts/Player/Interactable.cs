namespace SlimeyGarden.Player
{
    using UnityEngine;

    public abstract class Interactable : MonoBehaviour
    {
        public abstract void Interact();

        private void OnMouseEnter()
        {
            
        }
    }
}