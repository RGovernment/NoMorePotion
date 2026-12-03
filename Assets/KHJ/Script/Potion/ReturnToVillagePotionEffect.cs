using System;
using Sirenix.OdinInspector;
using UnityEngine;


namespace Enzeun.SO
{
    /// <summary>
    /// 효과를 받은 플레이어를 마을(부활 지점)로 돌려보내는 효과입니다. (귀환 포션)
    ///
    /// 기획 규칙
    /// - 맵이 넓어서, 보스전 뒤 마을로 돌아올 때 쓰라고 주는 포션입니다.
    /// - 마시면 나만, 던지면 폭발 범위 안의 팀원도 함께 귀환합니다. (각 기기가 자기 플레이어만 옮김)
    /// - 마왕성 안에서는 귀환할 수 없습니다.
    /// - 소 / 중 은 정신력·수분·포만감 패널티가 있고, 대는 패널티가 없습니다. 패널티는 같은 포션의 생존 상태 증감 효과로 넣습니다.
    /// </summary>
    [Serializable]
    public class ReturnToVillagePotionEffect : PotionEffect
    {
        [SerializeField, LabelText("화면 페이드 시간 (초)"), MinValue(0f)]
        private float _fadeSeconds = 0.5f;
        public float fadeSeconds => _fadeSeconds;
    }
}
