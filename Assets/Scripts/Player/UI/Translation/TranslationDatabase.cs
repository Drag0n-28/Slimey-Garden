namespace SlimeyGarden.Player.UI.Translation
{
    using System.Collections.Generic;
    using UnityEngine;

    public static class TranslationDatabase
    {
        public static string currentLanguage = "english";
        public static Dictionary<(string, string), string> languages = new();
        static TranslationDatabase()
        {
            //=======English==========
            languages.Add(("english", "title"), "Slimey Garden");
            languages.Add(("english", "inventory"), "Inventory");
            languages.Add(("english", "equipment"), "Equipment");
            languages.Add(("english", "storage"), "Storage");
            languages.Add(("english", "workbench"), "Workbench");
            languages.Add(("english", "throw"), "Throw");
            languages.Add(("english", "still_undone"), "Still undone :\\");
            languages.Add(("english", "no_storage_selected"), "No storage selected");
            languages.Add(("english", "enter_name_placeholder"), "Enter name...");
            //=======Русский==========
            languages.Add(("russian", "title"), "Slimey Garden");
            languages.Add(("russian", "inventory"), "Инвентарь");
            languages.Add(("russian", "equipment"), "Экипировка");
            languages.Add(("russian", "storage"), "Хранилище");
            languages.Add(("russian", "workbench"), "Рабочий стол");
            languages.Add(("russian", "throw"), "Выборсить");
            languages.Add(("russian", "still_undone"), "Ещё не готово :\\");
            languages.Add(("russian", "enter_name_placeholder"), "Введите имя...");
            languages.Add(("russian", "no_storage_selected"), "Хранилище не выбрано");
        }

        public static void SetLanguage(string language)
        {
            currentLanguage = language;
            foreach (var text in MonoBehaviour.FindObjectsByType<TranslatableText>(FindObjectsInactive.Include))
            {
                text.Translate();
            }
        }

        public static string GetTranslation(string language, string key)
        {
            try
            {
                return languages[(language, key)];
            }
            catch
            {
                Debug.LogError($"The translation {key} in {language} is doesn't exists");
                return key;
            }
        }

        public static string GetTranslation(string key)
        {
            try
            {
                return languages[(currentLanguage, key)];
            }
            catch
            {
                Debug.LogError($"The translation {key} in {currentLanguage} is doesn't exists");
                return key;
            }
        }

    }

}