// File: EnergyResource.cs
//
// Lưu trữ và quản lý nguồn năng lượng Soul của người chơi.
// Đây là lớp lõi (core data), không điều khiển UI hay hiệu ứng trực tiếp.
//
// Tính năng chính:
// - Lưu giá trị Soul hiện tại và tối đa
// - Kiểm tra có đủ Soul để chi tiêu không (CanAfford)
// - Chi Soul (Spend) và hồi Soul (Gain)
// - Thay đổi giá trị maxEnergy (SetMax)
//
// Kết nối với các hệ thống khác:
// - PlayerAttack / HealthSystem: gọi Gain khi đánh trúng hoặc hạ kẻ địch
// - FocusHealOneHeart: gọi CanAfford + Spend để hồi máu
// - EnergyUI: đăng ký sự kiện OnEnergyChanged để cập nhật UI hiển thị Soul Liquid
//
// Mở rộng trong tương lai:
// - Lưu trữ linh hồn tối đa theo từng trạng thái nâng cấp
// - Tự động hồi Soul theo thời gian nếu nâng cấp
// - Sự kiện OnEnergyInsufficient để cảnh báo UI

using UnityEngine;
using System;

[DisallowMultipleComponent]
public class EnergyResource : MonoBehaviour
{
    // -----------------------------
    // Thiết lập năng lượng Soul
    // -----------------------------
    
    [Header("Energy Settings")]
    public int maxEnergy = 99;        
    // Số lượng Soul tối đa. Có thể thay đổi khi nâng cấp sức mạnh.

    public int currentEnergy = 33;    
    // Số Soul đang có. Bắt đầu game có thể không đầy.

    // -----------------------------
    // Event API
    // -----------------------------
    
    // Sự kiện UI lắng nghe → cập nhật Soul Liquid Fill và hiệu ứng
    public event Action<int, int> OnEnergyChanged;
    // Tham số: (current, max)
    

    // -----------------------------
    // Phương thức kiểm tra & xử lý
    // -----------------------------

    // Trả về true nếu đủ Soul để sử dụng skill/Focus
    public bool CanAfford(int cost) => cost <= 0 || currentEnergy >= cost;

    // Giảm Soul nếu đủ. UI sẽ được cập nhật qua event.
    public bool Spend(int cost)
    {
        if (cost <= 0) return true;
        if (currentEnergy < cost) return false;

        currentEnergy -= cost;
        OnEnergyChanged?.Invoke(currentEnergy, maxEnergy);
        return true;
    }

    // Tăng Soul (khi đánh trúng hoặc hạ mục tiêu).
    public void Gain(int amount)
    {
        if (amount <= 0) return;

        // Không vượt quá maxEnergy
        currentEnergy = Mathf.Min(currentEnergy + amount, maxEnergy);

        OnEnergyChanged?.Invoke(currentEnergy, maxEnergy);
    }

    // Điều chỉnh chỉ số tối đa
    // Dùng khi nâng cấp khả năng chứa Soul
    public void SetMax(int newMax, bool fill = false)
    {
        newMax = Mathf.Max(1, newMax);
        maxEnergy = newMax;

        // Nếu fill=true → hồi đầy Soul sau khi tăng max
        currentEnergy = Mathf.Clamp(fill ? maxEnergy : currentEnergy, 0, maxEnergy);

        OnEnergyChanged?.Invoke(currentEnergy, maxEnergy);
    }
}
