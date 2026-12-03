using UnityEngine;
using Photon.Pun;
using SF = UnityEngine.SerializeField;
using System.Collections.Generic;
using R3;
using Hashtable = ExitGames.Client.Photon.Hashtable;
using PhotonPlayer = Photon.Realtime.Player;
using Cysharp.Threading.Tasks;
using MoreMountains.Tools;
using static JJH_Constants;

public class CastleTeleportManager : MonoBehaviourPunCallbacks
{
    public static CastleTeleportManager Instance { get; private set; }

    [SF] private float voteSec = 15f;       // 투표시간
    [SF] private float retryCooldownSec = 3f;   // 재투표 대기시간
    [SF] private Transform[] arrivalPoints;
    [SF] private float fadeSeconds = 0.4f;


    private HashSet<int> agreed = new HashSet<int>(); // 동의한 플레이어 ActorNum
    private int voteDeadline;
    private float cooldownUntil;
    private bool isVoteOpen;
    private bool hasAnswered;
    private int deadline;
    private bool masterVoting;   //방장 전용
    private Player cachedPlayer;


    private Subject<(string requester, int deadline)> voteOpened = new Subject<(string requester, int deadline)>();
    private Subject<(int agreed, int total)> voteProgress = new Subject<(int agreed, int total)>();
    private Subject<(VoteCloseReason reason, string name)> voteClosed = new Subject<(VoteCloseReason reason, string name)>();
    private Subject<CastleStage> stageChanged = new Subject<CastleStage>();


    public Observable<(string requester, int deadline)> VoteOpened => voteOpened;
    public Observable<(int agreed, int total)> VoteProgress => voteProgress;
    public Observable<(VoteCloseReason reason, string name)> VoteClosed => voteClosed;
    public Observable<CastleStage> StageChanged => stageChanged;
    public CastleStage Stage => RoomProps.GetCastleStage(PhotonNetwork.CurrentRoom);
    public bool HasAnswered => hasAnswered;

    #region 생명주기

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Debug.LogWarning("[CastleTeleportManager] Instance 이미 있음");
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;

        voteOpened?.Dispose();
        voteClosed?.Dispose();
        voteProgress?.Dispose();
        stageChanged?.Dispose();

        if (cachedPlayer != null)
            cachedPlayer.OnDead -= OnLocalDead;
    }

    private void Update()
    {
        if (!PhotonNetwork.IsMasterClient || !masterVoting)
            return;

        if (PhotonNetwork.ServerTimestamp - voteDeadline >= 0)
            CloseVote(VoteCloseReason.TimeOut);
    }
    #endregion


    #region 로컬 요청·응답
    public bool TryRequestVote(out SystemNoticeType failReason)
    {
        failReason = default;   // 성공일 땐 쓰지 않음

        if (!AreaBossProgress.IsAllCleared())
        {
            failReason = SystemNoticeType.VoteBlockedBossRemain;
            return false;
        }

        if (Stage != CastleStage.Ready)
        {
            failReason = SystemNoticeType.VoteBlockedInProgress;
            return false;
        }

        if (!IsLocalActive())
        {
            failReason = SystemNoticeType.VoteBlockedDead;
            return false;
        }

        photonView.RPC(nameof(RpcRequestVote), RpcTarget.MasterClient);
        return true;
    }

    public void Answer(bool yes)
    {
        if (!isVoteOpen || hasAnswered)
            return;

        if (!IsLocalActive())
            return;

        hasAnswered = true;
        photonView.RPC(nameof(RpcAnswer), RpcTarget.MasterClient, yes);
    }

    private void OnLocalDead(Vector3 pos)
    {
        if (!isVoteOpen || !hasAnswered)
            return;

        photonView.RPC(nameof(RpcAgreedDied), RpcTarget.MasterClient);
    }

    public void OnLocalRespawned()
    {
        if (PlayerProps.IsInCastle(PhotonNetwork.LocalPlayer))
            SetLocalInCastle(false);
    }    
    #endregion

    #region Master판정
    private void SetStage(CastleStage stage)
    {
        if (!PhotonNetwork.IsMasterClient || PhotonNetwork.CurrentRoom == null)
            return;

        PhotonNetwork.CurrentRoom.SetCustomProperties(new Hashtable { { RoomProps.CASTLE_STAGE, (int)stage } });
    }

    private void BroadcastProgress()
    {
        photonView.RPC(nameof(RpcVoteProgress), RpcTarget.All, agreed.Count, PhotonNetwork.CurrentRoom.PlayerCount);
    }

    private void CloseVote(VoteCloseReason reason, string name = "")
    {
        masterVoting = false;
        SetStage(CastleStage.Ready);
        cooldownUntil = Time.realtimeSinceStartup + retryCooldownSec;
        agreed.Clear();
        photonView.RPC(nameof(RpcCloseVote), RpcTarget.All, (int)reason, name);
    }

    // 모두 동의
    private void Pass()
    {
        masterVoting = false;
        SetStage(CastleStage.InCastle);
        agreed.Clear();
        photonView.RPC(nameof(RpcCloseVote), RpcTarget.All, (int)VoteCloseReason.Passed, "");
        SendTeleport();
    }

    private void CheckPassed()
    {
        if (agreed.Count >= PhotonNetwork.CurrentRoom.PlayerCount)
            Pass();
    }

    private void SendTeleport()
    {
        if (arrivalPoints == null || arrivalPoints.Length == 0)
        {
            Debug.LogWarning("[CastleTeleportManager] 텔레포트 도착 장소 없음");
            return;
        }

        PhotonPlayer[] players = PhotonNetwork.PlayerList;

        for (int i = 0; i < players.Length; i++)
            photonView.RPC(nameof(RpcTeleport), players[i], i%arrivalPoints.Length);
    }

    private void CheckAllReturned()
    {
        if (!PhotonNetwork.IsMasterClient)
            return;

        if (Stage != CastleStage.InCastle && Stage != CastleStage.Fighting)
            return;

        foreach (PhotonPlayer player in PhotonNetwork.PlayerList)
        {
            if (PlayerProps.IsInCastle(player))
                return;
        }

        SetStage(CastleStage.Ready);
        photonView.RPC(nameof(RpcNotify), RpcTarget.All, (int)SystemNoticeType.AllReturnedToTown);
    }

    private void CheckGathered()
    {
        if (!PhotonNetwork.IsMasterClient)
            return;

        if (Stage != CastleStage.InCastle)
            return;

        int inCastleCount = 0;
        foreach(PhotonPlayer player in PhotonNetwork.PlayerList)
        {
            if (!PlayerProps.IsInCastle(player))
                continue;

            inCastleCount++;

            if (!PlayerProps.IsInGather(player))
                return;
        }

        if (inCastleCount == 0)
            return;

        SetStage(CastleStage.Fighting);
        photonView.RPC(nameof(RpcNotify), RpcTarget.All, (int)SystemNoticeType.FightStarted);
    }

    [PunRPC]
    private void RpcRequestVote(PhotonMessageInfo info)
    {
        if (!PhotonNetwork.IsMasterClient)
            return;

        if (!AreaBossProgress.IsAllCleared() || masterVoting || Stage != CastleStage.Ready)
            return;

        if (Time.realtimeSinceStartup < cooldownUntil)
        {
            photonView.RPC(nameof(RpcNotify), info.Sender, (int)SystemNoticeType.RetryLater);
            return;
        }

        agreed.Clear();

        if (PhotonNetwork.CurrentRoom.PlayerCount >= 2)
            agreed.Add(info.Sender.ActorNumber);

        voteDeadline = PhotonNetwork.ServerTimestamp + (int)(voteSec*1000);     //ServerTimeStamp = 밀리초
        masterVoting = true;
        SetStage(CastleStage.Voting);
        photonView.RPC(nameof(RpcOpenVote), RpcTarget.All, info.Sender.ActorNumber, voteDeadline);
        BroadcastProgress();
    }

    [PunRPC]
    private void RpcAnswer(bool yes, PhotonMessageInfo info)
    {
        if (!PhotonNetwork.IsMasterClient)
            return;

        if (!masterVoting)
            return;

        if(!yes)
        {
            CloseVote(VoteCloseReason.Rejected, info.Sender.NickName);
            return;
        }

        agreed.Add(info.Sender.ActorNumber);
        BroadcastProgress();
        CheckPassed();
    }

    [PunRPC]
    private void RpcAgreedDied(PhotonMessageInfo info)
    {
        if (!PhotonNetwork.IsMasterClient || !masterVoting)
            return;

        if (!agreed.Contains(info.Sender.ActorNumber))
            return;

        CloseVote(VoteCloseReason.Dead, info.Sender.NickName);
    }
    #endregion

    #region 각자 수신
    [PunRPC]
    // 문장 대신 알림 종류 번호를 받아서 각자 자기 언어로 표시 (Photon은 직접 만든 enum을 못 보내서 int)
    private void RpcNotify(int type, PhotonMessageInfo info)
    {
        if (info.Sender != PhotonNetwork.MasterClient)
            return;

        SystemNotice.Show((SystemNoticeType)type);
    }

    [PunRPC]
    private void RpcVoteProgress(int agreed, int total, PhotonMessageInfo info)    
    {
        if (info.Sender != PhotonNetwork.MasterClient)
            return;

        voteProgress.OnNext((agreed, total));
    }

    [PunRPC]
    private void RpcOpenVote(int requesterActor, int deadline, PhotonMessageInfo info)
    {
        if (info.Sender != PhotonNetwork.MasterClient)
            return;

        PhotonPlayer requester = PhotonNetwork.CurrentRoom.GetPlayer(requesterActor);
        
        string requesterName = requester != null ? requester.NickName :
            CommonDataLoader.Instance.LoadIngameData(INGAME_SOMEONE);

        isVoteOpen = true;
        this.deadline = deadline;
        hasAnswered = requesterActor == PhotonNetwork.LocalPlayer.ActorNumber
            && PhotonNetwork.CurrentRoom.PlayerCount >= 2;

        voteOpened.OnNext((requesterName, deadline));
    }

    [PunRPC]
    private void RpcCloseVote(int reason, string name, PhotonMessageInfo info)
    {
        if (info.Sender != PhotonNetwork.MasterClient)
            return;

        isVoteOpen = false;
        hasAnswered = false;
        voteClosed.OnNext(((VoteCloseReason)reason, name));
    }

    #endregion

    #region 인원변화
    public override void OnPlayerEnteredRoom(PhotonPlayer newPlayer)
    {
        base.OnPlayerEnteredRoom(newPlayer);
        if (PhotonNetwork.IsMasterClient && masterVoting)
            CloseVote(VoteCloseReason.PlayerChanged);
    }

    public override void OnPlayerLeftRoom(PhotonPlayer otherPlayer)
    {
        base.OnPlayerLeftRoom(otherPlayer);
        CheckAllReturned();
        CheckGathered();

        if (!PhotonNetwork.IsMasterClient || !masterVoting)
            return;

        agreed.Remove(otherPlayer.ActorNumber);
        BroadcastProgress();
        CheckPassed();
    }

    public override void OnMasterClientSwitched(PhotonPlayer newMasterClient)
    {
        base.OnMasterClientSwitched(newMasterClient);
        if (PhotonNetwork.LocalPlayer != newMasterClient)
            return;

        if (Stage == CastleStage.Voting)
            CloseVote(VoteCloseReason.PlayerChanged);

        CheckAllReturned();
        CheckGathered();
    }

    public override void OnPlayerPropertiesUpdate(PhotonPlayer targetPlayer, Hashtable changedProps)
    {
        base.OnPlayerPropertiesUpdate(targetPlayer, changedProps);
        if (changedProps.ContainsKey(PlayerProps.IN_CASTLE))
            CheckAllReturned();

        if (changedProps.ContainsKey(PlayerProps.IN_CASTLE) || changedProps.ContainsKey(PlayerProps.IN_GATHER))
            CheckGathered();
    }

    public override void OnRoomPropertiesUpdate(Hashtable propertiesThatChanged)
    {
        base.OnRoomPropertiesUpdate(propertiesThatChanged);
        if (propertiesThatChanged.ContainsKey(RoomProps.CASTLE_STAGE))
            stageChanged.OnNext(Stage);
    }
    #endregion

    #region 텔레포트
    [PunRPC]
    private void RpcTeleport(int slot, PhotonMessageInfo info)
    {
        if (info.Sender != PhotonNetwork.MasterClient)
            return;

        Player player = GetLocalPlayer();
        if (player == null || !IsLocalActive())
            return;

        TeleportAsync(player, arrivalPoints[slot]).Forget();
    }

    private async UniTaskVoid TeleportAsync(Player player, Transform pos)
    {
        MMFadeEvent.Trigger(fadeSeconds, 1f);
        await UniTask.Delay((int)(fadeSeconds * 1000), DelayType.Realtime, cancellationToken: destroyCancellationToken);
        if(IsLocalActive())
        {
            MoveLocalPlayer(player, pos);
            SetLocalInCastle(true);
            SystemNotice.Show(SystemNoticeType.GatherGuide);
        }
        MMFadeEvent.Trigger(fadeSeconds, 0f);
    }

    private void MoveLocalPlayer(Player player, Transform pos)
    {
        Rigidbody rb = player.GetComponent<Rigidbody>();
        player.transform.SetPositionAndRotation(pos.position, pos.rotation);

        if (rb != null)
        {
            rb.position = pos.position;
            rb.rotation = pos.rotation;
            rb.linearVelocity = Vector3.zero;
        }
    }
    #endregion

    #region 내 플레이어
    private Player GetLocalPlayer()
    {
        if (cachedPlayer != null)
            return cachedPlayer;

        if (GameSessionManager.Instance == null)
            return null;
            
        GameObject go = GameSessionManager.Instance.LocalPlayer;
        if (go == null)
            return null;

        cachedPlayer = go.GetComponent<Player>();
        if (cachedPlayer != null)
            cachedPlayer.OnDead += OnLocalDead;

        return cachedPlayer;
        
    }

    public bool IsLocalActive()
    {
        Player player = GetLocalPlayer();
        return player != null && player.Character.HP > 0;
    }

    private void SetLocalInCastle(bool value)
    {
        Hashtable props = new Hashtable { { PlayerProps.IN_CASTLE, value } };

        if(!value)
            props[PlayerProps.IN_GATHER] = false;

        PhotonNetwork.LocalPlayer.SetCustomProperties(props);
    }
    #endregion

#if UNITY_EDITOR
    #region 디버그
    // 플레이 중 컴포넌트 ⋮ 메뉴에서 실행. 투표 통과 후 InCastle에 머문 단계를 되돌린다 (5단계 귀환 전 테스트용)
    [ContextMenu("디버그: 마왕성 단계 Ready로")]
    private void DebugResetStage()
    {
        if (PhotonNetwork.CurrentRoom == null)
        {
            Debug.LogWarning("[CastleTeleportManager] 방 밖이라 단계 변경 불가 (플레이 중에 실행)");
            return;
        }

        if (!PhotonNetwork.IsMasterClient)
        {
            Debug.LogWarning("[CastleTeleportManager] 방장이 아니라 단계 변경 불가 (방장 클라이언트에서 실행)");
            return;
        }

        masterVoting = false;
        agreed.Clear();
        SetStage(CastleStage.Ready);
        Debug.Log($"[CastleTeleportManager] 디버그: 단계 Ready로 (이전 단계 {Stage})");
    }
    #endregion
#endif
}

