namespace SlimeyGarden.Player.Inventory
{
    using SlimeyGarden.Player;
    using SlimeyGarden.Player.Inventory.Item;
    using SlimeyGarden.Utilities;
    using System;
    using System.Collections.Generic;
    using UnityEngine;


    public class ItemObject : Interactable
    {
        [SerializeField] ItemScriptableObject presetItem;
        [SerializeField] int presetCount;
        public List<ItemScript> itemScripts = new();
        [NonSerialized] public KeyValuePair<ItemScriptableObject, int> item;
        private PlayerInventory inventory;
        private Rigidbody rb;
        private void Start()
        {
            rb = GetComponent<Rigidbody>();
            inventory = VitalComponents.Get<PlayerInventory>();
            if (presetItem != null)
            {
                item = new KeyValuePair<ItemScriptableObject, int>(presetItem, presetCount);
            }
        }
        public void Initialize(KeyValuePair<ItemScriptableObject, int> item)
        {
            rb = GetComponent<Rigidbody>();
            inventory = FindAnyObjectByType<PlayerInventory>();
            this.item = item;
        }

        override public void Interact()
        {
            foreach (var scripts in itemScripts)
            {
                scripts.OnPickup();
            }

            inventory.AddItem(item, GetComponents<ItemScript>(), item.Key.canStack);

            Destroy(gameObject);
        }

        public int AddItem(int count)
        {
            item = new(item.Key, item.Value + count);
            return item.Value;
        }
    }
}