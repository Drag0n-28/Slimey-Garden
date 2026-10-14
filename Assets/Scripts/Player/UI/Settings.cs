namespace SlimeyGarden.Player.Settings
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text.Json;
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;

    public class Settings : MonoBehaviour
    {
        public string savingPath;
        public string fileName = "settings.json";
        [NonSerialized] public Dictionary<string, object> options = new();
        [SerializeField] Dictionary<string, SettingElementValueSet> elements;
        private string filePath;

        private void Start()
        {
            savingPath = Application.persistentDataPath;
            // Settings load
            string fileContent = "{}";
            filePath = Path.Combine(savingPath, fileName);
            if (File.Exists(filePath))
            {
                fileContent = File.ReadAllText(filePath);
                Dictionary<string, object> savedOptions = JsonSerializer.Deserialize<Dictionary<string, object>>(fileContent);
                print(savedOptions.ToString());
                foreach (var pair in savedOptions)
                {
                    if (pair.Value != null)
                    {
                        switch (pair.Value.GetType().Name)
                        {
                            case "String":
                                string stringValue = (string)pair.Value;
                                elements[pair.Key].TrySafeSet(stringValue);
                                if (stringValue != null) options[pair.Key] = stringValue;
                                else options[pair.Key] = "";
                                break;

                            case "Int32":

                                elements[pair.Key].TrySafeSet(pair.Value);
                                options[pair.Key] = pair.Value;
                                break;
                            case "Single":
                                elements[pair.Key].TrySafeSet(pair.Value);
                                options[pair.Key] = pair.Value;
                                break;

                            case "Boolean":
                                elements[pair.Key].TrySafeSet(pair.Value);
                                options[pair.Key] = pair.Value;
                                break;
                        }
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

        public void SaveSettings()
        {
            
            options.Clear();
            foreach (var element in elements)
            {
                switch (element.Value.mode)
                {
                    case SettingElementValueSet.Mode.Dropdown:
                        if (element.Value.settingElement is TMP_Dropdown D)
                        {
                            options.Add(element.Key, D.value);
                        }
                        break;
                    case SettingElementValueSet.Mode.InputField:
                        if (element.Value.settingElement is TMP_InputField I)
                        {
                            options.Add(element.Key, I.text);
                        }
                        break;
                    case SettingElementValueSet.Mode.Toggle:
                        if (element.Value.settingElement is Toggle T)
                        {
                            options.Add(element.Key, T.isOn);
                        }
                        break;
                    case SettingElementValueSet.Mode.Slider:
                        if (element.Value.settingElement is Slider S)
                        {
                            options.Add(element.Key, S.value);
                        }
                        break;
                }
            }
            Debug.Log($"Options count: {elements.Count}");

            foreach (var pair in elements)
            {
                Debug.Log($"{pair.Key} = {pair.Value}");
            }

            string json = JsonSerializer.Serialize(options);
            Debug.Log(json);

            File.WriteAllText(filePath, json);
        }
    }

}