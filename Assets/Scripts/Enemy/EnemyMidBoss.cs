using UnityEngine;

public class EnemyMidBoss : Enemy
{
    [Header("MidBoss Movement")]
    [SerializeField] private float chaseSpeed = 2.5f;
    [SerializeField] private float detectRange = 8f;
    [SerializeField] private float loseTargetRange = 10f;
    [SerializeField] private float verticalTolerance = 2f;

    [Header("Melee Attack")]
    [SerializeField] private Transform attackPoint;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float attackRadius = 0.8f;
    [SerializeField] private int attackDamage = 2;

    [Header("Attack Timing")]
    [SerializeField] private float attackWindup = 0.3f;
    [SerializeField] private float attackRecovery = 0.3f;
    [SerializeField] private float attackCooldown = 1.5f;

    private bool isChasing;
    private bool isAttacking;
    private bool hasDealtDamage;

    private float attackTimer;
    private float cooldownTimer;

    protected override void HandleBehavior()
    {
        cooldownTimer -= Time.deltaTime;

        // Enemy sedang terkena stun
        if (IsStunned || !canMove)
        {
            CancelAttack();
            SetVelocityX(0f);
            return;
        }

        // Player mati atau tidak tersedia
        if (!HasPlayer())
        {
            CancelAttack();
            isChasing = false;
            PatrolMove();
            return;
        }

        // Sedang menjalankan serangan
        if (isAttacking)
        {
            HandleAttack();
            return;
        }

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        float verticalDistance = Mathf.Abs(
            player.position.y - transform.position.y
        );

        // Detection dan lose target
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

        // Kembali patrol jika player tidak terdeteksi
        if (!isChasing)
        {
            PatrolMove();
            return;
        }

        HandleFlip(player.position.x);

        // Player berada dalam jangkauan serangan
        if (distance <= attackRange)
        {
            SetVelocityX(0f);

            if (cooldownTimer <= 0f && isGrounded)
            {
                StartAttack();
            }

            return;
        }

        ChasePlayer();
    }

    #region Chase

    private void ChasePlayer()
    {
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

        // Mencegah enemy jatuh dari platform
        if (!isGrounded || !groundAhead || wallAhead)
        {
            SetVelocityX(0f);
            return;
        }

        SetVelocityX(chaseSpeed * isFacingDirection);
    }

    #endregion

    #region Attack

    private void StartAttack()
    {
        isAttacking = true;
        hasDealtDamage = false;
        attackTimer = 0f;

        SetVelocityX(0f);

        Trigger("attack");
    }

    private void HandleAttack()
    {
        SetVelocityX(0f);

        attackTimer += Time.deltaTime;

        // Damage diberikan setelah windup selesai
        if (!hasDealtDamage &&
            attackTimer >= attackWindup)
        {
            hasDealtDamage = true;
            PerformAttack();
        }

        // Serangan selesai setelah recovery
        if (attackTimer >= attackWindup + attackRecovery)
        {
            isAttacking = false;
            cooldownTimer = attackCooldown;
        }
    }

    private void PerformAttack()
    {
        if (attackPoint == null)
            return;

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            attackPoint.position,
            attackRadius,
            playerLayer
        );

        foreach (Collider2D hit in hits)
        {
            PlayerHealth playerHealth =
                hit.GetComponentInParent<PlayerHealth>();

            if (playerHealth == null || playerHealth.IsDead)
                continue;

            playerHealth.TakeDamage(
                attackDamage,
                transform.position.x, DamageCause
            );

            Debug.Log("MidBoss hit player!");

            // Mencegah damage berulang karena
            // player memiliki beberapa collider
            break;
        }
    }

    private void CancelAttack()
    {
        if (!isAttacking)
            return;

        isAttacking = false;
        hasDealtDamage = false;
        attackTimer = 0f;
        cooldownTimer = attackCooldown;
    }

    #endregion

    #region Gizmos

    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();

        // Detection Range
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(
            transform.position,
            detectRange
        );

        // Lose Target Range
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(
            transform.position,
            loseTargetRange
        );

        // Attack Range
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(
            transform.position,
            attackRange
        );

        // Actual Attack Hitbox
        if (attackPoint != null)
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(
                attackPoint.position,
                attackRadius
            );
        }
    }

    #endregion
}