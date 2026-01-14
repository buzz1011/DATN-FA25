using UnityEngine;
using UnityEngine.UI;

public class BossHealthBarUI : MonoBehaviour
{
    public Slider slider;
    public MonoBehaviour healthSource; 

    [Header("Visibility Rules")]
    public PlayerHealth playerHealth;    
    public BossAreaTrigger bossArea;      
    public GameObject rootUI;             

    [Header("Smooth Settings")]
    public float smoothSpeed = 6f;

    private IHealth health;

    void Start()
    {
        if (slider == null) { enabled = false; return; }
        if (rootUI == null) rootUI = slider.gameObject;

        health = healthSource as IHealth;
        
        // Setup ban đầu
        if (health != null)
        {
            slider.maxValue = health.MaxHealth;
            slider.value = health.CurrentHealth;
        }
        UpdateVisibility();
    }

    void Update()
    {
        // 1. KIỂM TRA QUAN TRỌNG: Nếu Boss đã bị hủy (null)
        // Thay vì return luôn, ta phải xử lý UI cho xong đã
        if (health == null || healthSource == null) 
        {
            // Ép thanh máu về 0 ngay lập tức
            slider.value = 0;
            
            // Nếu muốn ẩn luôn UI thì ẩn, hoặc để nó tự tắt ở UpdateVisibility
            if (rootUI != null && rootUI.activeSelf) 
            {
                // Tùy chọn: Đợi 1 chút hoặc tắt luôn. Ở đây tắt luôn cho gọn.
                rootUI.SetActive(false); 
            }
            return; 
        }

        UpdateVisibility();
        if (rootUI != null && !rootUI.activeSelf) return;

        slider.maxValue = health.MaxHealth;
        float targetValue = health.CurrentHealth;

        // 2. LOGIC LERP & SNAP (Như đã sửa trước đó)
        if (targetValue <= 0)
        {
            slider.value = 0; // Chốt chặn quan trọng
        }
        else
        {
            float newValue = Mathf.Lerp(slider.value, targetValue, Time.deltaTime * smoothSpeed);
            if (Mathf.Abs(slider.value - targetValue) < 0.01f)
            {
                newValue = targetValue;
            }
            slider.value = newValue;
        }
    }

    void UpdateVisibility()
    {
        // Kiểm tra an toàn
        if (playerHealth == null || bossArea == null) return;

        bool playerAlive = !playerHealth.isDead;
        bool inBossArea  = bossArea.IsPlayerInside;
        
        // Nếu Boss còn tồn tại và máu > 0 thì mới hiện
        // (Hoặc bạn có thể bỏ check máu > 0 nếu muốn hiện thanh máu rỗng)
        bool bossAlive = (health != null) && (healthSource != null) && (health.CurrentHealth > 0);

        bool shouldShow = playerAlive && inBossArea && bossAlive;

        if (rootUI != null && rootUI.activeSelf != shouldShow)
            rootUI.SetActive(shouldShow);
    }
}