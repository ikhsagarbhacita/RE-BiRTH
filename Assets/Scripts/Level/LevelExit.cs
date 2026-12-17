using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class LevelExit : MonoBehaviour
{
    [Header("Exit Visual")]
    [SerializeField] private GameObject lockedVisual;
    [SerializeField] private GameObject unlockedVisual;

    private LevelObjectiveManager objectiveManager;

    private void Start()
    {
        objectiveManager = LevelObjectiveManager.instance;

        if (objectiveManager == null)
        {
            Debug.LogWarning("LevelObjectiveManager not found!");
            return;
        }

        objectiveManager.OnObjectivesChanged += UpdateExitVisual;

        UpdateExitVisual();
    }

    private void OnDestroy()
    {
        if (objectiveManager != null)
        {
            objectiveManager.OnObjectivesChanged -= UpdateExitVisual;
        }
    }

    private void UpdateExitVisual()
    {
        if (objectiveManager == null) return;

        bool isUnlocked = objectiveManager.ObjectivesCompleted;

        if (lockedVisual != null)
            lockedVisual.SetActive(!isUnlocked);

        if (unlockedVisual != null)
            unlockedVisual.SetActive(isUnlocked);

        Debug.Log($"Level Exit | Unlocked: {isUnlocked}");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        CheckPlayer(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (objectiveManager == null) return;

        if (!objectiveManager.ObjectivesCompleted) return;

        CheckPlayer(other);
    }

    private void CheckPlayer(Collider2D other)
    {
        if (objectiveManager == null) return;

        PlayerHealth player =
            other.GetComponentInParent<PlayerHealth>();

        if (player == null || player.IsDead) return;

        objectiveManager.TryCompleteLevel();
    }
}
