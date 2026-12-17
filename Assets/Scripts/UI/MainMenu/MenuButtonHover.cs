using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class MenuButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
    [SerializeField] private GameObject highlightImage;
    [SerializeField] private TMP_Text label;
    [SerializeField] private Color normalColor = new Color32(236, 212, 155, 255);
    [SerializeField] private Color highlightedColor = new Color32(39, 37, 30, 255);
    private bool hovered, selected;
    private void OnEnable() { hovered = selected = false; Refresh(); }
    private void OnDisable() { hovered = selected = false; Refresh(); }
    public void OnPointerEnter(PointerEventData e) { hovered = true; Refresh(); }
    public void OnPointerExit(PointerEventData e) { hovered = false; Refresh(); }
    public void OnSelect(BaseEventData e) { selected = true; Refresh(); }
    public void OnDeselect(BaseEventData e) { selected = false; Refresh(); }
    private void Refresh()
    {
        bool active = hovered || selected;
        if (highlightImage != null) highlightImage.SetActive(active);
        if (label != null) label.color = active ? highlightedColor : normalColor;
    }
}
