namespace SlimeyGarden.Player.UI.Inventory
{
    using SlimeyGarden.Player.Inventory;
    using SlimeyGarden.Player.Inventory.Item;
    using SlimeyGarden.Player.UI.Translation;
    using System;
    using System.Collections.Generic;
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;

    public class StorageSlot : MonoBehaviour
    {
        [NonSerialized] public KeyValuePair<ItemScriptableObject, int> currentItem;
        [SerializeField] Image icon;
        [SerializeField] TMP_Text label;
        [SerializeField] Sprite defaultSprite;
        [NonSerialized] public Dictionary<Type, string> itemScriptsVariables = new();
        public PlayerInventory inventory;
        public PlayerStorage PlayerStorage;
        private RectTransform returnDestination;
        private float interpolationSpeed;
        private RectTransform itemListRect;
        private Button button;
        private RectTransform mainUITransform;
        public SlotSocket currentSocket;
        public bool isInContainer;
        public bool isClone;
        private bool toSocket;

        private void Awake()
        {
            mainUITransform = FindAnyObjectByType<PlayerUI>().transform as RectTransform;
            inventory = FindAnyObjectByType<PlayerInventory>();
            PlayerStorage = FindAnyObjectByType<PlayerStorage>();
        }
        private void Start()
        {
            button = GetComponent<Button>();
            name = $"Slot{inventory.slots.Count}";
        }

        public void SetItem(KeyValuePair<ItemScriptableObject, int> item)
        {
            currentItem = item;
            UpdateSlotAppearance();
        }

        public void SetItemCount(int count)
        {
            currentItem = new(currentItem.Key, count);

            UpdateSlotAppearance();
        }

        void UpdateSlotAppearance()
        {
            string translatedName = TranslationDatabase.GetTranslation(currentItem.Key.itemID);
            if (currentItem.Key.itemIcon != null)
            {
                icon.sprite = currentItem.Key.itemIcon;
            }
            else
            {
                icon.sprite = defaultSprite;
            }

            if (currentItem.Value > 1)
            {
                label.text = $"{translatedName} õ{currentItem.Value}";
            }
            else
            {
                label.text = translatedName;
            }
        }

        public void AddItemCount(int count)
        {
            currentItem = new KeyValuePair<ItemScriptableObject, int>(currentItem.Key, currentItem.Value + count);
            if (currentItem.Value <= 0)
            {
                inventory.slots.Remove(this);
                Destroy(gameObject);
            }

            UpdateSlotAppearance();
        }

        public void UpdateScriptVariables(ItemScript[] scripts)
        {
            itemScriptsVariables.Clear();

            foreach (ItemScript script in scripts)
            {
                try
                {
                    itemScriptsVariables.Add(script.GetType(), JsonUtility.ToJson(script));
                }
                catch { }
            }
        }

        public void Grab()
        {
            if (currentSocket != null)
            {
                currentSocket.currentSlot = null;
                currentSocket = null;
            }
            button.interactable = false;
            inventory.GrabSlot(this);
            //print(currentItem.Key.ToString());
        }

        public void SendToStorage()
        {
            if (PlayerStorage.currentContainer != null)
            {
                button.interactable = false;
                if (!isInContainer)
                {
                    isInContainer = true;
                    returnDestination = Instantiate(inventory.emptyUIElement, PlayerStorage.slotList).transform as RectTransform;
                    itemListRect = PlayerStorage.slotList.transform as RectTransform;
                    inventory.slots.Remove(this);
                    PlayerStorage.slots.Add(this);
                }
                else
                {
                    isInContainer = false;
                    returnDestination = Instantiate(inventory.emptyUIElement, inventory.itemListRect).transform as RectTransform;
                    itemListRect = inventory.itemListRect.transform as RectTransform;
                    inventory.slots.Add(this);
                    PlayerStorage.slots.Remove(this);
                }
                interpolationSpeed = 10;
                transform.SetParent(mainUITransform);
                StartCoroutine(nameof(Return));
            }
        }

        public void Release(RectTransform _returnDestination, RectTransform _itemListRect, float _interpolationSpeed)
        {
            returnDestination = _returnDestination;
            itemListRect = _itemListRect;
            interpolationSpeed = _interpolationSpeed;
            toSocket = false;
            StartCoroutine(nameof(Return));
            isClone = false;
        }

        public void Release(SlotSocket socket, float _interpolationSpeed)
        {
            returnDestination = socket.transform as RectTransform;
            itemListRect = returnDestination;
            interpolationSpeed = _interpolationSpeed;
            toSocket = true;
            StartCoroutine(nameof(Return));
            isClone = false;
        }

        public System.Collections.IEnumerator Return()
        {
            float destinationDistance = (transform.position - returnDestination.position).magnitude;
            while (destinationDistance > 5f && transform.parent != itemListRect)
            {
                transform.position = Vector2.Lerp(transform.position, returnDestination.position, interpolationSpeed * Time.deltaTime);
                destinationDistance = (transform.position - returnDestination.position).magnitude;

                if (destinationDistance <= 5f)
                {
                    GetComponent<LayoutElement>().enabled = true;
                    transform.SetParent(itemListRect);
                    button.interactable = true;
                    if (toSocket)
                    {
                        SlotSocket socket = itemListRect.GetComponent<SlotSocket>();
                        socket.currentSlot = this;
                        currentSocket = socket;
                    }
                    else
                    {
                        Destroy(returnDestination.gameObject);
                    }
                    yield break;
                }
                yield return new WaitForEndOfFrame();
            }

        }
    }
}