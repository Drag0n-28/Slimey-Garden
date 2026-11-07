using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ValueSlider : MonoBehaviour
{
    Slider slider;
    [SerializeField] TMP_Text text;

    private void Awake()
    {
        slider = GetComponent<Slider>();
        OnValueChanged();
    }

    public void OnValueChanged()
    {
        text.text = (Mathf.Round(slider.value * 10) / 10).ToString();
    }


}
