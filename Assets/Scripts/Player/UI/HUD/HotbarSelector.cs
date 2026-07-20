using UnityEngine;
using System.Collections.Generic;

public class HotbarSelector : MonoBehaviour
{
    private Vector2 destination;
    private RectTransform _transform;

    private void Start()
    {
        _transform = transform as RectTransform;
        destination = _transform.anchoredPosition;
    }

    public void SelectSlot(Vector2 slotPos)
    {
        destination = slotPos;
    }

    private void Update()
    {
        _transform.anchoredPosition = Vector2.Lerp(_transform.anchoredPosition, destination, 7 * Time.deltaTime);
    }
}