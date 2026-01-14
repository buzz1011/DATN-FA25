using UnityEngine;
using TMPro; // Thư viện để dùng TextMeshPro

public class GateFragmentManager : MonoBehaviour
{
    public static GateFragmentManager Instance;

    [Header("Dữ Liệu")]
    public int currentFragments = 0; // Số mảnh hiện có
    public int totalFragments = 3;   // Tổng cần tìm

    [Header("Cấu hình UI")]
    public GameObject uiPanel;       // Panel chứa text (để ẩn hiện)
    public TextMeshProUGUI countText; // Text hiển thị số (VD: "1 / 3")

    private void Awake()
    {
        // Singleton pattern
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        // Lúc đầu chưa có mảnh nào thì ẩn UI đi cho gọn
        if (uiPanel != null) uiPanel.SetActive(false);
        UpdateUI();
    }

    // Hàm gọi khi nhặt được mảnh ghép
    public void AddFragment()
    {
        currentFragments++;
        
        // Giới hạn không quá tổng số (đề phòng)
        if (currentFragments > totalFragments) currentFragments = totalFragments;

        // Hiện UI lên
        if (uiPanel != null) uiPanel.SetActive(true);

        UpdateUI();
        Debug.Log("Đã nhặt mảnh ghép! Tổng: " + currentFragments);

        // nếu có 3 mảnh thì có thể mở cổng
        if (currentFragments >= totalFragments)
        {
            if (QuestManager.Instance != null)
            QuestManager.Instance.SetQuest("New quest!", "Mở cổng.");
        }
    }

    // Hàm gọi khi dùng xong (mở cổng thành công) -> Xóa đồ
    public void ConsumeFragments()
    {
        currentFragments = 0;
        UpdateUI();
        
        // Ẩn UI đi
        if (uiPanel != null) uiPanel.SetActive(false);
    }

    // Cập nhật nội dung chữ
    void UpdateUI()
    {
        if (countText != null)
        {
            // Hiển thị dạng: "Mảnh ghép: 1 / 3"
            countText.text = currentFragments + " / " + totalFragments;
        }
    }

    // Hàm để các script khác kiểm tra số lượng
    public int GetCount()
    {
        return currentFragments;
    }
}