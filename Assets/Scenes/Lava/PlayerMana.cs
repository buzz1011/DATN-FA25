using UnityEngine;
using UnityEngine.UI;

public class PlayerMana : MonoBehaviour
{
    [Header("Mana Stats")]
    public float maxMana = 20f;
    public float currentMana;

    [Header("UI Slider")]
    public Slider manaSlider;
    private float displayMana;

    [Header("FX (Hiệu ứng sáng)")]
    public Image sliderFill;
    public Color flashColor = Color.cyan;
    public float flashDuration = 0.15f;
    private Color originalColor;

    void Start()
    {
        currentMana = maxMana;
        displayMana = maxMana;

        if (manaSlider)
        {
            manaSlider.maxValue = maxMana;
            manaSlider.value = displayMana;
        }

        if (sliderFill)
            originalColor = sliderFill.color;
    }

    void Update()
    {
        // Slider chạy mượt (Lerp) theo thời gian
        if (manaSlider)
        {
            displayMana = Mathf.Lerp(displayMana, currentMana, Time.deltaTime * 5f);
            manaSlider.value = displayMana;
        }
    }

    // ==== 1. HỒI MANA (Dùng cho item hoặc hồi tự động) ====
    public void RestoreMana(float amount)
    {
        currentMana += amount;
        currentMana = Mathf.Clamp(currentMana, 0, maxMana);
        
        // Làm tròn 2 chữ số thập phân để tránh lỗi số lẻ (3.9999...)
        currentMana = Mathf.Round(currentMana * 100f) / 100f; 
        
        // Gọi hiệu ứng sáng (tự tắt sau 0.15s)
        StartGlow(true);
    }

    // ==== 2. TRỪ MANA (Đã sửa logic an toàn hơn) ====
    public bool ConsumeFloat(float amount)
    {
        // Kiểm tra xem có đủ mana không trước khi trừ
        if (currentMana >= amount)
        {
            currentMana -= amount;
            currentMana = Mathf.Clamp(currentMana, 0, maxMana);
            currentMana = Mathf.Round(currentMana * 100f) / 100f;
            return true; // Trừ thành công
        }
        
        // Không đủ mana
        return false; 
    }

    // ==== 3. RESET MANA (Dùng cho PlayerRespawn) ====
    public void ResetMana()
    {
        currentMana = maxMana;
        displayMana = maxMana; // Cập nhật hiển thị ngay lập tức
        if (manaSlider) manaSlider.value = maxMana;
        
        StopGlow(); // Tắt các hiệu ứng đang chạy dở
    }

    // ==== 4. HIỆU ỨNG SÁNG (Glow FX) ====
    
    // Thêm tham số autoTurnOff:
    // - true: Tự tắt sau 0.15s (Dùng khi nhặt mana)
    // - false: Sáng mãi cho đến khi gọi StopGlow (Dùng khi đang gồng R)
    public void StartGlow(bool autoTurnOff = true)
    {
        if (sliderFill == null) return;
        
        sliderFill.color = flashColor;
        
        // Hủy lệnh tắt cũ để tránh bị xung đột
        CancelInvoke(nameof(StopGlow));

        if (autoTurnOff)
        {
            Invoke(nameof(StopGlow), flashDuration);
        }
    }

    public void StopGlow()
    {
        if (sliderFill == null) return;
        sliderFill.color = originalColor;
    }
}