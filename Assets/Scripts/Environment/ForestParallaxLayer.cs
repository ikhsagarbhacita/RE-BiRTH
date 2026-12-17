using UnityEngine;

[DisallowMultipleComponent]
[DefaultExecutionOrder(1000)]
public sealed class ForestParallaxLayer : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField, Range(0f, 1f)] private float horizontalFollow = 0.35f;
    [SerializeField, Range(0f, 1f)] private float verticalFollow = 0.1f;

    private Vector3 layerOrigin;
    private Vector3 cameraOrigin;
    private bool hasCameraOrigin;

    private void OnEnable()
    {
        layerOrigin = transform.position;
        hasCameraOrigin = false;
    }

    private void LateUpdate()
    {
        if (cameraTransform == null)
            return;

        if (!hasCameraOrigin)
        {
            cameraOrigin = cameraTransform.position;
            hasCameraOrigin = true;
        }

        Vector3 cameraDelta = cameraTransform.position - cameraOrigin;
        transform.position = layerOrigin + new Vector3(
            cameraDelta.x * horizontalFollow,
            cameraDelta.y * verticalFollow,
            0f);
    }

    private void OnDisable()
    {
        if (hasCameraOrigin)
            transform.position = layerOrigin;
    }
}
