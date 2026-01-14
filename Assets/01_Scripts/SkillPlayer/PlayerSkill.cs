using UnityEngine;
using UnityEngine.UI; // [BẮT BUỘC] Thêm thư viện UI

public class PlayerSkill : MonoBehaviour
{
    [Header("Skill Settings")]
    public GameObject projectilePrefab;
    public Transform firePoint;

    [Header("Cost & Cooldown")]
    public float manaCost = 5f;
    public float cooldownTime = 2f;
    private float nextFireTime = 0f;

    [Header("References")]
    public PlayerMana playerMana;
    private Animator anim;
    private UIEquipmentManager ui;

    [Header("UI Interface")]
    [Tooltip("Kéo Image (Filled/Radial 360) vào đây")]
    public Image skillCooldownImage; 

    void Start()
    {
        anim = GetComponent<Animator>();
        if (playerMana == null) playerMana = GetComponent<PlayerMana>();
        
        // Tìm UI manager (Lưu ý: Unity 6 dùng FindFirstObjectByType, bản cũ dùng FindObjectOfType)
#if UNITY_6000_0_OR_NEWER
        ui = FindFirstObjectByType<UIEquipmentManager>();
#else
        ui = FindObjectOfType<UIEquipmentManager>();
#endif

        // Mặc định lúc đầu cho nó đầy (nếu chưa check khóa)
        if (skillCooldownImage != null) skillCooldownImage.fillAmount = 1f;
    }

    void Update()
    {
        // 1. Kiểm tra trạng thái Mở khóa
        bool isUnlocked = false;
        if (ui != null) 
        {
            isUnlocked = ui.IsSlotUnlocked(4);
        }
        else 
        {
            // Nếu không tìm thấy UI manager, tạm coi như đã mở (để test) hoặc chưa mở tùy bạn
            isUnlocked = true; 
        }

        // 2. Xử lý hiển thị UI Cooldown
        if (skillCooldownImage != null)
        {
            if (!isUnlocked)
            {
                // [CHƯA MỞ KHÓA] -> Hình rỗng (0) hoặc màu xám tùy ý
                skillCooldownImage.fillAmount = 0f; 
            }
            else
            {
                // [ĐÃ MỞ KHÓA] -> Tính toán Cooldown
                // Nếu thời gian hiện tại < thời gian được bắn tiếp theo => Đang hồi
                if (Time.time < nextFireTime)
                {
                    float timeRemaining = nextFireTime - Time.time;
                    // Công thức "Nạp đầy dần": 1 - (Thời gian còn lại / Tổng thời gian)
                    skillCooldownImage.fillAmount = 1f - (timeRemaining / cooldownTime);
                }
                else
                {
                    // Đã hồi xong -> Luôn đầy
                    skillCooldownImage.fillAmount = 1f;
                }
            }
        }

        // 3. Xử lý bấm nút (Chỉ cho bấm khi đã Mở khóa)
        if (Input.GetKeyDown(KeyCode.I))
        {
            if (!isUnlocked)
            {
                Debug.Log("⚠ Skill Projectile chưa được mở khóa!");
                return;
            }

            if (Time.time < nextFireTime) return;
            if (playerMana != null && playerMana.currentMana < manaCost) return;

            // Thực hiện bắn
            FireSkill();
        }
    }

    void FireSkill()
    {
        playerMana.ConsumeFloat(manaCost);
        
        // Đặt mốc thời gian được bắn lần tới
        nextFireTime = Time.time + cooldownTime;

        // Reset UI về 0 ngay lập tức để bắt đầu chạy lại
        if (skillCooldownImage != null) skillCooldownImage.fillAmount = 0f;

        anim.SetTrigger("AttackSkill");
        AudioManager.Instance.PlaySFX("DiveStart");
    }

    // Animation Event gọi cái này
    public void SpawnProjectile()
    {
        if (projectilePrefab == null || firePoint == null) return;
        Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
    }
}