namespace SlimeyGarden.Player.UI.Translation
{
    using TMPro;
    using UnityEngine;
    using UnityEngine.UIElements;

    public class TranslatableText : MonoBehaviour
    {
        private TMP_Text text;
        private string key;

        private void Start()
        {
            text = GetComponent<TMP_Text>();
            key = text.text;
            Translate();
        }

        public void Translate()
        {
            text.text = TranslationDatabase.languages[(TranslationDatabase.currentLanguage, key)];
        }
    }

}