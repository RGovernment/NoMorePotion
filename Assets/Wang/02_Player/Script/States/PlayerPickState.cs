using UnityEngine;
using UnityEngine.InputSystem;
using Enzeun.Runtime;
using Cysharp.Threading.Tasks;

/*///////////////////////////////////////////
                 PlayerPickState
기능 : E 입력 시 반경 안의 대상을 탐지하고 상체 줍기 모션을 재생
       Pick 이벤트에서 대상을 확인하고 종료 시 상태와 회전 잠금을 정리
 *///////////////////////////////////////////

public sealed class PlayerPickState : PlayerState
{
    #region AnimationParameters
    private static readonly int pickHash = Animator.StringToHash("Pick");
    private static readonly int animationSpeedHash = Animator.StringToHash("UpperBodyAnimationSpeed");
    protected override int AnimationSpeedHash => animationSpeedHash;
    #endregion

    #region Runtime
    private readonly RangeDetector detector;
    private readonly AudioClip pickupClip;
    private bool hasPicked;
    public GameObject Target { get; private set; }
    #endregion

    public PlayerPickState(FSM owner, SOPickState data, AudioClip pickupClip) : base(owner, data)
    {
        detector = owner.GetComponent<RangeDetector>();
        this.pickupClip = pickupClip;
    }

    public override void Init()
    {
        base.Init();
        InputManager.Instance.InteractAction.performed += RequestPick;
        //animEvent.RegisterFrame(clip, clipEvents[0], Pick);
        animEvent.RegisterFrame(clip, clipEvents[1], FinishPick);
    }

    public override void Dispose()
    {
        //animEvent.UnregisterFrame(clip, clipEvents[0], Pick);
        animEvent.UnregisterFrame(clip, clipEvents[1], FinishPick);

        if (InputManager.Instance != null)
            InputManager.Instance.InteractAction.performed -= RequestPick;
    }

    private void RequestPick(InputAction.CallbackContext context)
    {
        owner.ChangeActionState(FSM.StateType.Pick);
    }

    public override bool CanEnter()
    {
        if (owner.HasGameplayInput == false || owner.CurrentActionState != null)
            return false;

        if (owner.CurrentState.Type != FSM.StateType.Idle && owner.CurrentState.Type != FSM.StateType.Walk)
            return false;

        Target = detector.Get();

        if(Target != null)
            Pick();

        return Target != null;
    }

    public override void Enter()
    {
        base.Enter();

        hasPicked = false;
        owner.Animator.SetTrigger(pickHash);
    }

    private void Pick()
    {
        if (hasPicked == true || Target == null || Target.activeInHierarchy == false)
            return;

        hasPicked = true;
        Debug.Log($"Pick: {Target.name}", Target);
        GroundPouch pouch = Target.GetComponentInParent<GroundPouch>();
        if (pouch != null)
            PickPouch(pouch).Forget();

        // 상호작용 타입 월드 오브젝트(열매, 풀 등)는 먹으면 재료가 공용 인벤으로 바로 들어갑니다. (파괴 타입은 아무 일도 없음)
        WorldObject worldObject = Target.GetComponentInParent<WorldObject>();
        if (worldObject != null && worldObject.Interact() && pouch == null)
            owner.PlaySound(pickupClip, 0.65f);
    }

    private async UniTask PickPouch(GroundPouch pouch)
    {
        InventoryResult result = await pouch.RequestPickupAsync();
        if (result.Success && owner != null)
            owner.PlaySound(pickupClip, 0.65f);
    }

    private void FinishPick(AnimationEvent animationEvent)
    {
        owner.ClearActionState();
    }

    public override void Exit()
    {
        base.Exit();
        owner.Animator.ResetTrigger(pickHash);
        Target = null;
        hasPicked = false;
    }
}
