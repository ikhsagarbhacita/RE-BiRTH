using UnityEngine;
using UnityEngine.EventSystems;

public class SliderHandleAnimation : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler,
    IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private RectTransform handle;
    [SerializeField] private float hoverScale = 1.15f;
    [SerializeField] private float pressedScale = 1.3f;
    [SerializeField] private float animationSpeed = 12f;

    private Vector3 originalScale;
    private bool hovered;
    private bool pressed;

    private void Awake()
    {
        if (handle != null)
            originalScale = handle.localScale;
    }

    private void OnDisable()
    {
        hovered = false;
        pressed = false;

        if (handle != null)
            handle.localScale = originalScale;
    }

    private void Update()
    {
        if (handle == null) return;

        float scale = pressed ? pressedScale : hovered ? hoverScale : 1f;

        handle.localScale = Vector3.Lerp(
            handle.localScale,
            originalScale * scale,
            1f - Mathf.Exp(-animationSpeed * Time.unscaledDeltaTime));
    }

    public void OnPointerEnter(PointerEventData eventData) => hovered = true;
    public void OnPointerExit(PointerEventData eventData) => hovered = false;
    public void OnPointerDown(PointerEventData eventData) => pressed = true;
    public void OnPointerUp(PointerEventData eventData) => pressed = false;
}