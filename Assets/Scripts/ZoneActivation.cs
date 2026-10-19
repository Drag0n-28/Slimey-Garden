using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class ZoneActivation : MonoBehaviour
{
    [SerializeField] GameObject[] objects = new GameObject[0];

    private void Start()
    {
        Switch(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Switch(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Switch(false);
        }
    }

    private async void Switch(bool state)
    {
        foreach (GameObject obj in objects)
        {
            if (obj != null)
            {
                obj.SetActive(state);
            }
            await Task.Yield();
        }
    }
}
