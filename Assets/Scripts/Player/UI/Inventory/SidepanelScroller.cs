namespace SlimeyGarden.Player.UI
{
    using UnityEngine;
    using System.Collections.Generic;
    public class SidepanelScroller : MonoBehaviour
    {
        [SerializeField] List<RectTransform> panelAnchors = new();
        [SerializeField] RectTransform scroll;
        public int currentPanelIndex;
        [SerializeField] float interpolationSpeed;

        public void ChangePanel(int index)
        {
            StopAllCoroutines();
            currentPanelIndex = index;
            StartCoroutine(nameof(ScrollFade));
        }

        public System.Collections.IEnumerator ScrollFade()
        {
            float distance = (scroll.anchoredPosition - panelAnchors[currentPanelIndex].anchoredPosition).magnitude;
            while (distance > 0.3f)
            {
                scroll.anchoredPosition = Vector2.Lerp(scroll.anchoredPosition, panelAnchors[currentPanelIndex].anchoredPosition, interpolationSpeed * Time.deltaTime);
                distance = (scroll.anchoredPosition - panelAnchors[currentPanelIndex].anchoredPosition).magnitude;
                if (distance <= 0.3f)
                {
                    yield break;
                }
                yield return new WaitForEndOfFrame();
            }
        }
    }

}