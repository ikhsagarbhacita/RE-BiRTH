using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
public class PlayerAnimation : MonoBehaviour
{
    private PlayerMovement movement;
    private PlayerAim aim;
    private Animator anim;
    private SpriteRenderer sprite;

    private InputSystem_Actions actions;

    private bool hasFlyParam;
    private bool hasShootParam;

    private static readonly int IsRunningHash =
        Animator.StringToHash("isRunning");

    private static readonly int AnimSpeedHash =
        Animator.StringToHash("animSpeed");

    private static readonly int IsJumpingHash =
        Animator.StringToHash("isJumping");

    private static readonly int IsFlyingHash =
        Animator.StringToHash("isFlying");

    private static readonly int ShootHash =
        Animator.StringToHash("shoot");

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        aim = GetComponent<PlayerAim>();
        anim = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();

        actions = new InputSystem_Actions();

        if (anim.runtimeAnimatorController != null)
        {
            foreach (var p in anim.parameters)
            {
                if (p.name == "isFlying" &&
                    p.type == AnimatorControllerParameterType.Bool)
                {
                    hasFlyParam = true;
                }

                if (p.name == "shoot" &&
                    p.type == AnimatorControllerParameterType.Trigger)
                {
                    hasShootParam = true;
                }
            }
        }
    }

    private void OnEnable()
    {
        actions.Player.Enable();
    }

    private void OnDisable()
    {
        actions.Player.Disable();
    }

    private void OnDestroy()
    {
        actions?.Dispose();
    }

    private void Update()
    {
        float move = movement.MoveInput;

        anim.SetBool(IsRunningHash, move != 0f);
        anim.SetFloat(AnimSpeedHash, movement.Speed / 7f);
        anim.SetBool(IsJumpingHash, !movement.isGround);

        if (hasFlyParam)
        {
            anim.SetBool(IsFlyingHash, movement.isFlying);
        }
    }

    private void LateUpdate()
    {
        if (!movement.isActiveAndEnabled ||
            Time.timeScale == 0f)
        {
            return;
        }

        bool isAttacking =
            actions.Player.Attack.IsPressed();

        if (isAttacking && aim != null)
        {
            HandleFlip(aim.AimDirection.x);
        }
        else
        {
            HandleFlip(movement.MoveInput);
        }
    }

    private void HandleFlip(float direction)
    {
        if (direction > 0.05f)
        {
            sprite.flipX = false;
        }
        else if (direction < -0.05f)
        {
            sprite.flipX = true;
        }
    }

    public void PlayShoot()
    {
        if (aim != null)
        {
            HandleFlip(aim.AimDirection.x);
        }

        if (!hasShootParam)
            return;

        // Biar gk numpuk trigger ketika Animasi Shoot masih berlangsung.
        if (anim.GetCurrentAnimatorStateInfo(0).IsName("Shoot"))
            return;

        anim.ResetTrigger(ShootHash);
        anim.SetTrigger(ShootHash);
    }
}
