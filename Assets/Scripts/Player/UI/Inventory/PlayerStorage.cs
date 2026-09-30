namespace SlimeyGarden.Player.Inventory
{
    using SlimeyGarden.Player.UI.Inventory;
    using SlimeyGarden.Utilities;
    using System.Collections.Generic;
    using TMPro;
    using UnityEngine;

    public class PlayerStorage : MonoBehaviour
    {
        public ItemContainer currentContainer;
        [SerializeField] GameObject slotPrefab;
        public RectTransform slotList;
        public List<StorageSlot> slots = new();
        public GameObject noSelectedText;
        [SerializeField] TMP_InputField storageName;
        [SerializeField] TMP_Text storageNameText;

        private void Awake()
        {
            VitalComponents.Register(this);
        }
        public StorageSlot CreateStorageSlot(KeyValuePair<ItemScriptableObject, int> item)
        {
            StorageSlot slot = Instantiate(slotPrefab, slotList).GetComponent<StorageSlot>();
            slots.Add(slot);
            slot.SetItem(item);
            slot.isInContainer = true;
            return slot;
        }

        public void RemoveFromStorage(StorageSlot slot)
        {
            slots.Remove(slot);
        }

        public void SelectContainer(ItemContainer container)
        {
            if (currentContainer != null)
            {
                currentContainer.RewriteStorage();
            }
            currentContainer = container;
            UpdateStorageList();
        }

        public void UpdateStorageList()
        {
            foreach (StorageSlot slot in slots)
            {
                if (slot != null)
                {
                    Destroy(slot.gameObject);
                }
            }
            slots.Clear();

            if (currentContainer != null)
            {
                storageName.gameObject.SetActive(true);
                storageName.text = currentContainer.storageName;
                slotList.gameObject.SetActive(true);
                noSelectedText.SetActive(false);

                foreach (KeyValuePair<ItemScriptableObject, int> item in currentContainer.storage.items)
                {
                    CreateStorageSlot(item);
                }
            }
            else
            {
                slotList.gameObject.SetActive(false);
                noSelectedText.SetActive(true);
                storageName.gameObject.SetActive(false);
            }
        }

        public void ChangeStorageName()
        {
            if (storageName.text != "")
            {
                currentContainer.storageName = storageNameText.text;
            }
        }
    }

}