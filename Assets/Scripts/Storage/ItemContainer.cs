namespace SlimeyGarden.Player.Inventory
{
    using SlimeyGarden.Player;
    using SlimeyGarden.Player.UI;
    using SlimeyGarden.Utilities;
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.UIElements;

    public class ItemContainer : Interactable
    {
        public Storage storage;
        public List<ItemScriptableObject> presetItems = new();
        public List<int> presetCounts = new();
        public string storageName;
        public int storageID;
        public PlayerStorage playerStorage;
        private PlayerUI playerUI;
        private SidepanelScroller scroller;

        private void Start()
        {
            if (!StorageManager.storageDictionary.ContainsKey(storageName))
            {
                while (StorageManager.storageDictionary.ContainsKey(storageID.ToString()))
                {
                    storageID++;
                }
                storage = new Storage();
                StorageManager.storageDictionary.Add(storageID.ToString(), storage);
            }
            else
            {
                storage = StorageManager.storageDictionary[storageID.ToString()];
            }
            scroller = FindAnyObjectByType<SidepanelScroller>();
            playerUI = FindAnyObjectByType<PlayerUI>();
            playerStorage = VitalComponents.Get<PlayerStorage>();
        }
        public override void Interact()
        {
            scroller.ChangePanel(1);
            playerStorage.SelectContainer(this);
            playerUI.Toggle();
        }

        public void RewriteStorage()
        {
            storage.items.Clear();
            foreach (var slot in playerStorage.slots)
            {
                storage.AddItem(slot.currentItem);
            }
        }



        public void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                RewriteStorage();
                playerStorage.currentContainer = null;
                playerStorage.SelectContainer(null);
            }
        }
    }
}