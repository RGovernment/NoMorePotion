using TMPro;
using UnityEngine;
using static JJH_Constants;

public class RankingRowUI : MonoBehaviour
{
    [SerializeField] private TMP_Text rankText;
    [SerializeField] private TMP_Text membersText;
    [SerializeField] private TMP_Text dayText;
    [SerializeField] private TMP_Text timeText;

    public void Show(int rank, RankingEntry entry)
    {

        rankText.text = rank.ToString();
        membersText.text = string.Join(", ", entry.Members);
        string dayCount = CommonDataLoader.Instance.LoadMainData(MAIN_DAY_COUNT_SHORT);
        string dayCountChange = dayCount.Replace($"[{NUMBER}]", $"{entry.DayCount}");
        dayText.text = $"{dayCountChange}";
        timeText.text = TimeFormat.ToPlayTime(entry.PlayTime);
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
