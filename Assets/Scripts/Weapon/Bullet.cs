
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class Bullet : MonoBehaviour
{
    [Header("Damage")]
    [SerializeField] private int damage = 1;

    [Header("Collision")]
    [SerializeField] private LayerMask groundLayer;

    [Header("Lifetime")]
    [SerializeField] private float maxLifetime = 3f;

    private bool hasHit;

    private void Start()
    {
        Destroy(gameObject, maxLifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit)
            return;

        // Skip collider Player
        if (other.GetComponentInParent<PlayerHealth>() != null)
            return;

        // Detect Enemy
        Enemy enemy = other.GetComponentInParent<Enemy>();

        if (enemy != null)
        {
            hasHit = true;
            enemy.TakeDamage(damage);

            Debug.Log("Bullet hit " + enemy.name + " | Damage: " + damage);

            Destroy(gameObject);
            return;
        }

        // Mengabaikan trigger envi (misal: trigger untuk spawn enemy)
        if (other.isTrigger)
            return;

        // Bullet hancur pas nyentuh ground
        bool hitGround = (groundLayer.value & (1 << other.gameObject.layer)) != 0;

        if (hitGround)
        {
            hasHit = true;
            Destroy(gameObject);
        }
    }
}
