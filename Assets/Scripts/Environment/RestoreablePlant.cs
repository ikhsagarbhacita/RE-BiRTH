using System;
using UnityEngine;
using UnityEngine.Events;

public class RestoreablePlant : MonoBehaviour
{
    [Header("Plant Visual")]
    [SerializeField] private GameObject witheredVisual;
    [SerializeField] private GameObject restoredVisual;

    [Header("Restoration Settings")]
    [SerializeField, Min(1)] private int requiredHits = 3;

    [Header("Restoration VFX")]
    [SerializeField] private ParticleSystem restorationVFX;

    [Header("Events")]
    [SerializeField] private UnityEvent onRestored;

    public event Action OnRestored;

    private int currentHits;
    private bool isRestored;

    public bool IsRestored => isRestored;
    public int CurrentHits => currentHits;
    public int RequiredHits => requiredHits;

    private void Awake()
    {
        currentHits = 0;
        isRestored = false;

        if (witheredVisual != null) witheredVisual.SetActive(true);
        if (restoredVisual != null) restoredVisual.SetActive(false);
    }

    public void ReceiveWater(int amount = 1)
    {
        if (isRestored || amount <= 0) return;

        currentHits = Mathf.Min(currentHits + amount, requiredHits);

        Debug.Log($"{gameObject.name} | Water: {currentHits}/{requiredHits}");

        if (currentHits >= requiredHits) Restore();
    }

    private void Restore()
    {
        if (isRestored) return;

        isRestored = true;

        if (witheredVisual != null) witheredVisual.SetActive(false);
        if (restoredVisual != null) restoredVisual.SetActive(true);
        if (restorationVFX != null) restorationVFX.Play();

        Debug.Log($"{gameObject.name} successfully restored!");

        OnRestored?.Invoke();
        onRestored?.Invoke();
    }

    [ContextMenu("Test Restoration")]
    private void TestRestoration()
    {
        ReceiveWater(requiredHits);
    }
}
