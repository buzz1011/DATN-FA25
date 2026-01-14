using UnityEngine;

public class HelpPanelToggle : MonoBehaviour
{
    [Header("Assign your help panel here")]
    [SerializeField] private GameObject helpPanel;

    [Header("Hotkey")]
    [SerializeField] private KeyCode toggleKey = KeyCode.C;

    [Header("Optional: pause game while panel is open")]
    [SerializeField] private bool pauseGameWhenOpen = false;

    private bool isOpen;

    private void Awake()
    {
        if (helpPanel != null)
        {
            isOpen = helpPanel.activeSelf;
            helpPanel.SetActive(false);   // đảm bảo vào game là tắt
            isOpen = false;
        }
    }

    private void Update()
    {
        if (helpPanel == null) return;

        if (Input.GetKeyDown(toggleKey))
        {
            isOpen = !isOpen;
            helpPanel.SetActive(isOpen);

            if (pauseGameWhenOpen)
                Time.timeScale = isOpen ? 0f : 1f;
        }

        // Nếu bạn bật pause theo timescale, nên cho phép ESC đóng nhanh
        if (isOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            isOpen = false;
            helpPanel.SetActive(false);

            if (pauseGameWhenOpen)
                Time.timeScale = 1f;
        }
    }

    private void OnDisable()
    {
        // tránh bị kẹt timescale nếu object bị disable khi panel đang mở
        if (pauseGameWhenOpen) Time.timeScale = 1f;
    }
}
