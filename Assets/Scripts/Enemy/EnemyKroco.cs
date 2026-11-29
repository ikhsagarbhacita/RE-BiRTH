using UnityEngine;

public class EnemyKroco : Enemy
{
    [Header("Kroco Settings")]
    [SerializeField] private float chaseSpeed = 3.5f;
    [SerializeField] private float detectRange = 5f;
    [SerializeField] private float loseTargetRange = 7f;
    [SerializeField] private float verticalTolerance = 1.5f;
    [SerializeField] private float stopDistance = 0.3f;
    private bool isChasing;

    protected override void HandleBehavior()
    {
        if (IsStunned || !canMove)
        {
            SetVelocityX(0f);
            return;
        }

        if (!HasPlayer())
        {
            isChasing = false;
            PatrolMove();
            return;
        }

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        float verticalDistance = Mathf.Abs(
            player.position.y - transform.position.y
        );

        if (verticalDistance > verticalTolerance)
        {
            isChasing = false;
        }
        else if (isChasing)
        {
            if (distance > loseTargetRange)
                isChasing = false;
        }
        else if (distance <= detectRange)
        {
            isChasing = true;
        }

        if (isChasing)
        {
            ChasePlayer();
        }
        else
        {
            PatrolMove();
        }
    }

    private void ChasePlayer()
    {
        if (!isGrounded)
        {
            SetVelocityX(0f);
            return;
        }

        float direction = player.position.x
                        - transform.position.x;

        HandleFlip(player.position.x);

        bool groundAhead = groundCheck != null &&
            Physics2D.Raycast(
                groundCheck.position,
                Vector2.down,
                groundCheckDistance,
                groundLayer
            ).collider != null;

        bool wallAhead = Physics2D.Raycast(
            transform.position,
            Vector2.right * isFacingDirection,
            wallCheckDistance,
            groundLayer
        ).collider != null;

        if (wallAhead || !groundAhead ||
            Mathf.Abs(direction) <= stopDistance)
        {
            SetVelocityX(0f);
            return;
        }

        SetVelocityX(Mathf.Sign(direction) * chaseSpeed);
    }

    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, loseTargetRange);
    }
}