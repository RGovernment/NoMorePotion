using Photon.Pun;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using R3;

using SF = UnityEngine.SerializeField;

public class BossCombat : MonsterCombat
{
    [Header("보스 체력바")]
    [Tooltip("마지막 피격 후 체력바 유지 시간")]
    [SF] private float engageHoldTime = 5f;

    [Header("비전투 회복 회복")]
    [Tooltip("타겟이 없고 맞지도 않은 채로 이 시간이 지나면 체력 전부 회복")]
    [SF] private float resetDelay = 1f;

    // 마왕용
    [SF] private bool resetOnCastleReturn;

    private float noTargetSince = -1f;
    private bool bossEngaged;
    private float lastHitTime = -999f;
    private IDisposable castleSub;

    private void Start()
    {
        if (resetOnCastleReturn && CastleTeleportManager.Instance != null)
            castleSub = CastleTeleportManager.Instance.StageChanged.Subscribe(OnCastleStageChanged);
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        Damaged += OnBossDamaged;
        Died += OnBossDied;

        bossEngaged = false;      // 새 생애는 미참전 상태로 시작
        lastHitTime = -999f;
    }

    protected override void OnDisable()
    {
        Damaged -= OnBossDamaged;
        Died -= OnBossDied;

        SetEngaged(false);
        base.OnDisable();
    }

    private void Update()
    {
        if (!GameAuthority.HasAuthority) return;

        NormalMonster normalMonster = GetData();
        if (normalMonster == null || normalMonster.HP <= 0) return;

        // 타겟이 있거나 최근에 맞았으면 체력바 표시
        SetEngaged(mover.nowTarget != null || Time.time < lastHitTime + engageHoldTime);
        TryResetWhenDisengaged(normalMonster);
    }

    protected override void InitData(int id, int hpOverride = -1)
    {
        BossData bossData = EnemyDataLoader.Instance.LoadBossData(id);
        MonsterTextData textData = EnemyDataLoader.Instance.LoadTextData(id);
        List<BossSkill> skills = EnemyDataLoader.Instance.LoadSkills(id);

        if (bossData == null || textData == null)
        {
            Debug.LogWarning($"[{name}] 보스 데이터 로드 실패 id={id} " +
                $"boss={(bossData != null)} text={(textData != null)}", this);
            return;
        }

        int hp = hpOverride > 0 ? hpOverride : bossData.HP;

        hp *= PartySize;

        Dictionary<DamageType, int> immuneVal = (bossData.Immune ?? new Dictionary<int, int>())
            .Where(kv => Enum.IsDefined(typeof(DamageType), kv.Key))
            .ToDictionary(kv => (DamageType)kv.Key, kv => kv.Value);

        SetData(new BossMonster(textData.Name, hp, hp, bossData.AtkPoint, bossData.AttackPower,
            immuneVal, bossData.Speed, bossData.Id, 0,
            bossData.SpawnArea, textData.Description, skills, bossData.DamageType, bossData.MinCounter));
        minCounterDamage = bossData.MinCounter;
        mover.AttackSelector.SetPatterns(AttackSelector.BuildSkillPatterns(skills));
    }

    private void OnBossDamaged(MonsterCombat _) => lastHitTime = Time.time;

    /// <summary>
    /// 사망은 모든 클라이언트에서 실행되므로 RPC 없이 각자 해제
    /// (HUD는 HP 0을 보고 자체 사망 연출 재생)
    /// </summary>
    private void OnBossDied(MonsterCombat _)
    {
        if (bossEngaged) ApplyEngaged(false);
    }

    /// <summary>
    /// 어그로가 풀린 채로 resetDelay가 지나면 체력 전부 회복 (방장만)
    /// </summary>
    private void TryResetWhenDisengaged(NormalMonster d)
    {
        // 타겟이 있거나 최근에 맞았으면 전투 중
        if (mover.nowTarget != null || Time.time < lastHitTime + resetDelay)
        {
            noTargetSince = -1f;
            return;
        }

        if (noTargetSince < 0f)
        {
            noTargetSince = Time.time;
            return;
        }
        if (Time.time - noTargetSince < resetDelay) return;

        noTargetSince = -1f;
        if (d.HP >= d.MaxHP) return;

        RpcHeal(d.MaxHP - d.HP);
        ResetCombatState();
    }

    #region 체력바 연동
    private void SetEngaged(bool value)
    {
        if (bossEngaged == value || GetData() == null) return;

        ApplyEngaged(value);

        if (PhotonNetwork.InRoom && GameAuthority.HasAuthority)
            photonView.RPC(nameof(RpcBossEngaged), RpcTarget.Others, value);
    }

    private void ApplyEngaged(bool value)
    {
        if (GetData() is not BossMonster data) return;
        if (data == null) return;

        bossEngaged = value;
        if (value) BossEvents.Engage(data, data.Name, transform);
        else BossEvents.Disengage(data);
    }

    [PunRPC]
    protected void RpcBossEngaged(bool value)
    {
        if (bossEngaged == value) return;
        ApplyEngaged(value);
    }
    #endregion

    /// <summary>
    /// 모두 마을로 돌아오면(단계가 Ready로) 스폰 지점에서 꽉 찬 체력으로 대기
    /// </summary>
    private void OnCastleStageChanged(CastleStage stage)
    {
        if (stage != CastleStage.Ready || !GameAuthority.HasAuthority) return;

        NormalMonster d = GetData();
        if (d == null || d.HP <= 0) return;

        mover.ResetToHome();
        anim.ResetActions();
        if (d.HP < d.MaxHP) RpcHeal(d.MaxHP - d.HP);
        ResetCombatState();
    }

    private void OnDestroy() => castleSub?.Dispose();
}
