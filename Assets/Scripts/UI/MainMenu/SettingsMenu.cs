using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class SettingsMenu : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioMixer audioMixer;

    [Header("Sliders")]
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("Value Text")]
    [SerializeField] private TMP_Text masterText;
    [SerializeField] private TMP_Text musicText;
    [SerializeField] private TMP_Text sfxText;

    [Header("Display")]
    [SerializeField] private Toggle fullscreenToggle;

    private void Start()
    {
        float master = PlayerPrefs.GetFloat("MasterVolume", 1f);
        float music = PlayerPrefs.GetFloat("MusicVolume", 0.7f);
        float sfx = PlayerPrefs.GetFloat("SFXVolume", 0.85f);

        if (masterSlider != null) masterSlider.SetValueWithoutNotify(master);
        if (musicSlider != null) musicSlider.SetValueWithoutNotify(music);
        if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(sfx);

        SetMasterVolume(master);
        SetMusicVolume(music);
        SetSFXVolume(sfx);

        bool fullscreen = PlayerPrefs.GetInt(
            "Fullscreen", Screen.fullScreen ? 1 : 0) == 1;

        if (fullscreenToggle != null)
            fullscreenToggle.SetIsOnWithoutNotify(fullscreen);

        SetFullscreen(fullscreen);
    }

    private void ApplyVolume(string parameter, float value, TMP_Text valueText)
    {
        value = Mathf.Clamp01(value);

        float db = value <= 0.0001f ? -80f : 20f * Mathf.Log10(value);

        if (audioMixer != null)
            audioMixer.SetFloat(parameter, db);

        if (valueText != null)
            valueText.text = Mathf.RoundToInt(value * 100f) + "%";

        PlayerPrefs.SetFloat(parameter, value);
    }

    public void SetMasterVolume(float value)
    {
        ApplyVolume("MasterVolume", value, masterText);
    }

    public void SetMusicVolume(float value)
    {
        ApplyVolume("MusicVolume", value, musicText);
    }

    public void SetSFXVolume(float value)
    {
        ApplyVolume("SFXVolume", value, sfxText);
    }

    public void SetFullscreen(bool value)
    {
        Screen.fullScreen = value;
        PlayerPrefs.SetInt("Fullscreen", value ? 1 : 0);
    }

    public void SaveSettings()
    {
        PlayerPrefs.Save();
    }

    private void OnDisable()
    {
        SaveSettings();
    }
}