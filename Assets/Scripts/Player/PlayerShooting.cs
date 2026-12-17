using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    [Header("Shooting")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float bulletSpeed = 30f;
    [SerializeField] private float fireRate = 0.2f;

    private float fireCooldown;

    private PlayerAim aim;
    private PlayerAnimation playerAnimation;
    private InputSystem_Actions actions;

    private void Awake()
    {
        aim = GetComponent<PlayerAim>();

        playerAnimation = GetComponent<PlayerAnimation>();

        actions = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        actions.Player.Enable();
    }

    private void OnDisable()
    {
        actions.Player.Disable();
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;
        fireCooldown -= Time.deltaTime;

        if (actions.Player.Attack.IsPressed() && fireCooldown <= 0f)
        {
            Shoot();
            fireCooldown = fireRate;
        }
    }

    private void Shoot()
    {
        if (bulletPrefab == null || firePoint == null || aim == null || bulletSpeed <= 0f)
        {
            return;
        }

        aim.UpdateAim();

        Vector2 direction = aim.AimDirection;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.Euler(0f, 0f, angle));

        Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();

        if (bulletRb != null)
        {
            bulletRb.linearVelocity = direction * bulletSpeed;
        }

        Destroy(bullet, aim.ShootRange / bulletSpeed);

        // Play Animasi setelah bullet dibuat.
        if (playerAnimation != null)
        {
            playerAnimation.PlayShoot();
        }
    }
}
