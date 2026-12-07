using UnityEngine;

[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
public class PlayerAnimation : MonoBehaviour
{
    private PlayerMovement movement;
    private Animator anim;
    private SpriteRenderer sprite;

    private bool hasFlyParam;
    private bool hasShootParam;

    private static readonly int IsRunningHash = Animator.StringToHash("isRunning");

    private static readonly int AnimSpeedHash = Animator.StringToHash("animSpeed");

    private static readonly int IsJumpingHash = Animator.StringToHash("isJumping");

    private static readonly int IsFlyingHash = Animator.StringToHash("isFlying");

    private static readonly int ShootHash = Animator.StringToHash("shoot");

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        anim = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();

        if (anim.runtimeAnimatorController != null)
        {
            foreach (var p in anim.parameters)
            {
                if (p.name == "isFlying" && p.type == AnimatorControllerParameterType.Bool)
                {
                    hasFlyParam = true;
                }

                if (p.name == "shoot" && p.type == AnimatorControllerParameterType.Trigger)
                {
                    hasShootParam = true;
                }
            }
        }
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

        HandleFlip(move);
    }

    private void HandleFlip(float move)
    {
        if (move > 0f)
        {
            sprite.flipX = false;
        }
        else if (move < 0f)
        {
            sprite.flipX = true;
        }
    }

    public void PlayShoot()
    {
        if (!hasShootParam)
            return;

        // Biar gk numpuk trigger ketika Animasi Shoot masih berlangsung.
        if (anim.GetCurrentAnimatorStateInfo(0).IsName("Shoot"))
            return;

        anim.ResetTrigger(ShootHash);
        anim.SetTrigger(ShootHash);
    }
}
