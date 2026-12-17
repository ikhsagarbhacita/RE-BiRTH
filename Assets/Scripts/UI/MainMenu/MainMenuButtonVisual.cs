using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Button))]
public class MainMenuButtonVisual : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler,
    ISelectHandler, IDeselectHandler
{
    [Header("Visual")]
    [SerializeField] private GameObject highlightImage;
    [SerializeField] private GameObject markerImage;
    [SerializeField] private GameObject lineImage;
    [SerializeField] private TMP_Text buttonText;

    [Header("Colors")]
    [SerializeField] private Color normalColor = new Color32(244, 232, 209, 255);
    [SerializeField] private Color highlightColor = new Color32(35, 43, 50, 255);
    [SerializeField] private Color disabledColor = new Color32(170, 163, 154, 255);

    private Button button;
    private bool selected;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        selected = EventSystem.current != null &&
                   EventSystem.current.currentSelectedGameObject == gameObject;

        Refresh();
    }

    private void Update()
    {
        Refresh();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!button.IsInteractable()) return;

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(gameObject);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        // Pertahankan highlight terakhir.
    }

    public void OnSelect(BaseEventData eventData)
    {
        selected = true;
        Refresh();
    }

    public void OnDeselect(BaseEventData eventData)
    {
        selected = false;
        Refresh();
    }

    private void Refresh()
    {
        if (button == null) return;

        bool available = button.IsInteractable();
        bool active = available && selected;

        if (highlightImage != null) highlightImage.SetActive(active);
        if (markerImage != null) markerImage.SetActive(active);
        if (lineImage != null) lineImage.SetActive(!active);

        if (buttonText != null)
            buttonText.color = !available ? disabledColor : active ? highlightColor : normalColor;
    }
}