using UnityEngine;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public class PauseManager : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("Kéo GameObject 'Popup' vào đây")]
    [SerializeField] private GameObject pausePanel;

    [Tooltip("Kéo GameObject 'Popup (1)' vào đây")]
    [SerializeField] private GameObject settingsPanel;      
    
    [Tooltip("Script quản lý thanh trượt âm thanh (nếu có)")]
    [SerializeField] private AudioSettingUI audioSettingUI; 

    [Header("Input")]
    [SerializeField] private KeyCode[] toggleKeys = new KeyCode[] { KeyCode.Escape, KeyCode.P };

    [Header("Settings")]
    [SerializeField] private bool pauseAudio = false;
    [SerializeField] private string menuSceneName = "Menu";
    [SerializeField] private bool outToMenuInsteadOfQuit = true;

    public bool IsPaused { get; private set; }
    private float _prevTimeScale = 1f;

    void Start()
    {
        // Đảm bảo khi bắt đầu game thì tắt hết UI pause
        IsPaused = false;
        Time.timeScale = 1f;

        if (pausePanel) pausePanel.SetActive(false);
        if (settingsPanel) settingsPanel.SetActive(false);
    }

    void Update()
    {
        if (PressedAny(toggleKeys))
            TogglePause();
    }

    private bool PressedAny(KeyCode[] keys)
    {
        if (keys == null) return false;
        for (int i = 0; i < keys.Length; i++)
            if (Input.GetKeyDown(keys[i])) return true;
        return false;
    }

    public void TogglePause()
    {
        if (IsPaused) Resume();
        else Pause();
    }

    public void Pause()
    {
        AudioManager.Instance.PlaySFX("ButtonClick");
        if (IsPaused) return;

        IsPaused = true;
        _prevTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        // Chỉ hiện Menu chính, đảm bảo Settings đang tắt
        if (pausePanel) pausePanel.SetActive(true);
        if (settingsPanel) settingsPanel.SetActive(false);

        if (pauseAudio) AudioListener.pause = true;
    }

    public void Resume()
    {
        AudioManager.Instance.PlaySFX("ButtonClick");
        
        if (!IsPaused) return;

        IsPaused = false;
        Time.timeScale = (_prevTimeScale <= 0f) ? 1f : _prevTimeScale;

        // Tắt hết
        if (settingsPanel) settingsPanel.SetActive(false);
        if (pausePanel) pausePanel.SetActive(false);

        if (pauseAudio) AudioListener.pause = false;
    }

    // ======================
    // UI BUTTON FUNCTIONS (Gán vào nút bấm)
    // ======================

    public void UI_Resume()
    {
        Resume();
    }

    // Nút "Setting" ở Popup chính
    public void UI_OpenSettings()
    {
        AudioManager.Instance.PlaySFX("ButtonClick");
        // Tắt menu chính đi cho đỡ vướng
        if (pausePanel) pausePanel.SetActive(false);
        // Bật menu settings lên
        if (settingsPanel) settingsPanel.SetActive(true);

        // Load âm lượng nếu cần
        if (audioSettingUI != null)
        {
            audioSettingUI.LoadFromPrefs();
            audioSettingUI.ApplyToAudioManager();
        }
    }

    // Nút "Thoát" (Back) ở trong Popup (1) Settings
    public void UI_CloseSettings()
    {
        AudioManager.Instance.PlaySFX("ButtonClick");
        // Tắt menu settings
        if (settingsPanel) settingsPanel.SetActive(false);
        // Bật lại menu chính
        if (pausePanel) pausePanel.SetActive(true);
    }

    public void UI_Restart()
    {
        AudioManager.Instance.PlaySFX("ButtonClick");
        IsPaused = false;
        Time.timeScale = 1f;
        if (pauseAudio) AudioListener.pause = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void UI_Out()
    {
        AudioManager.Instance.PlaySFX("ButtonClick");
        IsPaused = false;
        Time.timeScale = 1f;
        if (pauseAudio) AudioListener.pause = false;

        if (outToMenuInsteadOfQuit)
            SceneManager.LoadScene(menuSceneName);
        else
        {
            Application.Quit();
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #endif
        }
    }
}