using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsPanel : MonoBehaviour
{
    const string VolumeKey = "settings.masterVolume";
    const float DefaultVolume = 1f;

    [SerializeField] Slider volumeSlider;
    [SerializeField] TMP_Text volumeValue;
    [SerializeField] Button backButton;
    [SerializeField] Button resetButton;
    [SerializeField] Button saveButton;

    public event Action Closed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void LoadSavedVolume()
    {
        AudioListener.volume = ReadSavedVolume();
    }

    static float ReadSavedVolume()
    {
        return Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey, DefaultVolume));
    }

    void Awake()
    {
        volumeSlider.onValueChanged.AddListener(OnVolumeChanged);

        // Buttons
        backButton.onClick.AddListener(Back);
        resetButton.onClick.AddListener(RestoreDefaults);
        saveButton.onClick.AddListener(Save);
    }

    void OnEnable()
    {
        SetVolume(ReadSavedVolume());
    }

    void SetVolume(float value)
    {
        value = Mathf.Clamp01(value);
        volumeSlider.SetValueWithoutNotify(value);
        OnVolumeChanged(value);
    }

    void OnVolumeChanged(float value)
    {
        AudioListener.volume = value;
        volumeValue.text = $"{Mathf.RoundToInt(value * 100f)}%";
    }

    public void Back()
    {
        gameObject.SetActive(false);
        Closed?.Invoke();
    }

    void RestoreDefaults()
    {
        SetVolume(DefaultVolume);
    }

    void Save()
    {
        PlayerPrefs.SetFloat(VolumeKey, volumeSlider.value);
        PlayerPrefs.Save();
    }
}
