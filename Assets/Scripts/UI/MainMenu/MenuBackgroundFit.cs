using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class MenuBackgroundFit : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;
    [SerializeField] private float maxCameraSize = 5f;
    [SerializeField] private float paddingX = 1.5f;
    [SerializeField] private float paddingY = 0.5f;

    private void Awake()
    {
        FitBackground();
    }

    [ContextMenu("Fit Background")]
    public void FitBackground()
    {
        if (targetCamera == null) targetCamera = Camera.main;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();

        if (targetCamera == null || sr.sprite == null) return;

        Vector2 spriteSize = sr.sprite.bounds.size;

        float targetHeight = maxCameraSize * 2f + paddingY * 2f;
        float targetWidth = maxCameraSize * 2f * targetCamera.aspect + paddingX * 2f;

        float scaleX = targetWidth / spriteSize.x;
        float scaleY = targetHeight / spriteSize.y;
        float scale = Mathf.Max(scaleX, scaleY);

        transform.localScale = new Vector3(scale, scale, 1f);
    }
}