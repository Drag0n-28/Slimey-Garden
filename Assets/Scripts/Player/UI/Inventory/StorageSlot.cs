using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System;

public class StorageSlot : MonoBehaviour
{
    public KeyValuePair<ItemScriptableObject, int> currentItem;
    [SerializeField] Image icon;
    [SerializeField] TMP_Text label;
    [SerializeField] Sprite defaultSprite;
    public Dictionary<Type, string> itemScriptsVariables = new();
    public PlayerInventory inventory;
    public PlayerStorage storage;
    private RectTransform returnDestination;
    private float interpolationSpeed;
    private RectTransform itemListRect;
    private Button button;
    private RectTransform mainUITransform;
    public SlotSocket currentSocket;
    public bool isInContainer;
    public bool isClone;
    private bool toSocket;

    private void Start()
    {
        mainUITransform = FindAnyObjectByType<PlayerUI>().transform as RectTransform;
        button = GetComponent<Button>();
        inventory = FindAnyObjectByType<PlayerInventory>();
        storage = FindAnyObjectByType<PlayerStorage>();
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
            label.text = $"{currentItem.Key.itemID} õ{currentItem.Value}";
        }
        else
        {
            label.text = currentItem.Key.itemID;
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
            itemScriptsVariables.Add(script.GetType(), JsonUtility.ToJson(script));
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
    }

    public void SendToStorage()
    {
        if (storage.currentContainer != null)
        {
            button.interactable = false;
            if (!isInContainer)
            {
                isInContainer = true;
                returnDestination = Instantiate(inventory.emptyUIElement, storage.slotList).transform as RectTransform;
                itemListRect = storage.slotList.transform as RectTransform;
                inventory.slots.Remove(this);
                storage.slots.Add(this);
            }
            else
            {
                isInContainer = false;
                returnDestination = Instantiate(inventory.emptyUIElement, inventory.itemListRect).transform as RectTransform;
                itemListRect = inventory.itemListRect.transform as RectTransform;
                inventory.slots.Add(this);
                storage.slots.Remove(this);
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