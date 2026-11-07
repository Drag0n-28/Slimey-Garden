namespace SlimeyGarden.Player.Inventory
{
    using SlimeyGarden.Player.Inventory.Item;
    using SlimeyGarden.Player.UI.Inventory;
    using SlimeyGarden.Utilities;
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.EventSystems;
    using UnityEngine.UI;

    public class PlayerInventory : MonoBehaviour
    {
        public float interpolationSpeed;
        [SerializeField] GameObject slotPrefab;
        public List<StorageSlot> slots = new();
        public StorageSlot grabbedSlot;
        private RectTransform grabbedSlotTransform;
        private RectTransform grabbedSlotParent;
        public RectTransform itemListRect;
        public RectTransform storageListRect;
        [SerializeField] Canvas canvas;
        [SerializeField] GraphicRaycaster raycaster;
        private PointerEventData eventData = new(EventSystem.current);
        [SerializeField] Vector2 mousePointShift;
        public GameObject emptyUIElement;
        private PlayerController player;
        private PlayerStorage playerStorage;
        private PlayerHotbar hotbar;
        private void Awake()
        {
            VitalComponents.Register(this);
            hotbar = FindAnyObjectByType<PlayerHotbar>();
        }
        public void Start()
        {
            player = VitalComponents.Get<PlayerController>();
            playerStorage = VitalComponents.Get<PlayerStorage>();
        }

        private void Update()
        {
            Vector2 mousePoint = InputManager.inputs["Point"].ReadValue<Vector2>();
            eventData.position = mousePoint;
            if (grabbedSlot != null)
            {
                List<RaycastResult> results = new();

                if (grabbedSlot != null)
                {
                    if (!grabbedSlot.isClone)
                    {
                        grabbedSlotTransform.anchoredPosition = Vector2.Lerp(grabbedSlotTransform.anchoredPosition, mousePoint * canvas.scaleFactor - new Vector2(0, 50) + mousePointShift, interpolationSpeed * Time.deltaTime);
                    }
                    else
                    {
                        grabbedSlotTransform.anchoredPosition = Vector2.Lerp(grabbedSlotTransform.anchoredPosition, mousePoint * canvas.scaleFactor - new Vector2(0, 50), interpolationSpeed * Time.deltaTime);
                    }
                }

                if (InputManager.inputs["Primary"].WasPressedThisFrame())
                {
                    raycaster.Raycast(eventData, results);
                    foreach (RaycastResult raycastResult in results)
                    {
                        if (grabbedSlot != null)
                        {
                            StorageSlot slot = raycastResult.gameObject.GetComponent<StorageSlot>();
                            if (raycastResult.gameObject.TryGetComponent(out SlotSocket socket))
                            {
                                if (socket.currentSlot == null)
                                {
                                    socket.TrySetSlot(grabbedSlot);
                                    grabbedSlot = null;
                                    break;
                                }
                            }
                            else if (slot != null && slot.currentItem.Key == grabbedSlot.currentItem.Key && grabbedSlot.currentItem.Key.canStack)
                            {
                                slot.AddItemCount(grabbedSlot.currentItem.Value);
                                slots.Remove(grabbedSlot);
                                playerStorage.slots.Remove(grabbedSlot);
                                Destroy(grabbedSlot.gameObject);
                                grabbedSlot = null;
                                break;
                            }
                            else if (raycastResult.gameObject.CompareTag("PlayerStorageViewport") && playerStorage.currentContainer != null)
                            {
                                grabbedSlot.Release(Instantiate(emptyUIElement, storageListRect, storageListRect).transform as RectTransform, storageListRect, interpolationSpeed);
                                print(grabbedSlot.currentItem.Key.itemID);
                                if (!grabbedSlot.isInContainer)
                                {
                                    playerStorage.slots.Add(grabbedSlot);
                                }
                                slots.Remove(grabbedSlot);
                                grabbedSlot.isInContainer = true;
                                foreach (HotbarSlot hSlot in hotbar.hotbarSlots)
                                {
                                    if (hSlot.currentSlot == grabbedSlot)
                                    {
                                        hSlot.SelectSlot(null);
                                    }
                                }
                                grabbedSlot = null;

                                break;
                            }
                            else if (raycastResult.gameObject.CompareTag("TrashSlot"))
                            {

                                foreach (var _slot in hotbar.hotbarSlots)
                                {
                                    if (_slot.currentSlot == grabbedSlot)
                                    {
                                        if (hotbar.currentItem != null)
                                        {
                                            grabbedSlot.UpdateScriptVariables(hotbar.currentItem.GetComponents<ItemScript>());
                                            Destroy(hotbar.currentItem.gameObject);
                                        }
                                        _slot.SelectSlot(null);
                                    }
                                }
                                ItemObject newItem = Instantiate(grabbedSlot.currentItem.Key.itemPrefab, player.transform.position + player.transform.forward, player.transform.rotation).GetComponent<ItemObject>();
                                newItem.Initialize(grabbedSlot.currentItem);
                                slots.Remove(grabbedSlot);
                                foreach (var scriptVariables in grabbedSlot.itemScriptsVariables)
                                {
                                    var newScript = newItem.gameObject.AddComponent(scriptVariables.Key);
                                    JsonUtility.FromJsonOverwrite(scriptVariables.Value, newScript);
                                }
                                foreach (var scripts in newItem.GetComponents<ItemScript>())
                                {
                                    scripts.OnDrop();
                                }

                                Destroy(grabbedSlot.gameObject);
                                grabbedSlot = null;
                                break;
                            }
                        }
                        else if (raycastResult.gameObject.TryGetComponent(out SlotSocket _socket))
                        {
                            _socket.currentSlot.currentSocket = null;
                            _socket.currentSlot = null;
                        }
                    }
                    if (grabbedSlot != null)
                    {
                        if (grabbedSlot.isInContainer)
                        {
                            slots.Add(grabbedSlot);
                            playerStorage.slots.Remove(grabbedSlot);
                            grabbedSlot.isInContainer = false;
                        }
                        grabbedSlot.Release(Instantiate(emptyUIElement, itemListRect).transform as RectTransform, itemListRect, interpolationSpeed);
                        grabbedSlot = null;
                    }
                }
            }
            else if (InputManager.inputs["Secondary"].WasPressedThisFrame())
            {
                List<RaycastResult> results = new();
                raycaster.Raycast(eventData, results);

                foreach (var result in results)
                {
                    StorageSlot slot = result.gameObject.GetComponent<StorageSlot>();
                    if (slot != null && slot.currentItem.Value > 1)
                    {
                        if (!slot.isInContainer)
                        {
                            GameObject newSlotObj = Instantiate(slotPrefab, itemListRect);
                            StorageSlot newSlot = newSlotObj.GetComponent<StorageSlot>();
                            newSlot.currentItem = slot.currentItem;
                            float itemCount = slot.currentItem.Value / 2;
                            if (itemCount != (int)itemCount)
                            {
                                itemCount += 0.5f;
                            }
                            newSlot.SetItemCount((int)itemCount);
                            newSlot.inventory = this;
                            slot.SetItemCount((int)(slot.currentItem.Value - itemCount));
                            slots.Add(newSlot);
                            newSlot.isClone = true;
                            if (playerStorage.currentContainer != null)
                            {
                                playerStorage.currentContainer.RewriteStorage();
                            }
                            GrabSlot(newSlot);
                        }
                        else
                        {
                            GameObject newSlotObj = Instantiate(slotPrefab, storageListRect);
                            StorageSlot newSlot = newSlotObj.GetComponent<StorageSlot>();
                            newSlot.currentItem = slot.currentItem;
                            float itemCount = slot.currentItem.Value / 2;
                            if (itemCount != (int)itemCount)
                            {
                                itemCount += 0.5f;
                            }
                            newSlot.SetItemCount((int)itemCount);
                            newSlot.inventory = this;
                            newSlot.isInContainer = true;
                            slot.SetItemCount((int)(slot.currentItem.Value - itemCount));
                            playerStorage.slots.Add(newSlot);
                            newSlot.isClone = true;
                            if (playerStorage.currentContainer != null)
                            {
                                playerStorage.currentContainer.RewriteStorage();
                            }
                            GrabSlot(newSlot);
                        }
                    }
                }
            }


            if (InputManager.GetAlphaKey(out int alpha))
            {
                List<RaycastResult> results = new();
                raycaster.Raycast(eventData, results);
                foreach (RaycastResult raycastResult in results)
                {
                    if (raycastResult.gameObject.TryGetComponent(out StorageSlot slot) && slot.isInContainer == false)
                    {
                        hotbar.AssignSlot(alpha - 1, slot);
                        break;
                    }
                }
            }
        }

        public void AddItem(KeyValuePair<ItemScriptableObject, int> item, ItemScript[] scripts, bool canStack)
        {
            if (canStack)
            {
                foreach (var slot in slots)
                {
                    if (slot.currentItem.Key == item.Key)
                    {
                        slot.AddItemCount(item.Value);
                        return;
                    }
                }
            }

            StorageSlot newSlot = Instantiate(slotPrefab, itemListRect).GetComponent<StorageSlot>();
            newSlot.SetItem(item);

            foreach (var script in scripts)
            {
                try
                {
                    newSlot.itemScriptsVariables.Add(script.GetType(), JsonUtility.ToJson(script));
                }
                catch (System.ArgumentException)
                {
                }
            }
            slots.Add(newSlot);
        }

        public void GrabSlot(StorageSlot slot)
        {
            grabbedSlot = slot;
            grabbedSlotParent = slot.transform.parent.gameObject.GetComponent<RectTransform>();
            slot.transform.SetParent(canvas.transform as RectTransform);
            grabbedSlotTransform = slot.GetComponent<RectTransform>();
            grabbedSlot.GetComponent<LayoutElement>().enabled = false;
        }

        public void ReleaseSlot()
        {
            grabbedSlot.Release(Instantiate(emptyUIElement, grabbedSlotParent).GetComponent<RectTransform>(), itemListRect, interpolationSpeed);
            grabbedSlot = null;
        }
    }
}