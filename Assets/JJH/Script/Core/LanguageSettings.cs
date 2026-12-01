using System;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public enum GameLanguage
{
    KR,
    EN,
}

public static class LanguageSettings
{
    private const string PREF_KEY = "GameLanguage";

    public static event Action OnChanged;

    public static GameLanguage Current { get; private set; } = Load();

    /// <summary>
    /// 지원 언어 개수
    /// </summary>
    public static int Count => Enum.GetValues(typeof(GameLanguage)).Length;

    /// <summary>
    /// 리소스 파일 접미사 ("KR", "EN")
    /// </summary>
    public static string Code => Current.ToString();

    public static void Set(GameLanguage language)
    {
        if (Current == language) return;

        Current = language;
        PlayerPrefs.SetInt(PREF_KEY, (int)language);
        PlayerPrefs.Save();

        ApplyUnityLocale();     // Unity Localization 테이블
        OnChanged?.Invoke();    // JSON 로더
    }

    /// <summary>
    /// 저장된 값이 없으면 기기 언어 기준 (한국어면 KR, 아니면 EN)
    /// </summary>
    private static GameLanguage Load()
    {
        if (PlayerPrefs.HasKey(PREF_KEY))
        {
            int saved = PlayerPrefs.GetInt(PREF_KEY);
            if (Enum.IsDefined(typeof(GameLanguage), saved))
                return (GameLanguage)saved;
        }

        return Application.systemLanguage == SystemLanguage.Korean ? 
            GameLanguage.KR : GameLanguage.EN;
    }

    /// <summary>
    /// 유니티 Localization 변경용 상수
    /// </summary>
    /// <param name="language"></param>
    /// <returns></returns>
    private static string LocaleCode(GameLanguage language) => language switch
    {
        GameLanguage.KR => "ko-KR",
        GameLanguage.EN => "en-US",
        _ => "en-US",
    };

    /// <summary>
    /// 유니티 Localization 변경 함수
    /// </summary>
    public static void ApplyUnityLocale()
    {
        Locale locale = 
            LocalizationSettings.AvailableLocales.GetLocale(LocaleCode(Current));

        if (locale != null)
            LocalizationSettings.SelectedLocale = locale;
    }
}
