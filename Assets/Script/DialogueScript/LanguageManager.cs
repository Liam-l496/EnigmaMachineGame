using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using System.Collections;

public class LanguageManager : MonoBehaviour
{
    public void SetLanguage(string localeCode)
    {
        StartCoroutine(ChangeLanguage(localeCode));
    }

    private IEnumerator ChangeLanguage(string localeCode)
    {
        yield return LocalizationSettings.InitializationOperation;

        Locale locale =
            LocalizationSettings.AvailableLocales.GetLocale(localeCode);

        if (locale == null)
        {
            Debug.LogError("Locale not found: " + localeCode);
            yield break;
        }

        LocalizationSettings.SelectedLocale = locale;
    }

    void Start()
    {
        SetLanguage("en");
    }
}