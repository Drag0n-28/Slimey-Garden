namespace SlimeyGarden.Utilities
{
    using System.Collections;
    using UnityEngine;

    public class IngameTime : MonoBehaviour
    {
        public float time;
        private void Awake()
        {
            VitalComponents.Register(this);
        }
        private void Start()
        {
            StartCoroutine(nameof(TimeCount));
        }

        IEnumerator TimeCount()
        {
            while (true)
            {
                time += Time.deltaTime;
                yield return new WaitForEndOfFrame();
            }
        }
    }
}