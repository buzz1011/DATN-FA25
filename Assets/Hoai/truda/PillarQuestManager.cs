using UnityEngine;
using TMPro;

public class PillarQuestManager : MonoBehaviour
{
    public static PillarQuestManager Instance;

    [Header("Kho đồ nhiệm vụ Trụ Đá")]
    public int pillarStonesCollected = 0; 

    [Header("UI Hiển thị")]
    [Tooltip("Kéo cái GameObject UI (Panel hoặc Text) cần ẩn hiện vào đây")]
    public GameObject stoneUIContainer; // <--- MỚI: Biến này để bật/tắt
    
    public TextMeshProUGUI stoneCountText; 
    public string textPrefix = ""; 

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        // Gọi ngay lúc đầu để ẩn UI đi nếu chưa có đá
        UpdateUI();
    }

    public void CollectStone()
    {
        pillarStonesCollected++;
        UpdateUI(); // Cập nhật số và Hiện UI
    }

    public bool TryUseStone()
    {
        if (pillarStonesCollected > 0)
        {
            pillarStonesCollected--;
            UpdateUI(); // Cập nhật số và (có thể) Ẩn UI nếu về 0
            return true;
        }
        return false;
    }

    private void UpdateUI()
    {
        // 1. Cập nhật nội dung chữ
        if (stoneCountText != null)
        {
            stoneCountText.text = textPrefix + pillarStonesCollected.ToString();
        }

        // 2. LOGIC ẨN/HIỆN: Có đá thì hiện, hết đá thì tắt
        if (stoneUIContainer != null)
        {
            if (pillarStonesCollected > 0)
            {
                stoneUIContainer.SetActive(true); // Có đá -> Hiện
            }
            else
            {
                stoneUIContainer.SetActive(false); // Hết đá -> Ẩn
            }
        }
    }
}