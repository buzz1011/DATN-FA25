using UnityEngine;
using UnityEngine.UI;

public class AudioSettingUI : MonoBehaviour
{
    [Header("Sliders (0..1)")]
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("Behavior")]
    [SerializeField] private bool applyLiveWhileDragging = true;
    [SerializeField] private bool saveWhileDragging = false;

    private const string PREF_MASTER = "Audio_Master";
    private const string PREF_MUSIC  = "Audio_Music";
    private const string PREF_SFX    = "Audio_SFX";

    private void Awake()
    {
        SetupSlider(masterSlider);
        SetupSlider(musicSlider);
        SetupSlider(sfxSlider);
    }

    private void Start()
    {
        LoadFromPrefs(); // set slider theo prefs trước

        // Apply runtime ngay sau khi load (nếu muốn)
        if (applyLiveWhileDragging)
            ApplyToAudioManager();

        // Listeners
        if (masterSlider != null) masterSlider.onValueChanged.AddListener(_ => OnSliderChanged());
        if (musicSlider  != null) musicSlider.onValueChanged.AddListener(_ => OnSliderChanged());
        if (sfxSlider    != null) sfxSlider.onValueChanged.AddListener(_ => OnSliderChanged());
    }

    private void OnSliderChanged()
    {
        if (applyLiveWhileDragging)
            ApplyToAudioManager();

        if (saveWhileDragging)
            SaveToPrefs();
    }

    private void SetupSlider(Slider s)
    {
        if (s == null) return;
        s.minValue = 0f;
        s.maxValue = 1f;
        s.wholeNumbers = false;
    }

    // ===== Public API cho SettingsManager =====
    public float GetMasterVolume() => masterSlider != null ? masterSlider.value : 1f;
    public float GetMusicVolume()  => musicSlider  != null ? musicSlider.value  : 1f;
    public float GetSFXVolume()    => sfxSlider    != null ? sfxSlider.value    : 1f;

    public void LoadFromPrefs()
    {
        if (masterSlider != null) masterSlider.value = PlayerPrefs.GetFloat(PREF_MASTER, 1f);
        if (musicSlider  != null) musicSlider.value  = PlayerPrefs.GetFloat(PREF_MUSIC,  1f);
        if (sfxSlider    != null) sfxSlider.value    = PlayerPrefs.GetFloat(PREF_SFX,    1f);
    }

    public void SaveToPrefs()
    {
        PlayerPrefs.SetFloat(PREF_MASTER, GetMasterVolume());
        PlayerPrefs.SetFloat(PREF_MUSIC,  GetMusicVolume());
        PlayerPrefs.SetFloat(PREF_SFX,    GetSFXVolume());
        PlayerPrefs.Save();
    }

    public void ApplyToAudioManager()
    {
        if (AudioManager.Instance == null) return;

        AudioManager.Instance.SetMasterVolume01(GetMasterVolume());
        AudioManager.Instance.SetMusicVolume01(GetMusicVolume());
        AudioManager.Instance.SetSFXVolume01(GetSFXVolume());
    }
}
