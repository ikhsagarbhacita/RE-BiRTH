using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel, countdownPanel, pauseButton;
    [SerializeField] private TMP_Text descriptionText, countdownText;
    [SerializeField] private string mainMenuScene = "MainMenu";
    private bool paused, counting;
    private Coroutine countdown;
    private bool CanPause => LevelObjectiveManager.instance != null && LevelObjectiveManager.instance.State == LevelObjectiveManager.LevelState.Playing && PlayerManager.instance != null && PlayerManager.instance.IsPlayerAlive;
    private void Start()
    {
        pausePanel.SetActive(false);
        countdownPanel.SetActive(false);
    }
    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) TogglePause();
    }
    public void TogglePause()
    {
        if (!CanPause) return;
        if (counting) { StopCoroutine(countdown); counting = false; OpenPause(); }
        else if (paused) Resume();
        else OpenPause();
    }
    private void OpenPause()
    {
        paused = true;
        Time.timeScale = 0f;
        countdownPanel.SetActive(false);
        pausePanel.SetActive(true);
        if (pauseButton != null) pauseButton.SetActive(false);
        if (descriptionText != null) descriptionText.text = NarratorMessageSystem.Pause();
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
    }
    public void Resume()
    {
        if (!paused || counting || !CanPause) return;
        counting = true;
        pausePanel.SetActive(false);
        countdownPanel.SetActive(true);
        countdown = StartCoroutine(ResumeRoutine());
    }
    private IEnumerator ResumeRoutine()
    {
        for (int i = 3; i > 0; i--)
        {
            countdownText.text = i.ToString();
            yield return new WaitForSecondsRealtime(1f);
        }
        countdownPanel.SetActive(false);
        paused = counting = false;
        if (pauseButton != null) pauseButton.SetActive(true);
        if (CanPause) Time.timeScale = 1f;
    }
    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void MainMenu()
    {
        if (!Application.CanStreamedLevelBeLoaded(mainMenuScene)) { Debug.LogWarning("Main Menu scene is not available yet."); return; }
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuScene);
    }
}
