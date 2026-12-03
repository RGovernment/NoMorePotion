using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

/*///////////////////////////////////////////
             RemotePlayerInterpolator
기능 : 소유자는 Update에서 정해진 간격마다 위치·회전을 보낸 시각과 함께 이벤트로 전송하고,
       원격은 받은 기록을 버퍼에 쌓아 일정 시간 과거 시점을 보간해 표시
       순간이동(부활·귀환 등)은 번호로 구분해 미끄러지지 않고 바로 옮김
       구르기와 기본 레이어 재생 속도도 같은 기록에 실어 위치와 같은 시점에 재생
 *///////////////////////////////////////////

[DefaultExecutionOrder(-50)]
[DisallowMultipleComponent]
public sealed class RemotePlayerInterpolator : MonoBehaviour, IOnEventCallback
{
    private struct Snapshot
    {
        public double Stamp;            // 송신자의 Time.unscaledTimeAsDouble
        public Vector3 Position;
        public Quaternion Rotation;
        public Quaternion ViewRotation; // PlayerView의 로컬 회전(이동 방향으로 도는 몸)
        public byte RollSequence;       // 구르기를 시작할 때마다 1씩 오르는 번호
        public float BaseSpeed;         // Animator의 BaseAnimationSpeed
    }

    #region Settings
    private const int BufferCapacity = 16;
    // 이보다 늦게 도착한 기록은 시계 추정에 쓰지 않는다. 앱이 멈췄다 돌아올 때 몰려 온 기록이 시계를 끌어내리지 않게 한다.
    private const double LatePacketIgnore = 0.5;
    // 기록이 평소보다 이만큼 이르게 도착하면 지연이 줄어든 것으로 보고 시계를 바로 맞춘다.
    private const double EarlyPacketReset = 0.25;
    private static readonly int rollStateHash = Animator.StringToHash("Roll");
    private static readonly int baseSpeedHash = Animator.StringToHash("BaseAnimationSpeed");
    private static readonly RaiseEventOptions SendToOthers = new RaiseEventOptions { Receivers = ReceiverGroup.Others };

    // 초당 송신 횟수. Photon이 패킷을 내보내는 주기(SendRate 기본 30)보다 높으면 묶여서 나간다.
    [SerializeField, Range(10, 30)] private int sendRate = 30;
    // 보간 지연 = 송신 간격 × bufferIntervals + extraDelay. 클수록 끊김에 강하고 화면 지연이 늘어난다.
    [SerializeField, Min(1f)] private float bufferIntervals = 2f;
    [SerializeField, Min(0f)] private float extraDelay = 0.05f;
    // 한 프레임(소유자) 또는 연속 기록 사이(원격)에서 이 거리보다 크게 바뀌면 순간이동으로 처리한다.
    [SerializeField, Min(0.1f)] private float teleportDistance = 3f;
    [SerializeField, Range(0.01f, 1f)] private float clockSmoothing = 0.05f;
    #endregion

    #region Components
    // 이동 방향으로 도는 몸(PlayerView). 루트 회전과 별도로 동기화한다.
    [SerializeField] private Transform view;
    private PhotonView photonView;
    private Animator animator;
    #endregion

    #region Owner
    // 송신 순서: 시각, 위치, 루트 회전, PlayerView 회전, 순간이동 번호, 구르기 번호, 기본 재생 속도.
    // 매번 새로 만들지 않고 재사용한다.
    private readonly object[] payload = new object[7];
    private double nextSendTime;
    private byte teleportSequence;
    private byte rollSequence;
    private Vector3 lastOwnerPosition;
    #endregion

    #region Remote
    private readonly Snapshot[] buffer = new Snapshot[BufferCapacity];
    private int head;   // 가장 오래된 기록의 인덱스
    private int count;
    private double newestStamp;
    private double clockOffset; // 송신자 시간 - 로컬 시간(평균 지연 포함)
    private bool hasClock;
    private byte remoteSequence;
    private bool hasRemoteSequence;
    private byte appliedRollSequence;
    private bool hasAppliedRoll;
    private float appliedBaseSpeed;
    #endregion

    private float Delay => bufferIntervals / sendRate + extraDelay;

    private void Awake()
    {
        photonView = GetComponent<PhotonView>();
        if (view != null)
            animator = view.GetComponent<Animator>();
    }

    // 풀에서 다시 꺼낸 경우 이전 기록으로 보간하지 않는다.
    private void OnEnable()
    {
        head = 0;
        count = 0;
        newestStamp = double.NegativeInfinity;
        hasClock = false;
        hasRemoteSequence = false;
        hasAppliedRoll = false;
        appliedBaseSpeed = -1f;
        lastOwnerPosition = transform.position;
        nextSendTime = 0.0;
        PhotonNetwork.AddCallbackTarget(this);
    }

    private void OnDisable()
    {
        PhotonNetwork.RemoveCallbackTarget(this);
    }

    private void Update()
    {
        if (photonView == null)
            return;

        if (photonView.IsMine == true)
        {
            DetectOwnerTeleport();
            SendSnapshot();
            return;
        }

        if (count == 0)
            return;

        double renderTime = Time.unscaledTimeAsDouble + clockOffset - Delay;
        DropOldSnapshots(renderTime);
        Sample(renderTime, out Vector3 position, out Quaternion rotation, out Quaternion viewRotation);
        ApplyPose(position, rotation, viewRotation);
        ApplyAnimation(At(0));
    }

    #region Owner
    /// <summary>
    /// 소유자가 위치를 끊어서 옮겼음을 알리고 새 순간이동 번호를 반환합니다.
    /// 부활 RPC처럼 같은 번호를 함께 보내야 하는 경우 사용합니다.
    /// </summary>
    public byte MarkTeleport()
    {
        teleportSequence = NextSequence(teleportSequence);
        lastOwnerPosition = transform.position;
        return teleportSequence;
    }

    /// <summary>
    /// 소유자가 구르기를 시작했음을 기록합니다. PlayerRollState.Enter에서 호출합니다.
    /// 트리거 동기화와 달리 번호로 보내므로 중복·유실된 패킷 때문에 원격이 더 구르거나 빼먹지 않습니다.
    /// </summary>
    public void NotifyRoll()
    {
        rollSequence = NextSequence(rollSequence);
    }

    // 번호는 255 다음에 0으로 돌아간다. 받는 쪽은 차이를 sbyte로 비교하므로 한 바퀴 돌아도 순서를 판단할 수 있다.
    private static byte NextSequence(byte value) => (byte)((value + 1) & 0xFF);

    // 귀환 포션·마왕성 입장 등 직접 위치를 바꾸는 코드는 한 프레임 이동량으로 감지한다.
    private void DetectOwnerTeleport()
    {
        Vector3 position = transform.position;
        if ((position - lastOwnerPosition).sqrMagnitude > teleportDistance * teleportDistance)
            teleportSequence = NextSequence(teleportSequence);

        lastOwnerPosition = position;
    }

    private void SendSnapshot()
    {
        if (PhotonNetwork.InRoom == false || PhotonNetwork.CurrentRoom.PlayerCount <= 1)
            return;

        double now = Time.unscaledTimeAsDouble;
        if (now < nextSendTime)
            return;

        // 평균 간격은 유지하되, 프레임이 크게 밀렸으면 몰아서 보내지 않고 지금부터 다시 센다.
        nextSendTime += 1.0 / sendRate;
        if (nextSendTime <= now)
            nextSendTime = now + 1.0 / sendRate;

        payload[0] = now;
        payload[1] = transform.position;
        payload[2] = transform.rotation;
        payload[3] = view != null ? view.localRotation : Quaternion.identity;
        payload[4] = teleportSequence;
        payload[5] = rollSequence;
        payload[6] = animator != null ? animator.GetFloat(baseSpeedHash) : 1f;
        PhotonNetwork.RaiseEvent(NetEventCodes.PlayerTransform, payload, SendToOthers, SendOptions.SendUnreliable);
        // 송신 타이머(SendRate)를 기다리지 않고 이번 프레임 끝에 바로 내보낸다. 기다리면 기록마다 0~33ms씩 들쭉날쭉 늦어진다.
        PhotonHandler.SendAsap = true;
    }
    #endregion

    #region Remote
    public void OnEvent(EventData photonEvent)
    {
        if (photonEvent.Code != NetEventCodes.PlayerTransform)
            return;
        // 플레이어마다 소유자가 한 명이므로 보낸 사람으로 대상을 구분한다.
        if (photonView == null || photonView.IsMine == true || photonEvent.Sender != photonView.OwnerActorNr)
            return;
        if (photonEvent.CustomData is not object[] data || data.Length < 7)
            return;

        Snapshot snapshot;
        snapshot.Stamp = (double)data[0];
        snapshot.Position = (Vector3)data[1];
        snapshot.Rotation = (Quaternion)data[2];
        snapshot.ViewRotation = (Quaternion)data[3];
        snapshot.RollSequence = (byte)data[5];
        snapshot.BaseSpeed = (float)data[6];
        Receive(snapshot, (byte)data[4]);
    }

    /// <summary>
    /// 원격에서 부활 RPC를 받았을 때 버퍼를 비우고 지정 위치로 바로 옮깁니다.
    /// 같은 번호의 기록을 이미 받았다면 그 기록이 더 정확하므로 무시합니다.
    /// </summary>
    public void SnapTo(Vector3 position, Quaternion rotation, byte sequence)
    {
        if (photonView == null || photonView.IsMine == true)
            return;
        if (hasRemoteSequence == true && (sbyte)(sequence - remoteSequence) <= 0)
            return;

        remoteSequence = sequence;
        hasRemoteSequence = true;
        head = 0;
        count = 0;
        transform.SetPositionAndRotation(position, rotation);
    }

    private void Receive(Snapshot snapshot, byte sequence)
    {
        if (hasRemoteSequence == false)
        {
            remoteSequence = sequence;
            hasRemoteSequence = true;
            UpdateClock(snapshot.Stamp);
            ResetBuffer(snapshot);
            return;
        }

        int sequenceDiff = (sbyte)(sequence - remoteSequence);
        // 이전 순간이동보다 먼저 보낸 기록이 늦게 도착한 경우
        if (sequenceDiff < 0)
            return;
        // 순서가 뒤바뀌었거나 중복된 기록
        if (snapshot.Stamp <= newestStamp)
            return;

        UpdateClock(snapshot.Stamp);

        if (sequenceDiff > 0)
        {
            remoteSequence = sequence;
            ResetBuffer(snapshot);
            return;
        }

        // 순간이동 번호를 놓쳤더라도 비정상적으로 먼 기록은 미끄러지지 않게 바로 옮긴다.
        if (count > 0 && (snapshot.Position - At(count - 1).Position).sqrMagnitude > teleportDistance * teleportDistance)
        {
            ResetBuffer(snapshot);
            return;
        }

        Push(snapshot);
    }

    private void UpdateClock(double stamp)
    {
        double sample = stamp - Time.unscaledTimeAsDouble;
        if (hasClock == false || sample - clockOffset > EarlyPacketReset)
        {
            clockOffset = sample;
            hasClock = true;
            return;
        }

        if (clockOffset - sample > LatePacketIgnore)
            return;

        clockOffset += (sample - clockOffset) * clockSmoothing;
    }

    private void ResetBuffer(Snapshot snapshot)
    {
        head = 0;
        count = 0;
        Push(snapshot);
        ApplyPose(snapshot.Position, snapshot.Rotation, snapshot.ViewRotation);
    }

    private void Push(Snapshot snapshot)
    {
        if (count == BufferCapacity)
        {
            head = (head + 1) % BufferCapacity;
            count--;
        }

        buffer[(head + count) % BufferCapacity] = snapshot;
        count++;
        newestStamp = snapshot.Stamp;
    }

    private Snapshot At(int index) => buffer[(head + index) % BufferCapacity];

    // 재생 시각 직전 기록부터 남긴다. 재생 시각이 모든 기록을 지났으면 마지막 기록 하나만 남는다.
    private void DropOldSnapshots(double renderTime)
    {
        while (count > 1 && At(1).Stamp <= renderTime)
        {
            head = (head + 1) % BufferCapacity;
            count--;
        }
    }

    // 예측(외삽)은 하지 않는다. 다음 기록이 늦으면 마지막 기록 위치에서 기다린다.
    private void Sample(double renderTime, out Vector3 position, out Quaternion rotation, out Quaternion viewRotation)
    {
        Snapshot from = At(0);
        if (count == 1 || renderTime <= from.Stamp)
        {
            position = from.Position;
            rotation = from.Rotation;
            viewRotation = from.ViewRotation;
            return;
        }

        Snapshot to = At(1);
        double span = to.Stamp - from.Stamp;
        float t = span > 0.0 ? (float)((renderTime - from.Stamp) / span) : 1f;
        position = Vector3.Lerp(from.Position, to.Position, t);
        rotation = Quaternion.Slerp(from.Rotation, to.Rotation, t);
        viewRotation = Quaternion.Slerp(from.ViewRotation, to.ViewRotation, t);
    }

    // 재생 시각 직전 기록의 애니메이션 정보를 적용한다. 위치와 같은 시점이라 구르는 모습과 이동이 어긋나지 않는다.
    private void ApplyAnimation(Snapshot snapshot)
    {
        if (animator == null)
            return;

        if (snapshot.BaseSpeed != appliedBaseSpeed)
        {
            animator.SetFloat(baseSpeedHash, snapshot.BaseSpeed);
            appliedBaseSpeed = snapshot.BaseSpeed;
        }

        // 처음 받은 번호는 기준으로만 삼는다. 입장 전에 했던 구르기를 다시 재생하지 않는다.
        if (hasAppliedRoll == false)
        {
            appliedRollSequence = snapshot.RollSequence;
            hasAppliedRoll = true;
            return;
        }

        if (snapshot.RollSequence == appliedRollSequence)
            return;

        // 트리거는 소비되지 못하면 남아 있다가 나중에 다시 구르므로, 상태를 직접 처음부터 재생한다.
        appliedRollSequence = snapshot.RollSequence;
        animator.Play(rollStateHash, 0, 0f);
    }

    private void ApplyPose(Vector3 position, Quaternion rotation, Quaternion viewRotation)
    {
        transform.SetPositionAndRotation(position, rotation);
        if (view != null)
            view.localRotation = viewRotation;
    }
    #endregion
}
