using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAim : MonoBehaviour
{
    [Header("Aim")]
    [SerializeField] private Transform aimOrigin;
    [SerializeField] private Transform aimVisual;
    [SerializeField] private Transform limitShootVisual;
    [SerializeField] private Transform gunPivot;

    [SerializeField] private float aimRadius = 2f;
    [SerializeField] private float limitShoot = 10f;

    public Vector2 clampedOffset;
    public Vector2 limitOffset;

    public Vector2 AimDirection { get; private set; }
        = Vector2.right;

    public float ShootRange => limitShoot;

    private Camera mainCamera;

    private void Awake()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;
        UpdateAim();
    }

    public void UpdateAim()
    {
        if (mainCamera == null || Mouse.current == null)
            return;

        Vector3 origin = aimOrigin != null
            ? aimOrigin.position
            : transform.position;

        Vector3 mousePosition =
            Mouse.current.position.ReadValue();

        mousePosition.z = mainCamera
            .WorldToScreenPoint(origin).z;

        Vector3 mouseWorld =
            mainCamera.ScreenToWorldPoint(mousePosition);

        Vector2 direction =
            (Vector2)(mouseWorld - origin);

        if (direction.sqrMagnitude > 0.0001f)
            AimDirection = direction.normalized;

        clampedOffset = Vector2.ClampMagnitude(
            direction, aimRadius
        );

        limitOffset = AimDirection * limitShoot;

        if (aimVisual != null)
        {
            aimVisual.position =
                origin + (Vector3)clampedOffset;
        }

        if (limitShootVisual != null)
        {
            limitShootVisual.position =
                origin + (Vector3)limitOffset;
        }

        if (gunPivot != null)
        {
            float angle = Mathf.Atan2(
                AimDirection.y,
                AimDirection.x
            ) * Mathf.Rad2Deg;

            gunPivot.rotation =
                Quaternion.Euler(0f, 0f, angle);
        }
    }
}
