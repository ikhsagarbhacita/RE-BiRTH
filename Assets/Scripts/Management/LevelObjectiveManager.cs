using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelObjectiveManager : MonoBehaviour
{
    public static LevelObjectiveManager instance;

    public enum LevelState { Playing, Completed, GameOver }

    [Header("Level Objectives")]
    [SerializeField] private Enemy[] requiredEnemies;
    [SerializeField] private RestoreablePlant[] requiredPlants;

    private readonly HashSet<Enemy> trackedEnemies = new HashSet<Enemy>();
    private readonly HashSet<RestoreablePlant> trackedPlants = new HashSet<RestoreablePlant>();

    private int defeatedEnemies;
    private int restoredPlants;
    private bool objectivesAnnounced;

    public int DefeatedEnemies => defeatedEnemies;
    public int RestoredPlants => restoredPlants;

    public int TotalEnemies { get; private set; }
    public int TotalPlants { get; private set; }

    public LevelState State { get; private set; } = LevelState.Playing;

    public bool ObjectivesCompleted => defeatedEnemies >= TotalEnemies && restoredPlants >= TotalPlants;

    public event Action OnObjectivesChanged;
    public event Action OnObjectivesCompleted;
    public event Action OnLevelCompleted;
    public event Action OnGameOver;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
    }

    private void Start()
    {
        RegisterObjectives();
        UpdateObjectives();
    }

    private void OnEnable()
    {
        PlayerManager.OnPlayerDeath += HandlePlayerDeath;
    }

    private void OnDisable()
    {
        PlayerManager.OnPlayerDeath -= HandlePlayerDeath;
    }

    private void OnDestroy()
    {
        foreach (Enemy enemy in trackedEnemies)
        {
            if (enemy != null) enemy.OnDied -= HandleEnemyDefeated;
        }

        foreach (RestoreablePlant plant in trackedPlants)
        {
            if (plant != null) plant.OnRestored -= HandlePlantRestored;
        }

        if (instance == this) instance = null;
    }

    private void RegisterObjectives()
    {
        foreach (Enemy enemy in requiredEnemies)
        {
            if (enemy == null || !trackedEnemies.Add(enemy)) continue;

            TotalEnemies++;

            if (enemy.IsDead) defeatedEnemies++;
            else enemy.OnDied += HandleEnemyDefeated;
        }

        foreach (RestoreablePlant plant in requiredPlants)
        {
            if (plant == null || !trackedPlants.Add(plant)) continue;

            TotalPlants++;

            if (plant.IsRestored) restoredPlants++;
            else plant.OnRestored += HandlePlantRestored;
        }
    }

    private void HandleEnemyDefeated()
    {
        if (State != LevelState.Playing) return;

        defeatedEnemies++;
        UpdateObjectives();
    }

    private void HandlePlantRestored()
    {
        if (State != LevelState.Playing) return;

        restoredPlants++;
        UpdateObjectives();
    }

    private void UpdateObjectives()
    {
        Debug.Log($"Enemies: {defeatedEnemies}/{TotalEnemies} | Plants: {restoredPlants}/{TotalPlants}");

        OnObjectivesChanged?.Invoke();

        if (ObjectivesCompleted && !objectivesAnnounced)
        {
            objectivesAnnounced = true;

            Debug.Log("All objectives completed! Level Exit unlocked.");

            OnObjectivesCompleted?.Invoke();
        }
    }

    public bool TryCompleteLevel()
    {
        if (State != LevelState.Playing) return false;

        if (PlayerManager.instance == null || !PlayerManager.instance.IsPlayerAlive) return false;

        if (!ObjectivesCompleted)
        {
            Debug.Log("Level Exit locked! Complete all objectives first.");
            return false;
        }

        State = LevelState.Completed;

        Debug.Log("LEVEL COMPLETE!");

        OnLevelCompleted?.Invoke();

        return true;
    }

    private void HandlePlayerDeath()
    {
        if (State != LevelState.Playing) return;

        if (PlayerManager.instance == null || !PlayerManager.instance.UsesGameOver) return;

        State = LevelState.GameOver;

        Debug.Log("GAME OVER!");

        OnGameOver?.Invoke();
    }

    public void RetryLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
