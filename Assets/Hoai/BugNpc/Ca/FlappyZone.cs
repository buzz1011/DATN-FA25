using UnityEngine;

public class FlappyZone : MonoBehaviour
{
    [Header("Cấu hình Cá")]
    [Tooltip("Kéo trực tiếp GameObject con cá (có script FishController) trong Scene vào đây")]
    public FishController targetFish; 

    [Header("Thoại khi KHÔNG CÓ CÁ (Inactive)")]
    [Tooltip("Nhập câu thoại báo lỗi")]
    [TextArea(3, 10)]
    public string[] missingFishDialogue; 

    [Header("Cấu hình Thời gian")]
    [Tooltip("Thời gian chờ giữa 2 lần hiện thoại cảnh báo (Giây)")]
    public float dialogueCooldown = 20.0f; // <-- MỚI: 20 giây

    // Biến lưu thời điểm lần cuối hiện thoại
    private float lastDialogueTime = -100f; // Gán số âm để lần đầu tiên chạm vào là hiện ngay

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Chỉ kích hoạt khi Player bước vào
        if (other.CompareTag("Player"))
        {
            CheckFishAndTrigger();
        }
    }

    void CheckFishAndTrigger()
    {
        if (targetFish != null)
        {
            // 1. TRƯỜNG HỢP CÓ CÁ (Cá đang Active) -> Bắt đầu luôn, không quan tâm cooldown
            if (targetFish.gameObject.activeInHierarchy)
            {
                Debug.Log("Phát hiện cá đang đi cùng -> Bắt đầu Mini-game!");
                
                targetFish.StartFlappyMode();

                // Tắt vùng kích hoạt
                gameObject.SetActive(false);
            }
            // 2. TRƯỜNG HỢP KHÔNG CÓ CÁ (Cá đang Inactive)
            else
            {
                // --- LOGIC MỚI: KIỂM TRA COOLDOWN ---
                // Nếu thời gian hiện tại lớn hơn (lần cuối + 20s) thì mới hiện lại
                if (Time.time >= lastDialogueTime + dialogueCooldown)
                {
                    Debug.Log("Cá đang ẩn -> Hiện thoại cảnh báo.");
                    ShowMissingDialogue();
                    
                    // Cập nhật lại thời gian vừa hiện
                    lastDialogueTime = Time.time;
                }
                else
                {
                    // Nếu chưa đủ 20s thì im lặng (tránh spam)
                    Debug.Log($"Chưa đủ 20s để nhắc lại. Còn {Mathf.Ceil(lastDialogueTime + dialogueCooldown - Time.time)}s nữa.");
                }
            }
        }
        else
        {
            Debug.LogError("LỖI: Bạn chưa kéo con Cá vào ô Target Fish trong Inspector của FlappyZone!");
        }
    }

    void ShowMissingDialogue()
    {
        if (DialogueBoxOnly.Instance != null)
        {
            if (missingFishDialogue.Length > 0)
            {
                DialogueBoxOnly.Instance.StartDialogue(missingFishDialogue);
            }
        }
        //  Hiển thị quest khi vào gameplay
        if (QuestManager.Instance != null)
            QuestManager.Instance.SetQuest("New quest!", "Tìm cách vượt qua");     
    }
    
    
}