using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class SplashSequence : MonoBehaviour
{
    [Header("Layers (CanvasGroup)")]
    [SerializeField] private CanvasGroup logo;
    [SerializeField] private CanvasGroup presents;
    [Tooltip("Image hitam full-screen + CanvasGroup, alpha awal 0, Raycast Target mati.")]
    [SerializeField] private CanvasGroup screenFade;

    [Header("Scene Tujuan")]
    [SerializeField] private string nextSceneName = "MainMenu";

    [Header("Timing (detik)")]
    [SerializeField] private float startDelay = 0.6f;
    [SerializeField] private float logoFadeIn = 1.2f;
    [SerializeField] private float presentsDelay = 0.5f;
    [SerializeField] private float presentsFadeIn = 0.8f;
    [SerializeField] private float holdTime = 1.6f;
    [SerializeField] private float fadeOut = 1.0f;
    [SerializeField] private float fadeOutWhenSkipped = 0.35f;

    [Header("Animasi Logo")]
    [SerializeField, Range(0.8f, 1f)] private float logoStartScale = 0.94f;

    [Header("Opsi")]
    [SerializeField] private bool allowSkip = true;

    private bool skipRequested;

    private void Start()
    {
        SetAlpha(logo, 0f);
        SetAlpha(presents, 0f);
        SetAlpha(screenFade, 0f);
        if (logo != null) logo.transform.localScale = Vector3.one * logoStartScale;
        StartCoroutine(Run());
    }

    private void Update()
    {
        if (!allowSkip || skipRequested) return;
        if (SkipPressed()) skipRequested = true;
    }

    private static bool SkipPressed()
    {
#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;
        if (kb != null && kb.anyKey.wasPressedThisFrame) return true;
        var mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame) return true;
        var pad = Gamepad.current;
        if (pad != null && (pad.buttonSouth.wasPressedThisFrame || pad.startButton.wasPressedThisFrame)) return true;
        return false;
#else
        return Input.anyKeyDown;
#endif
    }

    private IEnumerator Run()
    {
        // Start load next Scene di bg.
        AsyncOperation op = SceneManager.LoadSceneAsync(nextSceneName);
        op.allowSceneActivation = false;

        yield return Wait(startDelay);
        yield return Fade(logo, 0f, 1f, logoFadeIn, scaleLogo: true);
        yield return Wait(presentsDelay);
        yield return Fade(presents, 0f, 1f, presentsFadeIn);
        yield return Wait(holdTime);
        yield return Fade(screenFade, 0f, 1f, skipRequested ? fadeOutWhenSkipped : fadeOut, respectSkip: false);

        // Tunggu scene ready (progress stop di 0.9 saat allowSceneActivation = false).
        while (op.progress < 0.9f) yield return null;
        op.allowSceneActivation = true;
    }

    private IEnumerator Wait(float seconds)
    {
        float t = 0f;
        while (t < seconds && !skipRequested)
        {
            t += Time.unscaledDeltaTime;
            yield return null;
        }
    }

    private IEnumerator Fade(CanvasGroup group, float from, float to, float duration, bool scaleLogo = false, bool respectSkip = true)
    {
        if (group == null) yield break;
        float t = 0f;
        while (t < duration && !(respectSkip && skipRequested))
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / duration));
            group.alpha = Mathf.Lerp(from, to, k);
            if (scaleLogo) group.transform.localScale = Vector3.one * Mathf.Lerp(logoStartScale, 1f, k);
            yield return null;
        }
        group.alpha = to;
        if (scaleLogo) group.transform.localScale = Vector3.one;
    }

    private static void SetAlpha(CanvasGroup g, float a)
    {
        if (g != null) g.alpha = a;
    }
}
