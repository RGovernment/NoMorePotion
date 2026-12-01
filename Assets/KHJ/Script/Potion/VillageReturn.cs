using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using MoreMountains.Tools;
using Photon.Pun;
using UnityEngine;


namespace Enzeun.Runtime
{
    /// <summary>
    /// 내 플레이어를 마을(부활 지점)로 순간이동시킵니다. 귀환 포션 효과가 호출합니다.
    ///
    /// 멀티플레이 : 각 기기가 자기 플레이어만 옮기고, 위치는 기존 플레이어 위치 동기화로 다른 기기에 전달됩니다. (마왕성 입장 이동과 같은 방식)
    /// 화면을 어둡게 했다가 옮기고 다시 밝힙니다. 이미 귀환 중이면 겹쳐서 시작하지 않습니다.
    /// </summary>
    public static class VillageReturn
    {
        #region State
        private static bool s_isReturning;

        // 도메인 리로드를 끈 Play 모드에서 이전 실행의 값이 남지 않도록 초기화합니다.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetState()
        {
            s_isReturning = false;
        }
        #endregion

        #region Return
        /// <summary>
        /// 내 플레이어를 마을로 보냅니다. 보내기 시작했으면 true 입니다.
        /// 마왕성 안이거나, 마을 위치나 내 플레이어를 찾지 못했거나, 이미 귀환 중이면 false 입니다.
        /// </summary>
        public static bool TryReturnLocalPlayer(float fadeSeconds)
        {
            if (s_isReturning)
            {
                return false;
            }

            if (PhotonNetwork.InRoom && PlayerProps.IsInCastle(PhotonNetwork.LocalPlayer))
            {
                if (CommonDataLoader.Instance != null)
                {
                    NotificationUI.Show(CommonDataLoader.Instance.LoadTooltipData("ReturnBlockedInCastle"));
                }

                return false;
            }

            Transform village = GameSessionManager.Instance != null ? GameSessionManager.Instance.VillagePoint : null;
            Transform player = SurviveStatusManager.Instance != null ? SurviveStatusManager.Instance.BoundPlayerTransform : null;

            if (village == null || player == null)
            {
                Debug.LogWarning("[VillageReturn] : 마을 위치나 내 플레이어를 찾지 못해 귀환하지 않습니다.");
                return false;
            }

            ReturnAsync(player, village, Mathf.Max(0f, fadeSeconds)).Forget();
            return true;
        }

        private static async UniTaskVoid ReturnAsync(Transform player, Transform village, float fadeSeconds)
        {
            s_isReturning = true;
            CancellationToken token = player.GetCancellationTokenOnDestroy();

            try
            {
                MMFadeEvent.Trigger(fadeSeconds, 1f);

                bool canceled = await UniTask.Delay(TimeSpan.FromSeconds(fadeSeconds), DelayType.Realtime, cancellationToken: token)
                    .SuppressCancellationThrow();

                if (canceled || player == null || village == null)
                {
                    return;
                }

                MovePlayer(player, village);

#if UNITY_EDITOR
                Debug.Log("[VillageReturn] : 내 플레이어를 마을로 귀환시켰습니다.");
#endif
            }
            finally
            {
                // 중간에 끊겨도 화면이 어두운 채로 남지 않게 항상 다시 밝힙니다.
                MMFadeEvent.Trigger(fadeSeconds, 0f);
                s_isReturning = false;
            }
        }

        // 위치와 물리 상태를 함께 옮깁니다. 속도를 남기면 도착하자마자 미끄러집니다.
        private static void MovePlayer(Transform player, Transform village)
        {
            player.SetPositionAndRotation(village.position, village.rotation);

            Rigidbody rb = player.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.position = village.position;
                rb.rotation = village.rotation;
                rb.linearVelocity = Vector3.zero;
            }
        }
        #endregion
    }
}
