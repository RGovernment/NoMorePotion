using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static JJH_Constants;

using SF = UnityEngine.SerializeField;

public class SaveSlotUI : MonoBehaviour
{
    [SF] private Toggle toggle;
    [SF] private TMP_Text slotNumberText;
    [SF] private TMP_Text titleText;
    [SF] private TMP_Text detailText;
    [SF] private TMP_Text playTimeText;
    [SF] private TMP_Text dateText;


    private int slot;

    public bool IsSelected => toggle.isOn;

    
    public SaveData Data { get; private set; }
    public bool HasData => Data != null;


    public void Setup(int slot, Action onChanged)
    {
        this.slot = slot;
        string slotText = CommonDataLoader.Instance.LoadMainData(MAIN_SAVE_SLOT);
        slotNumberText.text = $"{slotText} {slot + 1}";

        toggle.onValueChanged.AddListener(_ => onChanged());
    }

    public void Refresh()
    {
        SaveStore.TryLoad(slot, out SaveData loaded);
        Data = loaded;
        string emptySlotText = CommonDataLoader.Instance.LoadMainData(MAIN_EMPTY_SAVE_SLOT);
        string savePlayTimeText = CommonDataLoader.Instance.LoadMainData(MAIN_SAVE_PLAY_TIME);
        string saveTimeText = CommonDataLoader.Instance.LoadMainData(MAIN_SAVE_TIME);
        if (!HasData)
        {
            titleText.text = $"{emptySlotText}";
            detailText.text = "";
            playTimeText.text = $"{savePlayTimeText} - ";
            dateText.text = $"{saveTimeText} -";
        }
        else
        {
            string dayText = CommonDataLoader.Instance.LoadMainData(MAIN_DAY_COUNT_SHORT);
            string dayTextChange = dayText.Replace($"[{NUMBER}]", $"{Data.Clock.DayCount}");
            string bossText = CommonDataLoader.Instance.LoadMainData(MAIN_SAVE_BOSS_TEXT);
            titleText.text = $"{dayTextChange}";
            detailText.text = $"{bossText} {Data.ClearedBossArea?.Count ?? 0} / 6";
            playTimeText.text = $"{savePlayTimeText}  {TimeFormat.ToPlayTime(Data.Clock.TotalElapsed)}";
            dateText.text = $"{saveTimeText}  {Data.SavedAt:yyyy.MM.dd HH:mm}";
        }
    }

    public void SetSelected(bool selected)
    {
        toggle.SetIsOnWithoutNotify(selected);
    }
}
