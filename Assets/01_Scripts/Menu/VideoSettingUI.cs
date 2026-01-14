using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using TMPro;

public class VideoSettingUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Dropdown resolutionDropdown;
    [SerializeField] private TMP_Dropdown qualityDropdown;
    [SerializeField] private TMP_Dropdown fullscreenDropdown;
    [SerializeField] private Toggle vsyncToggle;

    private Resolution[] availableResolutions;
    private int currentResolutionIndex = 0;

    private void Start()
    {
        SetupResolutions();
        SetupQualityOptions();
        SetupFullscreenDropdown();
        SetupVSyncToggle();
    }

    private void SetupResolutions()
    {
        availableResolutions = Screen.resolutions
            .Where(r => r.refreshRateRatio.value >= 59)
            .ToArray();

        resolutionDropdown.ClearOptions();

        var options = availableResolutions
            .Select(r => $"{r.width} x {r.height}")
            .Distinct()
            .ToList();

        resolutionDropdown.AddOptions(options);

        for (int i = 0; i < availableResolutions.Length; i++)
        {
            if (availableResolutions[i].width == Screen.currentResolution.width &&
                availableResolutions[i].height == Screen.currentResolution.height)
            {
                currentResolutionIndex = i;
                break;
            }
        }

        resolutionDropdown.value = currentResolutionIndex;
        resolutionDropdown.RefreshShownValue();

        resolutionDropdown.onValueChanged.AddListener(OnResolutionChanged);
    }

    private void SetupQualityOptions()
    {
        qualityDropdown.ClearOptions();
        qualityDropdown.AddOptions(QualitySettings.names.ToList());
        qualityDropdown.value = QualitySettings.GetQualityLevel();
        qualityDropdown.RefreshShownValue();

        qualityDropdown.onValueChanged.AddListener(OnQualityChanged);
    }

    private void SetupFullscreenDropdown()
    {
        fullscreenDropdown.ClearOptions();
        fullscreenDropdown.AddOptions(new System.Collections.Generic.List<string>
        {
            "Fullscreen",
            "Borderless Window",
            "Windowed"
        });

        int modeIndex = 0;
        switch (Screen.fullScreenMode)
        {
            case FullScreenMode.ExclusiveFullScreen: modeIndex = 0; break;
            case FullScreenMode.FullScreenWindow: modeIndex = 1; break;
            case FullScreenMode.Windowed: modeIndex = 2; break;
        }

        fullscreenDropdown.value = modeIndex;
        fullscreenDropdown.RefreshShownValue();

        fullscreenDropdown.onValueChanged.AddListener(OnFullscreenModeChanged);
    }

    private void SetupVSyncToggle()
    {
        vsyncToggle.isOn = QualitySettings.vSyncCount > 0;
        vsyncToggle.onValueChanged.AddListener(OnVSyncChanged);
    }

    private void OnResolutionChanged(int index)
    {
        Resolution res = availableResolutions[index];
        Screen.SetResolution(res.width, res.height, Screen.fullScreenMode);
        Debug.Log($"[Video] Resolution set to: {res.width} x {res.height}");
    }

    private void OnQualityChanged(int index)
    {
        QualitySettings.SetQualityLevel(index);
        Debug.Log($"[Video] Quality set to: {QualitySettings.names[index]}");
    }

    private void OnFullscreenModeChanged(int index)
    {
        FullScreenMode mode = FullScreenMode.Windowed;
        switch (index)
        {
            case 0: mode = FullScreenMode.ExclusiveFullScreen; break;
            case 1: mode = FullScreenMode.FullScreenWindow; break;
            case 2: mode = FullScreenMode.Windowed; break;
        }

        Screen.fullScreenMode = mode;
        Debug.Log($"[Video] Fullscreen Mode: {mode}");
    }

    private void OnVSyncChanged(bool enabled)
    {
        QualitySettings.vSyncCount = enabled ? 1 : 0;
        Debug.Log($"[Video] VSync: {enabled}");
    }
    public (int resIndex, int qualityIndex, FullScreenMode fullscreenMode, bool vsyncOn) GetCurrentVideoSettings()
    {
        return (
            resolutionDropdown.value,
            qualityDropdown.value,
            Screen.fullScreenMode,
            QualitySettings.vSyncCount > 0
        );
    }

    public void LoadFromPrefs()
    {
        // resolution
        int resIndex = PlayerPrefs.GetInt("Video_ResolutionIndex", 0);
        resolutionDropdown.value = resIndex;
        resolutionDropdown.onValueChanged.Invoke(resIndex);

        // quality
        int qualityIndex = PlayerPrefs.GetInt("Video_Quality", 2);
        qualityDropdown.value = qualityIndex;
        qualityDropdown.onValueChanged.Invoke(qualityIndex);

        // fullscreen
        FullScreenMode mode = (FullScreenMode)PlayerPrefs.GetInt("Video_FullscreenMode", (int)FullScreenMode.FullScreenWindow);
        Screen.fullScreenMode = mode;
        fullscreenDropdown.value = (mode == FullScreenMode.ExclusiveFullScreen ? 0 : mode == FullScreenMode.FullScreenWindow ? 1 : 2);
        fullscreenDropdown.RefreshShownValue();

        // vsync
        bool vsyncOn = PlayerPrefs.GetInt("Video_VSync", 1) == 1;
        QualitySettings.vSyncCount = vsyncOn ? 1 : 0;
        vsyncToggle.isOn = vsyncOn;
    }

}
