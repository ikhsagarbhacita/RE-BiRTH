using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Collider2D))]
public class MenuOrion : MonoBehaviour
{
    [Header("Camera")]
    [SerializeField] private Camera menuCamera;

    [Header("Shooting")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private MenuProjectile projectilePrefab;
    [SerializeField] private float shootCooldown = 0.8f;

    [Header("Effects")]
    [SerializeField] private ParticleSystem shootParticles;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip shootSFX;

    private Animator animator;
    private Collider2D hitbox;
    private bool interactive;
    private float nextShootTime;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        hitbox = GetComponent<Collider2D>();

        if (menuCamera == null) menuCamera = Camera.main;
    }

    private void Update()
    {
        if (!interactive || menuCamera == null || Mouse.current == null)
            return;

        if (!Mouse.current.leftButton.wasPressedThisFrame)
            return;

        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject())
            return;

        if (Time.unscaledTime < nextShootTime)
            return;

        Vector3 mouseWorld = menuCamera.ScreenToWorldPoint(
            Mouse.current.position.ReadValue());

        if (!hitbox.OverlapPoint(mouseWorld))
            return;

        animator.SetTrigger("shoot");
        nextShootTime = Time.unscaledTime + shootCooldown;
    }

    public void FireProjectile()
    {
        if (firePoint != null && projectilePrefab != null)
        {
            MenuProjectile projectile = Instantiate(
                projectilePrefab, firePoint.position, Quaternion.identity);

            projectile.Initialize(firePoint.right);
        }

        if (shootParticles != null)
            shootParticles.Play();

        if (audioSource != null && shootSFX != null)
            audioSource.PlayOneShot(shootSFX);
    }

    public void SetRunning(bool running)
    {
        animator.SetBool("isRunning", running);
    }

    public void SetInteractive(bool value)
    {
        interactive = value;
    }
}