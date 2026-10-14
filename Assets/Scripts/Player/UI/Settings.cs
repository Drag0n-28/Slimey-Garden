namespace SlimeyGarden.Player.Settings
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text.Json;
    using TMPro;
    using Unity.VisualScripting;
    using UnityEngine;
    using UnityEngine.UI;

    public class Settings : MonoBehaviour
    {
        public  string savingPath;
        public  string fileName = "settings.json";
        [NonSerialized] public Dictionary<string, object> options = new();
        [SerializeField] Dictionary<string, SettingElementValueSet> elements = new();
        private JsonSerializerOptions jsonSerializerOptions = new() { IncludeFields = true};
        private  string filePath;

        private void Start()
        {
            foreach(var element in elements)
            {
                options.Add(element.Key, null);
            }
            savingPath = Application.persistentDataPath;
            // Settings load
            string fileContent = "{}";
            filePath = Path.Combine(savingPath, fileName);
            if (File.Exists(filePath))
            {
                fileContent = File.ReadAllText(filePath);
                Dictionary<string, JsonElement> savedOptions = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(fileContent, jsonSerializerOptions);

                foreach(var pair in savedOptions)
                {
                    switch (pair.Value.ValueKind)
                    {
                        case JsonValueKind.String:
                            string stringValue = pair.Value.GetString()!;
                            elements[pair.Key].TrySafeSet(stringValue);
                            if(stringValue != null) options[pair.Key] = stringValue;
                            else options[pair.Key] = "";
                            break;

                        case JsonValueKind.Number:
                            if(pair.Value.TryGetInt32(out int intValue))
                            {
                                elements[pair.Key].TrySafeSet(intValue);
                                options[pair.Key] = intValue;
                            }
                            else if(pair.Value.TryGetSingle(out float floatValue))
                            {
                                elements[pair.Key].TrySafeSet(floatValue);
                                options[pair.Key] = floatValue;
                            }
                            break;

                        case JsonValueKind.False:
                            bool falseValue = pair.Value.GetBoolean();
                            elements[pair.Key].TrySafeSet(falseValue);
                            options[pair.Key] = falseValue;
                            break;

                        case JsonValueKind.True:
                            bool trueValue = pair.Value.GetBoolean();
                            elements[pair.Key].TrySafeSet(trueValue);
                            options[pair.Key] = trueValue;
                            break;
                    }
                }

                ApplySettings();
            }
            else
            {
                SaveSettings();
            }
        }

        public void ApplySettings()
        {
            

            SaveSettings();
        }

        public  void SaveSettings()
        {
            foreach (var element in elements)
            {
                switch (element.Value.mode)
                {
                    case SettingElementValueSet.Mode.Dropdown:
                        if (element.Value.settingElement is TMP_Dropdown D)
                        {
                            options[element.Key] = D.value;
                        }
                        break;
                    case SettingElementValueSet.Mode.InputField:
                        if (element.Value.settingElement is TMP_InputField I)
                        {
                            options[element.Key] = I.text;
                        }
                        break;
                    case SettingElementValueSet.Mode.Toggle:
                        if (element.Value.settingElement is Toggle T)
                        {
                            options[element.Key] = T.isOn;
                        }
                        break;
                    case SettingElementValueSet.Mode.Slider:
                        if (element.Value.settingElement is Slider S)
                        {
                            options[element.Key] = S.value;
                        }
                        break;
                }
            }

            Debug.Log($"Options count: {options.Count}");

            foreach (var pair in options)
            {
                Debug.Log($"{pair.Key} = {pair.Value}");
            }

            string json = JsonSerializer.Serialize(options, jsonSerializerOptions);
            Debug.Log(json);
            File.WriteAllText(filePath, json);
        }
    }

}