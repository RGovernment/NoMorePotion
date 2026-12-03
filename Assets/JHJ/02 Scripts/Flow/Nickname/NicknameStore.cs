using UnityEngine;

public class NicknameStore
{
    private const string NICKNAME_KEY = "Nickname";
    public const int MAX_LENGTH = 12;     // 현재는 12자, 한글/영문 너비 기준 제한은 추후 논의필요

    public string Load()
    {
        return PlayerPrefs.GetString(NICKNAME_KEY, "");
    }

    public void Save(string name)
    {
        PlayerPrefs.SetString(NICKNAME_KEY, name);
        PlayerPrefs.Save();
    }

    public string CreateDefault()
    {
        return "Player" + Random.Range(1000, 10000);
    }
}
