using System.Collections;
using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    // ==========================================
    // CÁC ENUM CẤU HÌNH (GIỮ NGUYÊN)
    // ==========================================
    public enum PickupType
    {
        SkillUnlock,
        Currency
    }

    public enum PickupMode
    {
        PressKey,     // Phải nhấn phím E mới ăn
        AutoMagnet    // Đụng là tự hút
    }

    // ==========================================
    // CẤU HÌNH TRONG INSPECTOR
    // ==========================================
    [Header("Cài đặt Loại vật phẩm")]
    public PickupType type;

    [Header("Cài đặt Cách nhặt")]
    public PickupMode pickupMode = PickupMode.AutoMagnet;
    public KeyCode pickupKey = KeyCode.E;

    [Header("Cài đặt Bay về UI (Hiệu ứng mới)")]
    [Tooltip("Tag của UI đích trên Canvas (VD: CoinIcon)")]
    public string targetUITag = "CoinIcon"; 

    [Tooltip("Thời gian bay (giây). Số càng nhỏ bay càng lẹ/dứt khoát.")]
    public float flyDuration = 0.6f; 

    [Tooltip("Độ cong của đường bay. 0 là thẳng tuột, >0 là vòng cung.")]
    public float arcHeight = 2.5f; 

    [Tooltip("Kích thước vật phẩm khi chui vào UI (nhỏ dần lại).")]
    public float targetScale = 0.3f; 

    [Header("Prompt (Hiện nút E)")]
    public GameObject pressKeyPrompt; // Kéo object icon E vào đây

    [Header("Giá trị Phần thưởng")]
    // 1. Nếu là Skill
    public int slotIndexToUnlock;
    // 2. Nếu là Tiền
    public int amountToAdd = 100;

    [Header("Hiệu ứng Nổ khi ăn xong")]
    public GameObject pickupEffect;

    // ==========================================
    // BIẾN NỘI BỘ
    // ==========================================
    private bool isCollected = false;
    private bool playerInRange = false;
    private Transform playerTf;

    // ==========================================
    // CÁC HÀM UNITY CƠ BẢN
    // ==========================================
    private void OnEnable()
    {
        // Reset trạng thái khi dùng Object Pooling
        isCollected = false;
        playerInRange = false;
        playerTf = null;

        if (pressKeyPrompt != null) pressKeyPrompt.SetActive(false);
    }

    private void Update()
    {
        if (isCollected) return;

        // Xử lý nhặt bằng phím bấm
        if (pickupMode == PickupMode.PressKey)
        {
            if (playerInRange && playerTf != null && Input.GetKeyDown(pickupKey))
            {
                Collect();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCollected) return;
        if (!other.CompareTag("Player")) return;

        if (pickupMode == PickupMode.AutoMagnet)
        {
            // Nếu là chế độ tự hút -> Ăn luôn
            Collect();
        }
        else
        {
            // Nếu là chế độ bấm phím -> Hiện nút E
            playerTf = other.transform;
            playerInRange = true;
            if (pressKeyPrompt != null) pressKeyPrompt.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (pickupMode == PickupMode.PressKey)
        {
            playerTf = null;
            playerInRange = false;
            if (pressKeyPrompt != null) pressKeyPrompt.SetActive(false);
        }
    }

    // ==========================================
    // LOGIC THU THẬP & BAY (CORE)
    // ==========================================
    private void Collect()
    {
        if (isCollected) return;
        isCollected = true;

        // Ẩn nút E ngay lập tức
        if (pressKeyPrompt != null) pressKeyPrompt.SetActive(false);

        // --- BƯỚC 1: TẮT VẬT LÝ ---
        // Để item ngừng rơi, ngừng nảy, nằm im để chuẩn bị bay
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.simulated = false; // Tắt va chạm vật lý
            rb.bodyType = RigidbodyType2D.Kinematic; // Tắt trọng lực
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        // --- BƯỚC 2: BẮT ĐẦU BAY VỀ UI ---
        StartCoroutine(FlyToUITargetJuicy());
    }

    IEnumerator FlyToUITargetJuicy()
    {
        // Tìm UI đích trên màn hình (dựa vào Tag)
        GameObject uiObj = GameObject.FindGameObjectWithTag(targetUITag);
        
        //  SỬA LỖI: Cache Camera lại để check null
        Camera mainCam = Camera.main; 
        
        Vector3 startPos = transform.position;
        Vector3 startScale = transform.localScale;
        
        // Tạo điểm uốn cong ngẫu nhiên để đường bay trông tự nhiên hơn
        Vector3 randomArc = new Vector3(Random.Range(-0.5f, 0.5f), arcHeight, 0); 

        float timer = 0f;

        while (timer < flyDuration)
        {
            timer += Time.deltaTime;
            float t = timer / flyDuration; // t chạy từ 0 đến 1

            // 1. TẠO GIA TỐC (EASE-IN CUBIC)
            float easeT = t * t * t; 

            // 2. TÍNH VỊ TRÍ ĐÍCH
            Vector3 targetPos;
            
            //  SỬA LỖI: Kiểm tra cả uiObj VÀ mainCam
            // Nếu Camera.main bị null (do scene ko có cam tag MainCamera) thì sẽ không crash
            if (uiObj != null && mainCam != null)
            {
                targetPos = mainCam.ScreenToWorldPoint(uiObj.transform.position);
                targetPos.z = 0f; // Đưa về mặt phẳng 2D
            }
            else
            {
                // Nếu không tìm thấy UI hoặc Camera lỗi -> bay thẳng lên trời
                targetPos = startPos + Vector3.up * 10f;
            }

            // 3. TÍNH TOÁN ĐƯỜNG CONG BÉZIER (Quadratic)
            Vector3 controlPoint = startPos + (targetPos - startPos) / 2 + randomArc;

            Vector3 m1 = Vector3.Lerp(startPos, controlPoint, easeT);
            Vector3 m2 = Vector3.Lerp(controlPoint, targetPos, easeT);
            transform.position = Vector3.Lerp(m1, m2, easeT);

            // 4. THU NHỎ DẦN
            transform.localScale = Vector3.Lerp(startScale, startScale * targetScale, easeT);

            yield return null;
        }

        // --- BƯỚC 3: KẾT THÚC ---
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySFX("ItemPickup");

        GiveReward();
    }

    // ==========================================
    // LOGIC TRAO THƯỞNG (GIỮ NGUYÊN)
    // ==========================================
    void GiveReward()
    {
        // 1) ƯU TIÊN: mở khóa/cộng tiền qua UIEquipmentManager
        UIEquipmentManager uiManager =
            FindFirstObjectByType<UIEquipmentManager>(FindObjectsInactive.Include);

        bool didApply = false;

        if (uiManager != null)
        {
            if (type == PickupType.SkillUnlock)
            {
                uiManager.UnlockSlotByIndex(slotIndexToUnlock);
                didApply = true;
            }
            else if (type == PickupType.Currency)
            {
                uiManager.AddCurrency(amountToAdd);
                didApply = true;
            }
            GlobalGameManager.Instance.SaveGame();
    
        }

        // 2) DỰ PHÒNG: Ghi thẳng vào save data nếu không tìm thấy UI
        if (!didApply && GlobalGameManager.Instance != null)
        {
            var data = GlobalGameManager.Instance.dataToSave;

            if (type == PickupType.SkillUnlock)
            {
                if (data.slotsUnlocked == null) data.slotsUnlocked = new System.Collections.Generic.List<bool>();
                while (data.slotsUnlocked.Count <= slotIndexToUnlock) data.slotsUnlocked.Add(false);

                data.slotsUnlocked[slotIndexToUnlock] = true;
            }
            else if (type == PickupType.Currency)
            {
                data.currentCoin += amountToAdd;
            }
        }

        // 3) Effect nổ tung tóe (nếu có)
        if (pickupEffect != null)
            Instantiate(pickupEffect, transform.position, Quaternion.identity);

        // 4) Lưu game ngay lập tức
        if (GlobalGameManager.Instance != null)
            GlobalGameManager.Instance.SaveGame();

        // 5) Hủy vật phẩm
        Destroy(gameObject, 0f);
    }
}