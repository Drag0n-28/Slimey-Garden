namespace SlimeyGarden.Utilities
{
    using SlimeyGarden.Nature;
    using System.Collections;
    using UnityEngine;
    using UnityEngine.Rendering.HighDefinition;

    public class ProbeController : MonoBehaviour
    {
        ReflectionProbe probe;

        private void Awake()
        {
            probe = GetComponent<ReflectionProbe>();
            DayCycle.ReflectionProbesUpdate += ReflectionUpdate;
        }

        private void ReflectionUpdate()
        {
            probe.RequestRenderNextUpdate();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("ReflectionProbeZone"))
            {
                StartCoroutine(ProbeFade(true));

            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("ReflectionProbeZone"))
            {
                StartCoroutine(ProbeFade(false));

            }
        }

        private IEnumerator ProbeFade(bool enable)
        {

            if (enable)
            {
                probe.enabled = true;
                while (probe.intensity < 1)
                {
                    probe.intensity += Time.deltaTime * 0.3f;
                    yield return null;
                }
            }
            else
            {
                while (probe.intensity > 0)
                {
                    probe.intensity -= Time.deltaTime * 0.3f;
                    yield return null;
                }
                probe.enabled = false;
            }

        }
    }

}