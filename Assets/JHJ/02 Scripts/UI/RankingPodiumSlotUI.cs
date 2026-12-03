using TMPro;
using UnityEngine;
using static JJH_Constants;
public class RankingPodiumSlotUI : MonoBehaviour
{
    [SerializeField] private GameObject card;
    [SerializeField] private TMP_Text membersText;
    [SerializeField] private TMP_Text dayCountText;
    [SerializeField] private TMP_Text timeText;


    public void Show(RankingEntry entry)
    {
        membersText.text = string.Join(", ", entry.Members);
        string dayCount = CommonDataLoader.Instance.LoadMainData(MAIN_DAY_COUNT);
        string dayCountChange = dayCount.Replace($"[{NUMBER}]", $"{entry.DayCount}");

        dayCountText.text = dayCountChange;

        timeText.text = TimeFormat.ToPlayTime(entry.PlayTime);
        card.SetActive(true);
    }

    public void Hide()
    {
        card.SetActive(false);
    }
}
