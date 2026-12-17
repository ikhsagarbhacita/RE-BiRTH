using UnityEngine;

public class MenuParallax : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;

    [Range(0f, 1f)]
    [SerializeField] private float parallaxFactor = 0.2f;

    [SerializeField] private float driftAmount = 0.15f;
    [SerializeField] private float driftSpeed = 0.4f;

    private Vector3 startPosition;
    private Vector3 cameraStartPosition;
    private bool running;
    private float driftTime;

    private void Start()
    {
        if (targetCamera == null) targetCamera = Camera.main;

        startPosition = transform.position;

        if (targetCamera != null)
            cameraStartPosition = targetCamera.transform.position;
    }

    private void LateUpdate()
    {
        if (targetCamera == null) return;

        Vector3 delta = targetCamera.transform.position -
                        cameraStartPosition;

        if (running)
            driftTime += Time.unscaledDeltaTime;

        float drift = Mathf.Sin(driftTime * driftSpeed) * driftAmount;

        transform.position = startPosition +
            new Vector3(delta.x * parallaxFactor + drift,
                        delta.y * parallaxFactor, 0f);
    }

    public void SetRunning(bool value)
    {
        running = value;
    }
}