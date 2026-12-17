using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelUI : MonoBehaviour
{
    [Header("Objectives UI")]
    [SerializeField] private TMP_Text plantsLabelText;
    [SerializeField] private TMP_Text plantsCountText;
    [SerializeField] private TMP_Text enemiesLabelText;
    [SerializeField] private TMP_Text enemiesCountText;
    [SerializeField] private TMP_Text exitStatusText;

    [Header("Result Panels")]
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject gameOverPanel;

    [SerializeField] private TMP_Text victoryDescription;
    [SerializeField] private TMP_Text gameOverDescription;

    [Header("Result Settings")]
    [SerializeField] private float resultDelay = 1f;

    [Header("Scene Navigation")]
    [SerializeField] private string mainMenuScene = "MainMenu";
    [SerializeField] private string nextLevelScene = "Level_02_CityArea";

    private LevelObjectiveManager objectiveManager;

    private void Start()
    {
        if (victoryPanel != null) victoryPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        objectiveManager = LevelObjectiveManager.instance;

        if (objectiveManager == null)
        {
            Debug.LogWarning("LevelObjectiveManager not found!");
            return;
        }

        objectiveManager.OnObjectivesChanged += UpdateObjectivesUI;
        objectiveManager.OnLevelCompleted += ShowVictory;
        objectiveManager.OnGameOver += ShowGameOver;

        UpdateObjectivesUI();
    }

    private void OnDestroy()
    {
        if (objectiveManager == null) return;

        objectiveManager.OnObjectivesChanged -= UpdateObjectivesUI;
        objectiveManager.OnLevelCompleted -= ShowVictory;
        objectiveManager.OnGameOver -= ShowGameOver;
    }

    private void UpdateObjectivesUI()
    {
        Color normalColor = new Color32(243, 240, 231, 255);
        Color completedColor = new Color32(169, 215, 160, 255);
        Color lockedColor = new Color32(223, 182, 116, 255);
        Color unlockedColor = new Color32(168, 229, 255, 255);

        bool plantsCompleted = objectiveManager.RestoredPlants >= objectiveManager.TotalPlants;
        bool enemiesCompleted = objectiveManager.DefeatedEnemies >= objectiveManager.TotalEnemies;

        if (plantsLabelText != null)
        {
            plantsLabelText.text = "Restore Plants:";
            plantsLabelText.color = plantsCompleted ? completedColor : normalColor;
        }

        if (plantsCountText != null)
        {
            plantsCountText.text = $"{objectiveManager.RestoredPlants}/{objectiveManager.TotalPlants}";
            plantsCountText.color = plantsCompleted ? completedColor : normalColor;
        }

        if (enemiesLabelText != null)
        {
            enemiesLabelText.text = "Defeat Enemies:";
            enemiesLabelText.color = enemiesCompleted ? completedColor : normalColor;
        }

        if (enemiesCountText != null)
        {
            enemiesCountText.text = $"{objectiveManager.DefeatedEnemies}/{objectiveManager.TotalEnemies}";
            enemiesCountText.color = enemiesCompleted ? completedColor : normalColor;
        }

        if (exitStatusText != null)
        {
            bool unlocked = objectiveManager.ObjectivesCompleted;
            exitStatusText.text = unlocked ? "Reach the Exit Level!" : "Level Exit Locked!";
            exitStatusText.color = unlocked ? unlockedColor : lockedColor;
        }
    }

    private void ShowVictory()
    {
        if (victoryDescription != null) victoryDescription.text = NarratorMessageSystem.Victory();
        if (victoryPanel != null) victoryPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    private void ShowGameOver()
    {
        DeathCause cause = PlayerManager.instance != null && PlayerManager.instance.Health != null ? PlayerManager.instance.Health.LastDeathCause : DeathCause.Unknown;
        string message = NarratorMessageSystem.Death(cause);
        if (gameOverDescription != null) gameOverDescription.text = message;
        StartCoroutine(GameOverRoutine());
    }

    private IEnumerator GameOverRoutine()
    {
        yield return new WaitForSecondsRealtime(resultDelay);
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void RetryLevel()
    {
        if (objectiveManager != null) objectiveManager.RetryLevel();
    }
    public void ContinueLevel() => LoadScene(nextLevelScene);
    public void MainMenu() => LoadScene(mainMenuScene);
    private void LoadScene(string sceneName)
    {
        if (string.IsNullOrWhiteSpace(sceneName) || !Application.CanStreamedLevelBeLoaded(sceneName))
        { Debug.LogWarning($"Scene not available: {sceneName}"); return; }
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}
