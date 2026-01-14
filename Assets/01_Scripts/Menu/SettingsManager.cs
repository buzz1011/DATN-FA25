using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance;

    [Header("References to Tabs")]
    [SerializeField] private AudioSettingUI audioUI;
    [SerializeField] private VideoSettingUI videoUI;

    private const string PREF_MASTER = "Audio_Master";
    private const string PREF_MUSIC  = "Audio_Music";
    private const string PREF_SFX    = "Audio_SFX";

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    private void Start()
    {
        LoadSettings();
    }

    public void ApplySettings()
    {
        // --- Audio ---
        if (audioUI != null)
        {
            // Save
            PlayerPrefs.SetFloat(PREF_MASTER, audioUI.GetMasterVolume());
            PlayerPrefs.SetFloat(PREF_MUSIC,  audioUI.GetMusicVolume());
            PlayerPrefs.SetFloat(PREF_SFX,    audioUI.GetSFXVolume());
            PlayerPrefs.Save();

            // Apply runtime
            audioUI.ApplyToAudioManager();
        }

        // --- Video ---
        if (videoUI != null)
        {
            var video = videoUI.GetCurrentVideoSettings();
            PlayerPrefs.SetInt("Video_ResolutionIndex", video.resIndex);
            PlayerPrefs.SetInt("Video_Quality", video.qualityIndex);
            PlayerPrefs.SetInt("Video_FullscreenMode", (int)video.fullscreenMode);
            PlayerPrefs.SetInt("Video_VSync", video.vsyncOn ? 1 : 0);
            PlayerPrefs.Save();
        }

        Debug.Log("[Settings] All settings applied and saved.");
    }

    public void LoadSettings()
    {
        if (audioUI != null)
        {
            audioUI.LoadFromPrefs();
            audioUI.ApplyToAudioManager(); // áp dụng ngay khi vào game
        }

        if (videoUI != null)
            videoUI.LoadFromPrefs();

        Debug.Log("[Settings] All settings loaded at game start.");
    }
}
