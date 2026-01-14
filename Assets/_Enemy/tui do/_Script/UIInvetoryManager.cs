using UnityEngine;
using UnityEngine.UI;

public class UIInvetoryManager : MonoBehaviour
{
    [Header("Main UI")]
    public GameObject mainUIContainer;

    [Header("Gameplay UI (Kéo các UI cần ẩn vào đây)")]
    public GameObject[] gameplayUIElements;

    [Header("Tab Navigation")]
    public Button[] tabButtons;     // Danh sách nút bấm
    public GameObject[] tabPanels;  // Danh sách nội dung (Panel)
    public GameObject[] iconButton; // Danh sách icon nổi bật (nếu có)
    
    private int currentIndex = 0;

    [Header("Tab Scaling Effect")]
    public float selectedScale = 1.1f;
    private float defaultScale = 1.0f;
    public float scaleSpeed = 10f;
    
    // Biến tham chiếu script di chuyển
    private Movement playerMovement;

    void Start()
    {
        // 1. Tắt UI Inventory khi bắt đầu game
        if (mainUIContainer != null)
        {
            mainUIContainer.SetActive(false);
        }

        // Đảm bảo game chạy bình thường khi bắt đầu (đề phòng bị pause từ scene trước)
        Time.timeScale = 1f;

        // 2. Cập nhật trạng thái Tab ban đầu
        UpdateTabSelection();

        // 3. Đặt kích thước ban đầu cho các nút
        if (tabButtons != null)
        {
            for (int i = 0; i < tabButtons.Length; i++)
            {
                if (tabButtons[i] == null) continue;

                Vector3 initialScale = (i == currentIndex)
                    ? Vector3.one * selectedScale
                    : Vector3.one * defaultScale;
                tabButtons[i].transform.localScale = initialScale;
            }
        }
    }

    void Update()
    {
        // --- PHÍM Q: BẬT/TẮT TÚI ĐỒ ---
        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (mainUIContainer == null) return;

            // Đảo trạng thái Inventory
            mainUIContainer.SetActive(!mainUIContainer.activeSelf);
            bool isOpened = mainUIContainer.activeSelf; 

            // --- [THÊM MỚI] XỬ LÝ DỪNG GAME ---
            if (isOpened)
            {
                Time.timeScale = 0f; // Dừng game hoàn toàn
            }
            else
            {
                Time.timeScale = 1f; // Game chạy tiếp
            }
            // ----------------------------------

            // Ẩn/Hiện các UI gameplay (Máu, Nút bấm...)
            ToggleGameplayUI(!isOpened);

            // Tìm và khóa/mở khóa nhân vật (Vẫn giữ để đảm bảo không nhận input di chuyển)
            if (playerMovement == null) playerMovement = FindAnyObjectByType<Movement>();
            
            if (playerMovement != null) 
            {
                playerMovement.enabled = !isOpened; 
            }
        }

        // --- KHI UI ĐANG MỞ ---
        if (mainUIContainer != null && mainUIContainer.activeSelf)
        {
            // Phím TAB: Chuyển đổi qua lại các Tab
            if (Input.GetKeyDown(KeyCode.Tab))
            {
                if (tabButtons != null && tabButtons.Length > 0)
                {
                    currentIndex = (currentIndex + 1) % tabButtons.Length;
                    UpdateTabSelection();
                }
            }
            
            // Hiệu ứng phóng to/thu nhỏ tab
            UpdateTabScaling();
        }
    }

    void ToggleGameplayUI(bool isActive)
    {
        if (gameplayUIElements != null)
        {
            foreach (GameObject uiElement in gameplayUIElements)
            {
                if (uiElement != null) uiElement.SetActive(isActive);
            }
        }
    }

    void UpdateTabSelection()
    {
        if (tabButtons == null) return;

        for (int i = 0; i < tabButtons.Length; i++)
        {
            if (tabButtons[i] == null) continue;

            bool isSelected = (i == currentIndex);

            if (tabPanels != null && i < tabPanels.Length && tabPanels[i] != null)
            {
                tabPanels[i].SetActive(isSelected);
            }

            if (iconButton != null && i < iconButton.Length && iconButton[i] != null)
            {
                iconButton[i].SetActive(isSelected);
            }
        }
    }

    void UpdateTabScaling()
    {
        if (tabButtons == null) return;

        for (int i = 0; i < tabButtons.Length; i++)
        {
            if (tabButtons[i] == null) continue;

            Vector3 targetScale = (i == currentIndex)
                ? Vector3.one * selectedScale
                : Vector3.one * defaultScale;

            // [QUAN TRỌNG] Đổi Time.deltaTime -> Time.unscaledDeltaTime
            // Để hiệu ứng vẫn chạy mượt khi game bị pause (Time.timeScale = 0)
            tabButtons[i].transform.localScale = Vector3.Lerp(
                tabButtons[i].transform.localScale,
                targetScale,
                Time.unscaledDeltaTime * scaleSpeed
            );
        }
    }
}   