using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

using static JJH_Constants;

using SF = UnityEngine.SerializeField;
using MoreMountains.Tools;
using TMPro;
using Photon.Pun;
using DamageNumbersPro;
using UnityEngine.InputSystem;

public class SettingsPopupUI : MonoBehaviour
{

    [Header("설정 공용")]
    [SF] private Button closeBtn;
    [SF] private ConfirmPopupUI confirmPopup;

    [Header("탭")]
    [SF] private Toggle[] tabs;         // 같은 순서의 pages와 짝 (0번이 열릴 때 기본 탭)
    [SF] private GameObject[] pages;

    [Header("사운드")]
    [SF] private Slider masterSlider;
    [SF] private Slider bgmSlider;
    [SF] private Slider sfxSlider;
    [SF] private TMP_Text masterText;
    [SF] private TMP_Text bgmText;
    [SF] private TMP_Text sfxText;

    [Header("미니맵")]
    [SF] private Toggle minimapRotateToggle;
    [SF] private Toggle minimapFixedToggle;

    //JJH 추가
    [Header("언어 설정")]
    [SF] private TextMeshProUGUI LocalizationText;
    [SF] private Button leftBtn;
    [SF] private Button rightBtn;
    [SF] private Image[] dotList;
    [SF] private Color activeDotColor;
    [SF] private Color DeactiveDotColor;

    [Header("하단 버튼 (씬마다 다르게 보임)")]
    [SF] private Button tutorialBtn;    // 타이틀
    [SF] private Button gameSaveBtn;    // 인게임 싱글 + 슬롯 있을 때
    [SF] private Button leaveBtn;       // 로비, 인게임
    [SF] private Button quitBtn;        // 항상
    [SF] private DamageNumber saveNotice;
    [SF] private RectTransform noticeCanvas;

    private bool isInGame;
    private DamageNumber activeNotice;  // 지금 떠 있는 알림 (설정창 닫을때 바로 지우기 위해)

    public bool IsOpen => gameObject.activeSelf;

    private void Awake()
    {
        closeBtn.onClick.AddListener(Close);
        quitBtn.onClick.AddListener(() => QuitFlow().Forget());
        tutorialBtn.onClick.AddListener(() => TutorialFlow().Forget());
        leaveBtn.onClick.AddListener(() => ToTitleFlow().Forget());
        gameSaveBtn.onClick.AddListener(() => OnGameSave());
        leftBtn.onClick.AddListener(() => Move(-1));
        rightBtn.onClick.AddListener(() => Move(1));

        for (int i = 0; i < tabs.Length; i++)
        {
            int index = i;      // 람다가 같은 i를 잡지 않도록 복사
            tabs[i].onValueChanged.AddListener(isOn => { if (isOn) ShowPage(index); });
        }

        masterSlider.onValueChanged.AddListener(OnMasterChanged);
        bgmSlider.onValueChanged.AddListener(OnBgmChanged);
        sfxSlider.onValueChanged.AddListener(OnSfxChanged);
        minimapRotateToggle.onValueChanged.AddListener(OnMinimapRotateChanged);
    }

    private void OnEnable() => Refresh();

    #region 열기/닫기
    public void Open()
    {
        if (gameObject.activeSelf)
            return;

        NetworkFlowManager manager = NetworkFlowManager.Instance;
        FlowState state = manager != null ? manager.CurrentState : FlowState.Title;
        isInGame = state == FlowState.InGame;

        RefreshActions(state);

        // 사운드 탭
        InitSlider(masterSlider, masterText, MMSoundManager.MMSoundManagerTracks.Master);
        InitSlider(bgmSlider, bgmText, MMSoundManager.MMSoundManagerTracks.Music);
        InitSlider(sfxSlider, sfxText, MMSoundManager.MMSoundManagerTracks.Sfx);

        // 미니맵 탭
        bool rotate = MinimapSettings.RotateWithPlayer;
        Toggle onOption = rotate ? minimapRotateToggle : minimapFixedToggle;
        Toggle offOption = rotate ? minimapFixedToggle : minimapRotateToggle;
        onOption.SetIsOnWithoutNotify(true);
        offOption.SetIsOnWithoutNotify(false);

        // 항상 첫 탭부터
        SelectTab(0);

        if (isInGame)
            LockGameplay(true);

        gameObject.SetActive(true);
    }

    public void Close()
    {
        if (!gameObject.activeSelf)
            return;

        ClearNotice();

        MMSoundManager.Instance.SaveSettings();
        MinimapSettings.Save();

        if (isInGame)
            LockGameplay(false);

        gameObject.SetActive(false);
    }

    private void LockGameplay(bool locked)
    {
        InputManager input = InputManager.Instance;
        if (input == null)
            return;

        input.SetCursorLocked(locked);
        input.SetInputEnabled(!locked);
    }

    #endregion

    #region 탭
    // 창이 꺼진 상태에선 ToggleGroup이 다른 탭을 꺼주지 않아서 전부 직접 맞춤
    private void SelectTab(int index)
    {
        for (int i = 0; i < tabs.Length; i++)
            tabs[i].SetIsOnWithoutNotify(i == index);

        ShowPage(index);
    }

    private void ShowPage(int index)
    {
        for (int i = 0; i < pages.Length; i++)
            pages[i].SetActive(i == index);
    }
    #endregion

    #region 하단 버튼
    // 씬(상태)에 맞는 버튼만 보이게
    private void RefreshActions(FlowState state)
    {
        bool canSave = isInGame && PhotonNetwork.OfflineMode && SaveSession.HasSlot();

        tutorialBtn.gameObject.SetActive(state == FlowState.Title);
        gameSaveBtn.gameObject.SetActive(canSave);
        leaveBtn.gameObject.SetActive(state == FlowState.Lobby || isInGame);
        quitBtn.gameObject.SetActive(true);
    }
    #endregion

    #region 사운드

    private void OnMasterChanged(float v)
    {
        MMSoundManager.Instance.SetVolumeMaster(v);
        SetPercentText(masterText, v);
    }

    private void OnBgmChanged(float v)
    {
        MMSoundManager.Instance.SetVolumeMusic(v);
        SetPercentText(bgmText, v);
    }

    private void OnSfxChanged(float v)
    {
        MMSoundManager.Instance.SetVolumeSfx(v);
        SetPercentText(sfxText, v);
    }

    private void SetPercentText(TMP_Text text, float v)
    {
        text.text = $"{Mathf.RoundToInt(v * 100)}%";
    }

    private void InitSlider(Slider slider, TMP_Text text, MMSoundManager.MMSoundManagerTracks track)
    {
        float v = MMSoundManager.Instance.GetTrackVolume(track, false);
        slider.SetValueWithoutNotify(v);
        SetPercentText(text, v);
    }

    #endregion

    #region 기타
    private async UniTaskVoid ToTitleFlow()
    {
        NetworkFlowManager manager = NetworkFlowManager.Instance;
        if (manager == null)
        {
            Debug.LogError("[SettingsPopupUI] NetworkFlowManager 없음");
            return;
        }

        string message = !isInGame ? INGAME_CONFIRM_TO_TITLE
                : PhotonNetwork.OfflineMode && SaveSession.HasSlot() ? INGAME_CONFIRM_LEAVE_UNSAVED
                : PhotonNetwork.OfflineMode ? INGAME_CONFIRM_QUIT_TO_TITLE  // 추후 튜토리얼에서 사용될 예정
                : INGAME_CONFIRM_LEAVE_TO_LOBBY;

        string messageText = CommonDataLoader.Instance.LoadIngameData(message);

        if (!await Confirm(messageText))
            return;

        Close();

        if (isInGame)
        {
            InputManager input = InputManager.Instance;
            if (input != null)
            {
                input.FocusCursor();
            }
            manager.RequestLeaveGame();
        }
        else
        {
            manager.RequestReturnToTitle();
        }
    }

    private async UniTaskVoid TutorialFlow()
    {
        NetworkFlowManager manager = NetworkFlowManager.Instance;

        if (manager == null)
        {
            Debug.LogError("[SettingsPopupUI] NetworkFlowManager 없음");
            return;
        }

        if (!await Confirm(CommonDataLoader.Instance.LoadIngameData(INGAME_ACTIVE_TUTORIAL)))
            return;

        Close();
        manager.RequestStartTutorial();
    }

    private async UniTaskVoid QuitFlow()
    {
        if (!await Confirm(CommonDataLoader.Instance.LoadIngameData(INGAME_EXIT_GAME_TEXT)))
            return;

        Close();
        QuitGame.Quit();
    }

    // 확인 팝업이 없으면 바로 진행
    private UniTask<bool> Confirm(string message)
    {
        return confirmPopup != null ? confirmPopup.ShowAsync(message) : UniTask.FromResult(true);
    }
    #endregion

    #region 미니맵
    private void OnMinimapRotateChanged(bool isOn)
    {
        MinimapSettings.RotateWithPlayer = isOn;
    }
    #endregion

    #region 게임저장
    private void OnGameSave()
    {
        if (SaveManager.Instance == null)
            return;

        SaveResult result = SaveManager.Instance.SaveNow();

        string message = CommonDataLoader.Instance.LoadIngameData(INGAME_SAVE_STATE_UNKNOWN);

        switch (result)
        {
            case SaveResult.Saved:
                message = CommonDataLoader.Instance.LoadIngameData(INGAME_SAVE_COMPLATE_STATE); 
                break;

            case SaveResult.BlockedAtNight:
                if (SaveManager.Instance.LastSavedDay > 0)
                {
                    string nightSave = 
                        CommonDataLoader.Instance.LoadIngameData(INGAME_SAVE_BLOCKED_AT_NIGHT_STATE);

                    string nightSaveChange = 
                        nightSave.Replace($"[{NUMBER}]", 
                        $"{SaveManager.Instance.LastSavedDay}");

                    message = nightSaveChange;
                }
                else
                    message = 
                        CommonDataLoader.Instance.LoadIngameData(INGAME_SAVE_BLOCKED_AT_NIGHT_STATE);
                break;

            case SaveResult.Failed:
                message = CommonDataLoader.Instance.LoadIngameData(INGAME_SAVE_FAIL_STATE);
                break;

            default:
                break;
        }

        ShowNotice(message);
    }

    // DamageNumberPro로 노티스 보여줌
    private void ShowNotice(string message)
    {
        if (saveNotice == null || noticeCanvas == null || Mouse.current == null)
            return;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            noticeCanvas,
            Mouse.current.position.ReadValue(),
            null,
            out Vector2 localPoint);

        ClearNotice();
        activeNotice = saveNotice.SpawnGUI(noticeCanvas, localPoint + new Vector2(0, 50), message);
    }

    private void ClearNotice()
    {
        if (activeNotice != null && activeNotice.gameObject.activeSelf)
            activeNotice.DestroyDNP();

        activeNotice = null;
    }
    #endregion

    //JJH
    #region 언어 설정

    private void Move(int step)
    {
        int count = LanguageSettings.Count;
        int next = ((int)LanguageSettings.Current + step + count) % count;

        LanguageSettings.Set((GameLanguage)next);
        Refresh();
        for (int i = 0; i < dotList.Length; i++)
        {
            if (i == next)
                dotList[i].color = activeDotColor;
            else
                dotList[i].color = DeactiveDotColor;
        }
    }

    private void Refresh()
    {
        LocalizationText.text = GetDisplayName(LanguageSettings.Current);
    }

    /// <summary>
    /// 언어 이름은 해당 언어로 표시 
    /// </summary>
    private static string GetDisplayName(GameLanguage language) => language switch
    {
        GameLanguage.KR => "한국어",
        GameLanguage.EN => "English",
        _ => language.ToString(),
    };

    #endregion
}
