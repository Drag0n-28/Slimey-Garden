namespace SlimeyGarden.Player.Settings
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text.Json;
    using TMPro;
    using Unity.VisualScripting;
    using UnityEngine;
    using UnityEngine.Rendering;
    using UnityEngine.Rendering.HighDefinition;
    using UnityEngine.SceneManagement;
    using UnityEngine.UI;

    public class Settings : MonoBehaviour
    {
        public string savingPath;
        public string fileName = "settings.json";
        [SerializeField] VolumeProfile profile;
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
                    options.Add(new($"{res.width}х{res.height}@{res.refreshRateRatio}"));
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

                    foreach (var pair in savedOptions)
                    {
                        if (pair.Value is JsonElement element)
                        {

                            switch (element.ValueKind)
                            {
                                case JsonValueKind.String:
                                    loadedOptions[pair.Key] = element.GetString();
                                    break;
                                case JsonValueKind.Number:
                                    if (element.TryGetInt32(out int intValue))
                                    {
                                        loadedOptions[pair.Key] = intValue;
                                    }
                                    else if (element.TryGetSingle(out float floatValue))
                                    {
                                        loadedOptions[pair.Key] = floatValue;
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
                        try
                        {
                            elements[pair.Key].TrySafeSet(pair.Value);
                            options.Add(pair.Key, pair.Value);
                        }
                        catch
                        {
                            Debug.LogError("Something went wrong while settings loading. Settings config file was reseted");
                            SaveSettings();
                            break;
                        }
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
            SaveSettings();

            Resolution res = Screen.resolutions[^((int)options["Resolution"] + 1)];
            Screen.SetResolution(res.width, res.height, (bool)options["Fullscreen"] ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed, res.refreshRateRatio);
            QualitySettings.lodBias = (float)options["ObjectDistance"];
            QualitySettings.globalTextureMipmapLimit = (int)options["TextureResolution"];
            QualitySettings.anisotropicFiltering = (bool)options["AnisotropicFiltering"] ? AnisotropicFiltering.Enable : AnisotropicFiltering.Disable;
            QualitySettings.shadowDistance = (float)options["ShadowDistance"];
            QualitySettings.terrainDetailDistance = (float)options["GrassDistance"];
            QualitySettings.terrainPixelError = 5f - (float)options["TerrainDetailDistance"];
            QualitySettings.terrainDetailDensityScale = (float)options["GrassDensity"] / 100;
            profile.TryGet<GlobalIllumination>(out  var GO);
            GO.active = (bool)options["ScreenSpaceEffects"];
            profile.TryGet<ScreenSpaceAmbientOcclusion>(out var SSAO);
            SSAO.active = (bool)options["ScreenSpaceEffects"];
            profile.TryGet<ScreenSpaceReflection>(out var SSR);
            SSR.active = (bool)options["ScreenSpaceEffects"];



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
            File.WriteAllText(filePath, json);
        }
        public void Quit()
        {
            Application.Quit();
        }

        public void StartGame()
        {
            SceneManager.LoadScene(1);
        }
    }


}