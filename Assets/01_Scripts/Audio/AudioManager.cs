using UnityEngine;
using System;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("1. Danh sách Âm thanh")]
    public Sound[] musicSounds;
    public Sound[] sfxSounds;

    [Header("2. Nguồn phát (Kéo AudioSource vào đây)")]
    public AudioSource musicSource;
    public AudioSource sfxSource;
    public AudioSource voiceSource;

    [Header("2.1 Loop SFX Source (dùng cho âm giữ phím: bước chân, trượt tường...)")]
    public AudioSource loopSfxSource;

    [Header("3. Volume Multipliers (0..1)")]
    [Range(0f, 1f)] public float masterMul = 1f;
    [Range(0f, 1f)] public float musicMul = 1f;
    [Range(0f, 1f)] public float sfxMul = 1f;

    private const string PREF_MASTER = "Audio_Master";
    private const string PREF_MUSIC = "Audio_Music";
    private const string PREF_SFX = "Audio_SFX";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Tự động tạo AudioSource nếu quên kéo vào Inspector
        if (musicSource == null) musicSource = gameObject.AddComponent<AudioSource>();
        if (sfxSource == null) sfxSource = gameObject.AddComponent<AudioSource>();
        if (voiceSource == null) voiceSource = gameObject.AddComponent<AudioSource>();
        if (loopSfxSource == null) loopSfxSource = gameObject.AddComponent<AudioSource>();

        // Setup mặc định an toàn
        musicSource.playOnAwake = false;
        musicSource.loop = true;
        musicSource.spatialBlend = 0f;

        sfxSource.playOnAwake = false;
        sfxSource.loop = false;
        sfxSource.spatialBlend = 0f;

        voiceSource.playOnAwake = false;
        voiceSource.loop = false;
        voiceSource.spatialBlend = 0f;

        // Loop SFX
        loopSfxSource.playOnAwake = false;
        loopSfxSource.loop = true;
        loopSfxSource.spatialBlend = 0f;

        LoadVolumePrefs();
        ApplyCurrentVolumes(); // áp dụng ngay
    }

    // =========================
    // MUSIC
    // =========================
    public void PlayMusic(string name)
    {
        if (musicSource == null || musicSource.gameObject == null) return;

        Sound s = Array.Find(musicSounds, x => x.name == name);
        if (s == null)
        {
            Debug.LogWarning("Không thấy nhạc: " + name);
            return;
        }
        if (s.clip == null)
        {
            Debug.LogWarning("Nhạc bị thiếu clip (null): " + name);
            return;
        }

        if (musicSource.isPlaying && musicSource.clip == s.clip) return;

        musicSource.clip = s.clip;

        float finalVol = Mathf.Clamp01(s.volume) * masterMul * musicMul;
        musicSource.volume = finalVol;

        musicSource.pitch = (s.pitch <= 0f) ? 1f : s.pitch;
        musicSource.loop = true;
        musicSource.spatialBlend = 0f;

        musicSource.Play();
    }

    public void StopMusic()
    {
        if (musicSource != null) musicSource.Stop();
    }

    // =========================
    // SFX (OneShot)
    // =========================
    public void PlaySFX(string name)
    {
        if (sfxSource == null || sfxSource.gameObject == null) return;

        Sound s = Array.Find(sfxSounds, x => x.name == name);
        if (s == null || s.clip == null) return;

        float finalVol = Mathf.Clamp01(s.volume) * masterMul * sfxMul;
        sfxSource.PlayOneShot(s.clip, finalVol);
    }

    public void PlaySFX_Single(string name)
    {
        if (voiceSource == null || voiceSource.gameObject == null) return;

        Sound s = Array.Find(sfxSounds, x => x.name == name);
        if (s == null || s.clip == null) return;

        voiceSource.clip = s.clip;
        voiceSource.pitch = (s.pitch <= 0f) ? 1f : s.pitch;
        voiceSource.volume = Mathf.Clamp01(s.volume) * masterMul * sfxMul;
        voiceSource.Play();
    }

    public void PlaySFX_NoSpam(string name)
    {
        if (sfxSource == null || sfxSource.gameObject == null) return;

        Sound s = Array.Find(sfxSounds, x => x.name == name);
        if (s == null || s.clip == null) return;

        if (sfxSource.isPlaying && sfxSource.clip == s.clip) return;

        sfxSource.clip = s.clip;
        sfxSource.pitch = (s.pitch <= 0f) ? 1f : s.pitch;
        sfxSource.volume = Mathf.Clamp01(s.volume) * masterMul * sfxMul;
        sfxSource.Play();
    }

    public void StopSFX(string name)
    {
        Sound s = Array.Find(sfxSounds, x => x.name == name);
        if (s == null)
        {
            Debug.LogWarning("Không tìm thấy âm thanh để dừng: " + name);
            return;
        }

        if (sfxSource.isPlaying && sfxSource.clip == s.clip)
        {
            sfxSource.Stop();
            sfxSource.clip = null;
        }

        if (voiceSource.isPlaying && voiceSource.clip == s.clip)
        {
            voiceSource.Stop();
            voiceSource.clip = null;
        }
    }

    // =========================
    // LOOP SFX (Giữ phím -> kêu, thả -> tắt ngay)
    // =========================
    public void PlayLoopSFX(string name)
    {
        if (loopSfxSource == null || loopSfxSource.gameObject == null) return;

        Sound s = Array.Find(sfxSounds, x => x.name == name);
        if (s == null || s.clip == null) return;

        // đang play đúng clip rồi thì thôi
        if (loopSfxSource.isPlaying && loopSfxSource.clip == s.clip) return;

        loopSfxSource.clip = s.clip;
        loopSfxSource.pitch = (s.pitch <= 0f) ? 1f : s.pitch;
        loopSfxSource.volume = Mathf.Clamp01(s.volume) * masterMul * sfxMul;
        loopSfxSource.loop = true;
        loopSfxSource.spatialBlend = 0f;
        loopSfxSource.Play();
    }

    public void StopLoopSFX()
    {
        if (loopSfxSource == null) return;
        if (!loopSfxSource.isPlaying) return;

        loopSfxSource.Stop();
        loopSfxSource.clip = null;
    }

    // =========================
    // VOLUME API cho UI Slider
    // =========================
    public void SetMasterVolume01(float v)
    {
        masterMul = Mathf.Clamp01(v);
        SaveVolumePrefs();
        ApplyCurrentVolumes();
    }

    public void SetMusicVolume01(float v)
    {
        musicMul = Mathf.Clamp01(v);
        SaveVolumePrefs();
        ApplyCurrentVolumes();
    }

    public void SetSFXVolume01(float v)
    {
        sfxMul = Mathf.Clamp01(v);
        SaveVolumePrefs();
        ApplyCurrentVolumes();
    }

    private void ApplyCurrentVolumes()
    {
        if (musicSource != null && musicSource.isPlaying && musicSource.clip != null)
        {
            Sound current = Array.Find(musicSounds, x => x.clip == musicSource.clip);
            float baseVol = (current != null) ? Mathf.Clamp01(current.volume) : 1f;
            musicSource.volume = baseVol * masterMul * musicMul;
        }

        if (voiceSource != null && voiceSource.isPlaying && voiceSource.clip != null)
        {
            Sound current = Array.Find(sfxSounds, x => x.clip == voiceSource.clip);
            float baseVol = (current != null) ? Mathf.Clamp01(current.volume) : 1f;
            voiceSource.volume = baseVol * masterMul * sfxMul;
        }

        // update loop volume ngay nếu đang loop
        if (loopSfxSource != null && loopSfxSource.isPlaying && loopSfxSource.clip != null)
        {
            Sound current = Array.Find(sfxSounds, x => x.clip == loopSfxSource.clip);
            float baseVol = (current != null) ? Mathf.Clamp01(current.volume) : 1f;
            loopSfxSource.volume = baseVol * masterMul * sfxMul;
        }
    }

    private void SaveVolumePrefs()
    {
        PlayerPrefs.SetFloat(PREF_MASTER, masterMul);
        PlayerPrefs.SetFloat(PREF_MUSIC, musicMul);
        PlayerPrefs.SetFloat(PREF_SFX, sfxMul);
        PlayerPrefs.Save();
    }

    private void LoadVolumePrefs()
    {
        masterMul = PlayerPrefs.GetFloat(PREF_MASTER, 1f);
        musicMul = PlayerPrefs.GetFloat(PREF_MUSIC, 1f);
        sfxMul = PlayerPrefs.GetFloat(PREF_SFX, 1f);
    }

    // Giữ các hàm cũ của bạn (nếu nơi khác đang gọi)
    public void MusicVolume(float volume01) => SetMusicVolume01(volume01);
    public void SFXVolume(float volume01) => SetSFXVolume01(volume01);

    public void ToggleMusic()
    {
        if (musicSource != null) musicSource.mute = !musicSource.mute;
    }

    public void ToggleSFX()
    {
        if (sfxSource != null)
        {
            bool newMute = !sfxSource.mute;
            sfxSource.mute = newMute;
            if (voiceSource) voiceSource.mute = newMute;
            if (loopSfxSource) loopSfxSource.mute = newMute;
        }
    }
}
