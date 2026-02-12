using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Quản lý menu cài đặt
/// </summary>
public class SettingsMenu : MonoBehaviour
{
    [Header("UI Tham Chiếu")]
    [Tooltip("Slider âm lượng chủ")]
    public Slider masterVolumeSlider;

    [Tooltip("Slider âm lượng SFX")]
    public Slider sfxVolumeSlider;

    [Tooltip("Slider âm lượng nhạc nền")]
    public Slider musicVolumeSlider;

    [Tooltip("Toggle full screen")]
    public Toggle fullscreenToggle;

    private void Start()
    {
        // Khởi tạo giá trị slider từ PlayerPrefs
        if (masterVolumeSlider != null)
        {
            masterVolumeSlider.value = PlayerPrefs.GetFloat("MasterVolume", 1f);
            masterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeChanged);
        }

        if (sfxVolumeSlider != null)
        {
            sfxVolumeSlider.value = PlayerPrefs.GetFloat("SFXVolume", 0.8f);
            sfxVolumeSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
        }

        if (musicVolumeSlider != null)
        {
            musicVolumeSlider.value = PlayerPrefs.GetFloat("MusicVolume", 0.6f);
            musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
        }

        if (fullscreenToggle != null)
        {
            fullscreenToggle.isOn = PlayerPrefs.GetInt("Fullscreen", 1) == 1;
            fullscreenToggle.onValueChanged.AddListener(OnFullscreenToggled);
        }
    }

    /// <summary>
    /// Thay đổi âm lượng chủ
    /// </summary>
    private void OnMasterVolumeChanged(float value)
    {
        AudioManager.SetMasterVolume(value);
        PlayerPrefs.SetFloat("MasterVolume", value);
    }

    /// <summary>
    /// Thay đổi âm lượng SFX
    /// </summary>
    private void OnSFXVolumeChanged(float value)
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.sfxVolume = value;
        }
        PlayerPrefs.SetFloat("SFXVolume", value);
    }

    /// <summary>
    /// Thay đổi âm lượng nhạc nền
    /// </summary>
    private void OnMusicVolumeChanged(float value)
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.musicVolume = value;
        }
        PlayerPrefs.SetFloat("MusicVolume", value);
    }

    /// <summary>
    /// Thay đổi chế độ full screen
    /// </summary>
    private void OnFullscreenToggled(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
        PlayerPrefs.SetInt("Fullscreen", isFullscreen ? 1 : 0);
    }

    /// <summary>
    /// Lưu tất cả cài đặt
    /// </summary>
    public void SaveSettings()
    {
        PlayerPrefs.Save();
        Debug.Log("✓ Cài đặt đã được lưu");
    }
}
