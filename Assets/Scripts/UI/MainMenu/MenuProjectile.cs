using UnityEngine;

public class MenuProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 9f;
    [SerializeField] private float lifetime = 1.8f;

    private Vector3 direction = Vector3.right;
    private float elapsed;

    public void Initialize(Vector2 shootDirection)
    {
        if (shootDirection.sqrMagnitude > 0.001f)
            direction = shootDirection.normalized;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void Update()
    {
        transform.position += direction * speed * Time.unscaledDeltaTime;

        elapsed += Time.unscaledDeltaTime;

        if (elapsed >= lifetime)
            Destroy(gameObject);
    }
}