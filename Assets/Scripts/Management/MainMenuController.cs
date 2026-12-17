using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class MainMenuController : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private CanvasGroup titlePanel;
    [SerializeField] private CanvasGroup mainMenuPanel;
    [SerializeField] private CanvasGroup settingsPanel;
    [SerializeField] private CanvasGroup creditsPanel;
    [SerializeField] private SettingsMenu settingsMenu;

    [Header("Default Selection")]
    [SerializeField] private GameObject firstMenuButton;
    [SerializeField] private GameObject firstSettingsButton;
    [SerializeField] private GameObject firstCreditsButton;

    [Header("Camera")]
    [SerializeField] private Camera menuCamera;
    [SerializeField] private Transform titleCameraPoint;
    [SerializeField] private Transform menuCameraPoint;
    [SerializeField] private float cameraSize = 5f;
    [SerializeField] private float cameraDuration = 1.6f;

    [Header("Title Screen")]
    [SerializeField] private TMP_Text pressAnyKeyText;
    [SerializeField] private float fadeDuration = 0.5f;

    [Header("Scene Navigation")]
    [SerializeField] private string firstLevelScene = "Level_01_ForestArea";

    [Header("Menu Environment")]
    [SerializeField] private MenuOrion menuOrion;
    [SerializeField] private MenuParallax[] parallaxLayers;

    [Header("Audio")]
    [SerializeField] private MenuMusic menuMusic;
    [SerializeField] private float sceneTransitionDelay = 1f;

    private enum MenuState
    {
        Intro, Title, Transition, MainMenu, Settings, Credits
    }

    private MenuState state = MenuState.Intro;

    private void Start()
    {
        Time.timeScale = 1f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        SetPanel(titlePanel, false);
        SetPanel(mainMenuPanel, false);
        SetPanel(settingsPanel, false);
        SetPanel(creditsPanel, false);

        SelectObject(null);
        SetMenuEnvironment(false, false);

        if (menuCamera != null)
        {
            menuCamera.orthographicSize = cameraSize;

            if (titleCameraPoint != null)
                menuCamera.transform.position = titleCameraPoint.position;
        }

        if (titlePanel == null || mainMenuPanel == null)
        {
            Debug.LogError("MainMenuController: TitlePanel or MainMenuPanel missing.");
            return;
        }

        StartCoroutine(TitleIntro());
    }

    private void Update()
    {
        if (state == MenuState.Title)
        {
            AnimatePressAnyKey();

            if (AnyInputPressed())
            {
                state = MenuState.Transition;
                StartCoroutine(EnterMainMenu());
            }
        }

        bool escapePressed = Keyboard.current != null &&
                             Keyboard.current.escapeKey.wasPressedThisFrame;

        bool backPressed = Gamepad.current != null &&
                           Gamepad.current.buttonEast.wasPressedThisFrame;

        if (escapePressed || backPressed)
        {
            if (state == MenuState.Settings || state == MenuState.Credits)
                BackToMainMenu();
        }
    }

    private bool AnyInputPressed()
    {
        bool keyboard = Keyboard.current != null &&
                        Keyboard.current.anyKey.wasPressedThisFrame;

        bool mouse = Mouse.current != null &&
                     Mouse.current.leftButton.wasPressedThisFrame;

        bool gamepad = Gamepad.current != null &&
                       (Gamepad.current.buttonSouth.wasPressedThisFrame ||
                        Gamepad.current.startButton.wasPressedThisFrame);

        return keyboard || mouse || gamepad;
    }

    private IEnumerator TitleIntro()
    {
        yield return FadePanel(titlePanel, true);
        state = MenuState.Title;
    }

    private IEnumerator EnterMainMenu()
    {
        yield return FadePanel(titlePanel, false);

        SetMenuEnvironment(true, false);

        yield return MoveCamera();
        yield return FadePanel(mainMenuPanel, true);

        state = MenuState.MainMenu;

        SelectObject(firstMenuButton);
        SetMenuEnvironment(true, true);
    }

    private IEnumerator MoveCamera()
    {
        if (menuCamera == null || menuCameraPoint == null)
            yield break;

        Vector3 startPosition = menuCamera.transform.position;
        Vector3 targetPosition = menuCameraPoint.position;

        float elapsed = 0f;

        while (elapsed < cameraDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / cameraDuration);
            t = Mathf.SmoothStep(0f, 1f, t);

            menuCamera.transform.position =
                Vector3.Lerp(startPosition, targetPosition, t);

            yield return null;
        }

        menuCamera.transform.position = targetPosition;
        menuCamera.orthographicSize = cameraSize;
    }

    private void SetMenuEnvironment(bool running, bool interactive)
    {
        if (menuOrion != null)
        {
            menuOrion.SetRunning(running);
            menuOrion.SetInteractive(interactive);
        }

        if (parallaxLayers == null) return;

        foreach (MenuParallax layer in parallaxLayers)
        {
            if (layer != null)
                layer.SetRunning(running);
        }
    }

    private void AnimatePressAnyKey()
    {
        if (pressAnyKeyText == null) return;

        Color color = pressAnyKeyText.color;

        color.a = Mathf.Lerp(0.35f, 1f,
            (Mathf.Sin(Time.unscaledTime * 2.5f) + 1f) * 0.5f);

        pressAnyKeyText.color = color;
    }

    private void SelectObject(GameObject target)
    {
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(target);
    }

    private void SetPanel(CanvasGroup panel, bool visible)
    {
        if (panel == null) return;

        panel.alpha = visible ? 1f : 0f;
        panel.interactable = visible;
        panel.blocksRaycasts = visible;
        panel.gameObject.SetActive(visible);
    }

    private IEnumerator FadePanel(CanvasGroup panel, bool visible)
    {
        if (panel == null) yield break;

        panel.gameObject.SetActive(true);
        panel.interactable = false;
        panel.blocksRaycasts = false;

        float startAlpha = panel.alpha;
        float targetAlpha = visible ? 1f : 0f;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            panel.alpha = Mathf.Lerp(startAlpha, targetAlpha,
                Mathf.Clamp01(elapsed / fadeDuration));

            yield return null;
        }

        SetPanel(panel, visible);
    }

    public void PlayGame()
    {
        if (state != MenuState.MainMenu) return;

        if (!Application.CanStreamedLevelBeLoaded(firstLevelScene))
        {
            Debug.LogWarning("Level scene not found: " + firstLevelScene);
            return;
        }

        state = MenuState.Transition;

        SetMenuEnvironment(false, false);
        SelectObject(null);

        StartCoroutine(StartGameSequence());
    }

    private IEnumerator StartGameSequence()
    {
        if (menuMusic != null) menuMusic.FadeOut();

        yield return FadePanel(mainMenuPanel, false);

        yield return new WaitForSecondsRealtime(
            Mathf.Max(0f, sceneTransitionDelay - fadeDuration));

        Time.timeScale = 1f;
        SceneManager.LoadScene(firstLevelScene);
    }

    public void OpenSettings()
    {
        if (state != MenuState.MainMenu) return;

        if (settingsPanel == null)
        {
            Debug.LogWarning("SettingsPanel is not assigned.");
            return;
        }

        SetMenuEnvironment(false, false);
        SelectObject(null);

        SetPanel(mainMenuPanel, false);
        SetPanel(settingsPanel, true);

        state = MenuState.Settings;

        SelectObject(firstSettingsButton);
    }

    public void OpenCredits()
    {
        if (state != MenuState.MainMenu) return;

        if (creditsPanel == null)
        {
            Debug.LogWarning("CreditsPanel is not assigned.");
            return;
        }

        SetMenuEnvironment(false, false);
        SelectObject(null);

        SetPanel(mainMenuPanel, false);
        SetPanel(creditsPanel, true);

        state = MenuState.Credits;

        SelectObject(firstCreditsButton);
    }

    public void BackToMainMenu()
    {
        if (state != MenuState.Settings && state != MenuState.Credits)
            return;

        if (state == MenuState.Settings && settingsMenu != null)
            settingsMenu.SaveSettings();

        SelectObject(null);

        SetPanel(settingsPanel, false);
        SetPanel(creditsPanel, false);
        SetPanel(mainMenuPanel, true);

        state = MenuState.MainMenu;

        SelectObject(firstMenuButton);
        SetMenuEnvironment(true, true);
    }

    public void QuitGame()
    {
        if (state != MenuState.MainMenu) return;

        Debug.Log("Earth can wait. Apparently.");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}