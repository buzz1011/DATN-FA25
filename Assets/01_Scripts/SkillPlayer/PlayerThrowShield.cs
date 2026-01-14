using UnityEngine;
using UnityEngine.UI;

public class PlayerThrowShield : MonoBehaviour
{
    [Header("Shield Settings")]
    public GameObject shieldPrefab;
    public Transform throwPoint;
    
    [Tooltip("Điểm khiên bay về (Kéo GameObject ở tay/ngực vào đây)")]
    public Transform catchPoint;
    
    public float cooldown = 2f;

    [Header("UI Interface")]
    public Image shieldCooldownImage;

    private const int SHIELD_SLOT_INDEX = 2; 

    private float cooldownTimer = 0f;
    
    // --- CÁC BIẾN TRẠNG THÁI ---
    private bool hasShield = true;         // Logic: Đang giữ khiên?
    private bool isAnimationPlaying = false; // Logic: Đang múa ném?
    
    // --- BIẾN MỚI: QUẢN LÝ VẬT THỂ ---
    private GameObject activeShieldObject; // Lưu trữ cái khiên đang bay thực tế

    private Animator anim;
    private UIEquipmentManager ui;

    void Start()
    {
        anim = GetComponent<Animator>();

#if UNITY_6000_0_OR_NEWER
        ui = FindFirstObjectByType<UIEquipmentManager>();
#else
        ui = FindObjectOfType<UIEquipmentManager>();
#endif
        // Reset trạng thái ban đầu
        ResetState();
    }

    // Hàm reset mọi thứ về mặc định (dùng khi start hoặc khi có lỗi)
    void ResetState()
    {
        hasShield = true;
        isAnimationPlaying = false;
        activeShieldObject = null;
        if(anim != null) 
        {
            anim.SetBool("isHaveShield", true);
            anim.SetBool("isThrowing", false);
        }
        if (shieldCooldownImage != null) shieldCooldownImage.fillAmount = 1f;
    }

    void Update()
    {
        if (cooldownTimer > 0) cooldownTimer -= Time.deltaTime;

        // --- 1. LOGIC UI ---
        bool isUnlocked = (ui != null && ui.IsSlotUnlocked(SHIELD_SLOT_INDEX));

        if (shieldCooldownImage != null)
        {
            if (!isUnlocked)
            {
                shieldCooldownImage.fillAmount = 0f;
            }
            else
            {
                // UI chỉ đầy khi: Có khiên TRÊN TAY + Hết cooldown + Không đang ném
                if (!hasShield || activeShieldObject != null)
                {
                    shieldCooldownImage.fillAmount = 0f; // Đang bay hoặc đang ném -> Đen
                }
                else
                {
                    if (cooldownTimer > 0)
                        shieldCooldownImage.fillAmount = 1f - (cooldownTimer / cooldown);
                    else
                        shieldCooldownImage.fillAmount = 1f;
                }
            }
        }

        // --- 2. XỬ LÝ INPUT (ĐIỀU KIỆN NGẶT NGHÈO) ---
        if (Input.GetKeyDown(KeyCode.K))
        {
            if (!isUnlocked) return;

            // KIỂM TRA 4 LỚP BẢO MẬT:
            // 1. hasShield: Logic bảo là đang có khiên
            // 2. activeShieldObject == null: Thực tế không có cái khiên nào đang bay
            // 3. cooldownTimer <= 0: Hết hồi chiêu
            // 4. !isAnimationPlaying: Không được spam khi nhân vật đang múa tay
            
            if (hasShield && activeShieldObject == null && cooldownTimer <= 0 && !isAnimationPlaying)
            {
                PerformThrow();
            }
        }
    }

    void PerformThrow()
    {
        // 1. Khóa ngay lập tức
        hasShield = false; 
        isAnimationPlaying = true;

        // 2. Chạy Animation
        anim.SetBool("isThrowing", true);
        anim.SetBool("isHaveShield", false);
        AudioManager.Instance.PlaySFX("ShieldOut");
    }

    // --- SỬA QUAN TRỌNG Ở ĐÂY ---
    // Animation Event gọi hàm này
    public void ThrowShieldEvent()
    {
        // LỚP BẢO VỆ CUỐI CÙNG:
        // Nếu vì lý do gì đó (lag, lỗi animation) mà hàm này bị gọi 2 lần
        // -> Kiểm tra nếu đã có khiên rồi thì KHÔNG sinh ra nữa!
        if (activeShieldObject != null) 
        {
            return; 
        }

        if (shieldPrefab == null || throwPoint == null) return;

        // Sinh khiên và GÁN VÀO BIẾN activeShieldObject
        activeShieldObject = Instantiate(shieldPrefab, throwPoint.position, Quaternion.identity);

        var proj = activeShieldObject.GetComponent<ShieldProjectile>();
        if (proj != null)
        {
            float directionX = Mathf.Sign(transform.localScale.x); 
            Vector2 throwDir = new Vector2(directionX, 0);
            Transform targetPoint = catchPoint != null ? catchPoint : transform;
            
            proj.Initialize(transform, anim, throwDir, targetPoint, this);
        }
    }

    public void FinishThrowEvent()
    {
        isAnimationPlaying = false; 
        anim.SetBool("isThrowing", false);
    }

    // Hàm khiên gọi khi bay về
    public void OnShieldReturned()
    {
        hasShield = true;
        activeShieldObject = null; // Xóa tham chiếu vì khiên sắp bị Destroy bên script kia
        
        cooldownTimer = cooldown;   // Bắt đầu đếm ngược hồi chiêu
        
        if(anim != null) anim.SetBool("isHaveShield", true);
        
        Debug.Log("Shield đã về. Bắt đầu tính cooldown.");
    }
}