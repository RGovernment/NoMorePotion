using static JJH_Constants;

public enum SystemNoticeType
{
    // 방, 채팅
    RoomJoined,
    PlayerJoined,
    PlayerLeft,
    MasterChanged,
    ChatTooFast,

    // 지역보스, 마왕성
    AllBossCleared,
    AllReturnedToTown,
    RetryLater,

    // 마왕성 투표 요청 실패
    VoteBlockedBossRemain,
    VoteBlockedInProgress,
    VoteBlockedDead,

    // 마왕성 투표 결과
    VotePassed,
    VotePlayerChanged,
    VoteRejected,
    VoteTimeOut,
    VoteDead,

    // 인벤토리
    PackMaterialFull,

    // 마왕성
    FightStarted,
    GatherGuide
}

public static class SystemNotice
{
    // 종류 -> 문장
    public static string GetText(SystemNoticeType type, string arg = null)
    {
        string text = CommonDataLoader.Instance.LoadSystemData(type.ToString());
        if (string.IsNullOrEmpty(text))
        {
            UnityEngine.Debug.LogWarning($"[SystemNotice] 문구 없음: {type}");
            return "";
        }

        return arg != null ? text.Replace($"[{NAME}]", arg) : text;

        // JJH : 스위치 단축
        /*
        return data;
            switch(type)
            {
                case SystemNoticeType.RoomJoined: return "방에 입장했습니다";
                case SystemNoticeType.PlayerJoined: return $"{arg}님이 입장했습니다";
                case SystemNoticeType.PlayerLeft: return $"{arg}님이 나갔습니다";
                case SystemNoticeType.MasterChanged: return $"{arg}님이 방장이 되었습니다";
                case SystemNoticeType.ChatTooFast: return "너무 빠르게 보내고 있어요";

                case SystemNoticeType.AllBossCleared: return "모든 지역 보스를 처치했어요! 마왕성으로 갈 준비가 끝나면 수정구슬로 가보세요!";
                case SystemNoticeType.AllReturnedToTown: return "모두 마을로 돌아왔어요. 다시 준비해서 수정구슬을 통해 마왕성으로 이동해봐요!";
                case SystemNoticeType.RetryLater: return "잠시 후 다시 시도해주세요.";

                case SystemNoticeType.VoteBlockedBossRemain: return "아직 남은 지역보스가 있어요";
                case SystemNoticeType.VoteBlockedInProgress: return "이미 진행중이에요";
                case SystemNoticeType.VoteBlockedDead: return "부활 후 요청가능해요";

                case SystemNoticeType.VotePassed: return "모두 동의했어요. 마왕성으로 이동해요";
                case SystemNoticeType.VotePlayerChanged: return "인원이 바뀌어 투표가 취소됐어요";
                case SystemNoticeType.VoteRejected: return $"{arg}님이 거절했어요";
                case SystemNoticeType.VoteTimeOut: return "응답 시간이 지났어요";
                case SystemNoticeType.VoteDead: return $"{arg}님이 쓰러져 투표가 취소됐어요";

                case SystemNoticeType.PackMaterialFull: return $"{arg}을(를) 더 이상 담을 수 없어요";
            }

            // 여기까지 오면 문구를 안 만든 종류
            UnityEngine.Debug.LogWarning($"[SystemNotice] 문구 없음: {type}");
            return "";*/
    }

    public static void Show(SystemNoticeType type, string arg = null)
    {
        string text = GetText(type, arg);
        NetworkFlowManager.Instance?.AddSystemChat(text);
    }
}
