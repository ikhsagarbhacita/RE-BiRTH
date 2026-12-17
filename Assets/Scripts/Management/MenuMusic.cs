using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MenuMusic : MonoBehaviour
{
    [SerializeField] private float targetVolume = 1f;
    [SerializeField] private float fadeInDuration = 2f;
    [SerializeField] private float fadeOutDuration = 1f;

    private AudioSource audioSource;
    private Coroutine fadeRoutine;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.volume = 0f;
    }

    private void Start()
    {
        audioSource.Play();
        FadeTo(targetVolume, fadeInDuration);
    }

    public void FadeOut()
    {
        FadeTo(0f, fadeOutDuration);
    }

    private void FadeTo(float target, float duration)
    {
        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        fadeRoutine = StartCoroutine(FadeVolume(target, duration));
    }

    private IEnumerator FadeVolume(float target, float duration)
    {
        float startVolume = audioSource.volume;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            audioSource.volume = Mathf.Lerp(startVolume, target,
                Mathf.Clamp01(elapsed / duration));

            yield return null;
        }

        audioSource.volume = target;
        fadeRoutine = null;
    }
}