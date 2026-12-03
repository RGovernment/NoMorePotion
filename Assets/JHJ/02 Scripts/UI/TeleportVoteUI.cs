using Photon.Pun;
using R3;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

using static JJH_Constants;

using SF = UnityEngine.SerializeField;

public class TeleportVoteUI : MonoBehaviour
{
    [SF] private CanvasGroup group;
    [SF] private TMP_Text requestText;
    [SF] private TMP_Text timeText;
    [SF] private TMP_Text countText;
    [SF] private TMP_Text resultText;
    [SF] private Image timerFill;
    [SF] private Image[] slots;
    [SF] private Sprite emptySprite;
    [SF] private Sprite selectedSprite;
    [SF] private Image[] slotIcons;     // 슬롯 안 User 아이콘
    [SF] private Color onColor = new Color(1f, 0.82f, 0.35f);
    [SF] private Color offColor = new Color(0.55f, 0.5f, 0.44f);
    [SF] private GameObject keyGuide;
    [SF] private GameObject waitingText;
    [SF] private GameObject deadText;
    [SF] private float resultSeconds = 1.5f;


    private int deadline;
    private int totalMs;
    private bool isOpen;
    private float hideAt;       // 결과 표시 후 숨길 시간
    private CastleTeleportManager manager;



    private void Start()
    {
        SetVisible(false);

        manager = CastleTeleportManager.Instance;
        if (manager == null)
        {
            Debug.LogWarning("[TeleportVoteUI] CastleTeleportManager 인스턴스 없음");
            return;
        }

        manager.VoteOpened.Subscribe(OnOpened).AddTo(this);
        manager.VoteProgress.Subscribe(OnProgress).AddTo(this);
        manager.VoteClosed.Subscribe(OnClosed).AddTo(this);
    }

    private void Update()
    {
        if (hideAt > 0 && Time.time >= hideAt)
        {
            SetVisible(false);
            hideAt = 0;
        }

        if (!isOpen)
            return;

        int remaining = Mathf.Max(0, deadline - PhotonNetwork.ServerTimestamp);
        timerFill.fillAmount = (float)remaining / totalMs;

        string timeString = CommonDataLoader.Instance.LoadIngameData(INGAME_TIME_SECONDS);
        string timeStringChange = timeString
            .Replace($"[{TIME}]", $"{Mathf.CeilToInt((float)remaining / 1000)}");

        timeText.text = timeStringChange;

        RefreshFooter();

        if (manager.HasAnswered)
            return;

        if (!manager.IsLocalActive())
            return;

        if (InputManager.Instance == null || !InputManager.Instance.HasGameplayInput)
            return;

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.f1Key.wasPressedThisFrame)
            manager.Answer(true);

        else if (Keyboard.current.f2Key.wasPressedThisFrame)
            manager.Answer(false);
    }

    #region 알림처리
    private void OnOpened((string requester, int deadline) data)
    {
        hideAt = 0;
        this.deadline = data.deadline;
        totalMs = Mathf.Max(1, deadline - PhotonNetwork.ServerTimestamp);

        string dayString = CommonDataLoader.Instance.LoadIngameData(INGAME_VOTE_REQUEST);
        string dayStringChange = dayString.Replace($"[{NAME}]", $"{data.requester}");

        requestText.text = dayStringChange;

        resultText.gameObject.SetActive(false);
        isOpen = true;
        SetVisible(true);
    }

    private void OnProgress((int agreed, int total) data)
    {
        countText.text = $"{data.agreed}/{data.total}";
        for(int i = 0; i < slots.Length; i++)
        {
            slots[i].gameObject.SetActive(i < data.total);
            bool on = i < data.agreed;
            slots[i].sprite = on ? selectedSprite : emptySprite;
            slotIcons[i].color = on ? onColor : offColor;
        }
    }

    private void OnClosed((VoteCloseReason reason, string name) data)
    {
        isOpen = false;
        string msg = ReasonText(data.reason, data.name);
        keyGuide.SetActive(false);
        waitingText.SetActive(false);
        deadText.SetActive(false);

        resultText.text = msg;
        resultText.gameObject.SetActive(true);
        NetworkFlowManager.Instance?.AddSystemChat(msg);
        hideAt = Time.time + resultSeconds;
    }

    private string ReasonText(VoteCloseReason reason, string name)
    {
        SystemNoticeType type;

        switch (reason)
        {
            case VoteCloseReason.Passed:        type = SystemNoticeType.VotePassed; break;
            case VoteCloseReason.PlayerChanged: type = SystemNoticeType.VotePlayerChanged; break;
            case VoteCloseReason.Rejected:      type = SystemNoticeType.VoteRejected; break;
            case VoteCloseReason.TimeOut:       type = SystemNoticeType.VoteTimeOut; break;
            case VoteCloseReason.Dead:          type = SystemNoticeType.VoteDead; break;

            default:
                Debug.LogWarning($"[TeleportVoteUI] 알림 문구가 없는 VoteCloseReason: {reason}");
                return "";
        }

        return SystemNotice.GetText(type, name);
    }
    #endregion

    #region 메서드
    private void SetVisible(bool visible)
    {
        group.alpha = visible ? 1 : 0;
        group.blocksRaycasts = visible;
    }

    private void RefreshFooter()
    {
        bool answered = manager.HasAnswered;
        bool alive = manager.IsLocalActive();

        waitingText.SetActive(answered);
        deadText.SetActive(!answered && !alive);
        keyGuide.SetActive(!answered && alive);
    }
    #endregion
}
