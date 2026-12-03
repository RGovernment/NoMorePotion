using UnityEngine;
using UnityEngine.InputSystem;
using static InputManager;

public sealed class PlayerJumpState : PlayerState
{
    private static readonly int jumpHash = Animator.StringToHash("Jump");
    private readonly float jumpSpeed;
    private readonly AudioClip jumpClip;
    private readonly AudioClip landingClip;
    private bool applyJump;
    private bool hasStartedDescending;
    private bool hasLanded;
   
    public PlayerJumpState(FSM owner, SOState data, float jumpSpeed, AudioClip jumpClip, AudioClip landingClip)
        : base(owner, data)
    {
        this.jumpSpeed = jumpSpeed;
        this.jumpClip = jumpClip;
        this.landingClip = landingClip;
    }

    public override void Init()
    {
        base.Init();
        animEvent.RegisterFrame(clip, clipEvents[0], HoldPose);
        Instance.JumpAction.performed += RequestJump;
    }

    public override void Dispose()
    {
        animEvent.UnregisterFrame(clip, clipEvents[0], HoldPose);
        if(Instance != null)
            Instance.JumpAction.performed -= RequestJump;
    }

    private void RequestJump(InputAction.CallbackContext context) => owner.ChangeState(FSM.StateType.Jump);

    public override bool CanEnter()
    {
        if (owner.CurrentState.Type != FSM.StateType.Idle &&
            owner.CurrentState.Type != FSM.StateType.Walk)
            return false;

        if (owner.IsGrounded == false)
            return false;

        return true;
    }

    public override void Enter()
    {
        base.Enter();
        owner.Animator.SetTrigger(jumpHash);

        applyJump = true;
        hasStartedDescending = false;
        hasLanded = false;

        owner.ClearGroundContact();
        owner.PlaySound(jumpClip);
    }

    private void HoldPose(AnimationEvent animationEvent)
    {
        if (hasLanded == false && owner.IsGrounded == false)
            owner.Animator.SetFloat(AnimationSpeedHash, 0f);
    }

    public override void FixedUpdateState()
    {
        if (applyJump)
        {
            // 최초 한 번만 점프 속도를 주고, 이후 중력은 FSM/Rigidbody에 맡긴다.
            owner.AddVel(Vector3.up * (jumpSpeed - owner.Rigidbody.linearVelocity.y));
            applyJump = false;
            return;
        }

        // 경사면이 충돌 후 속도를 위로 꺾기 전에 하강 진입을 기록한다.
        if (owner.Rigidbody.linearVelocity.y <= 0f)
            hasStartedDescending = true;
    }

    internal void OnFootSupport()
    {
        if (hasStartedDescending)
            hasLanded = true;
    }

    public override void UpdateState()
    {
        if (applyJump == false && (hasLanded || owner.IsGrounded) && owner.ChangeState(FSM.StateType.Idle))
            owner.PlaySound(landingClip, 0.4f);
    }

    public override void Exit()
    {
        base.Exit();
        owner.Animator.ResetTrigger(jumpHash);
    }
}
