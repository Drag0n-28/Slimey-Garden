using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingEntry : MonoBehaviour
{
    public enum Mode
    {
        Slider,
        Dropdown,
        Toggle,
        InputField
    }

    public Mode mode;
    [NonSerialized] public object settingElement;

    private void Awake()
    {
        switch (mode)
        {
            case Mode.Slider:
                settingElement = GetComponent<Slider>();
                break;

            case Mode.Dropdown:
                settingElement = GetComponent<TMP_Dropdown>();
                break;

            case Mode.Toggle:
                settingElement = GetComponent<Toggle>();
                break;

            case Mode.InputField:
                settingElement = GetComponent<TMP_InputField>();
                break;
        }
    }

    public bool TrySafeSet(object setting)
    {
        if(setting != null)
        {
            switch (setting.GetType().Name, mode)
            {
                case (nameof(Int32), Mode.Dropdown):
                    if (settingElement is TMP_Dropdown D) { D.value = (int)setting; return true; }
                    break;

                case (nameof(String), Mode.InputField):
                    if (settingElement is InputField I) { I.text = (string)setting; return true; }
                    break;

                case (nameof(Single), Mode.Slider):
                    if (settingElement is Slider S) { S.value = (float)setting; return true; }
                    break;

                case (nameof(Boolean), Mode.Toggle):
                    if (settingElement is Toggle T) { T.isOn = (bool)setting; return true; }
                    break;
            }
        }

        return false;
    }
}
