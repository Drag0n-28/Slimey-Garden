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
        public string savingPath;
        public string fileName = "settings.json";
        [NonSerialized] public static Dictionary<string, object> options = new();
        [SerializeField] Dictionary<string, SettingEntry> elements = new();
        private string filePath;

        private void Start()
        {
            savingPath = Application.persistentDataPath;
            string fileContent = "{}";
            filePath = Path.Combine(savingPath, fileName);

            #region settingsInit
            if (elements["Resolution"].settingElement is TMP_Dropdown D)
            {
                D.ClearOptions();
                List<TMP_Dropdown.OptionData> options = new();

                for (int i = Screen.resolutions.Length - 1; i >= 0; i--)
                {
                    Resolution res = Screen.resolutions[i];
                    options.Add(new($"{res.width}х{res.height}"));
                }

                D.AddOptions(options);
            }
            #endregion


            #region settingLoading
            if (File.Exists(filePath))
            {
                fileContent = File.ReadAllText(filePath);
                Dictionary<string, object> loadedOptions = new();

                if (fileContent != "{}")
                {
                    Dictionary<string, JsonElement> savedOptions = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(fileContent);

                    foreach(var pair in savedOptions)
                    {
                        if(pair.Value is JsonElement element)
                        {
                            
                            switch (element.ValueKind)
                            {
                                case JsonValueKind.String:
                                    loadedOptions[pair.Key] = element.GetString();
                                    break;
                                case JsonValueKind.Number:
                                    if(element.TryGetSingle(out float floatValue))
                                    {
                                        loadedOptions[pair.Key] = floatValue;
                                    }
                                    else if(element.TryGetInt32(out int intValue))
                                    {
                                        loadedOptions[pair.Key] = intValue;
                                    }
                                    break;
                                case JsonValueKind.False or JsonValueKind.True:
                                    loadedOptions[pair.Key] = element.GetBoolean();
                                    break;
                            }
                        }
                    }

                    foreach (var pair in loadedOptions)
                    {
                        print(pair.ToString());
                        elements[pair.Key].TrySafeSet(pair.Value);
                        options.Add(pair.Key, pair.Value);
                    }

                    ApplySettings();
                }
            }
            else
            {
                SaveSettings();
            }
            #endregion
        }

        public void ApplySettings()
        {
            Screen.SetResolution(Screen.resolutions[(int)options["Resolution"]].width, Screen.resolutions[(int)options["Resolution"]].height, (bool)options["Fullscreen"]);

            SaveSettings();
        }

        public void SaveSettings()
        {
            options.Clear();
            foreach (var element in elements)
            {
                switch (element.Value.mode)
                {
                    case SettingEntry.Mode.Dropdown:
                        if (element.Value.settingElement is TMP_Dropdown D)
                        {
                            options.Add(element.Key, D.value);
                        }
                        break;
                    case SettingEntry.Mode.InputField:
                        if (element.Value.settingElement is TMP_InputField I)
                        {
                            options.Add(element.Key, I.text);
                        }
                        break;
                    case SettingEntry.Mode.Toggle:
                        if (element.Value.settingElement is Toggle T)
                        {
                            options.Add(element.Key, T.isOn);
                        }
                        break;
                    case SettingEntry.Mode.Slider:
                        if (element.Value.settingElement is Slider S)
                        {
                            options.Add(element.Key, S.value);
                        }
                        break;
                }
            }

            string json = JsonSerializer.Serialize(options);
            Debug.Log(json);
            File.WriteAllText(filePath, json);
        }
    }

}