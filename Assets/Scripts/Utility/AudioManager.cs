using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Quản lý âm thanh toàn cửu cho âm thanh hiệu ứng và nhạc nền
/// </summary>
public class AudioManager : MonoBehaviour
{
    [Header("Âm Thanh Cài Đặt")]
    [Range(0f, 1f)]
    [Tooltip("Âm lượng chủ")]
    public float masterVolume = 1f;

    [Range(0f, 1f)]
    [Tooltip("Âm lượng hiệu ứng âm thanh")]
    public float sfxVolume = 0.8f;

    [Range(0f, 1f)]
    [Tooltip("Âm lượng nhạc nền")]
    public float musicVolume = 0.6f;

    private Dictionary<string, AudioClip> audioClips = new Dictionary<string, AudioClip>();
    private AudioSource musicSource;
    private List<AudioSource> sfxSources = new List<AudioSource>();

    public static AudioManager instance = null;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != this)
        {
            Destroy(gameObject);
            return;
        }

        InitializeAudioSources();
    }

    /// <summary>
    /// Khởi tạo nguồn âm thanh
    /// </summary>
    private void InitializeAudioSources()
    {
        // Nguồn nhạc
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;

        // Tạo pool các nguồn hiệu ứng
        for (int i = 0; i < 10; i++)
        {
            AudioSource sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
            sfxSources.Add(sfxSource);
        }
    }

    /// <summary>
    /// Phát nhạc nền
    /// </summary>
    public static void PlayMusic(AudioClip clip)
    {
        if (instance == null || clip == null) return;

        instance.musicSource.clip = clip;
        instance.musicSource.volume = instance.masterVolume * instance.musicVolume;
        instance.musicSource.Play();
    }

    /// <summary>
    /// Dừng nhạc nền
    /// </summary>
    public static void StopMusic()
    {
        if (instance == null) return;
        instance.musicSource.Stop();
    }

    /// <summary>
    /// Phát hiệu ứng âm thanh
    /// </summary>
    public static void PlaySFX(AudioClip clip, float pitch = 1f, bool randomPitch = false)
    {
        if (instance == null || clip == null) return;

        // Tìm nguồn âm thanh có săn
        AudioSource availableSource = null;
        foreach (AudioSource source in instance.sfxSources)
        {
            if (!source.isPlaying)
            {
                availableSource = source;
                break;
            }
        }

        // Nếu không có nguồn, tạo miến mới
        if (availableSource == null)
        {
            availableSource = instance.gameObject.AddComponent<AudioSource>();
            availableSource.playOnAwake = false;
            instance.sfxSources.Add(availableSource);
        }

        availableSource.clip = clip;
        availableSource.volume = instance.masterVolume * instance.sfxVolume;
        availableSource.pitch = randomPitch ? Random.Range(0.9f, 1.1f) : pitch;
        availableSource.Play();
    }

    /// <summary>
    /// Đặt âm lượng chủ
    /// </summary>
    public static void SetMasterVolume(float volume)
    {
        if (instance == null) return;
        instance.masterVolume = Mathf.Clamp01(volume);
    }
}
