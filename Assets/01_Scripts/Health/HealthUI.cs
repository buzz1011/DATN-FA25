// File: HealthUI.cs
// Script này quản lý UI hiển thị số lượng tim (màu hoặc vỡ)
// Gắn lên một GameObject trong Canvas (UI).
//
// Chức năng chính:
// - Theo dõi sự kiện thay đổi máu từ HealthSystem
// - Xây dựng lại UI tim mỗi khi Max HP thay đổi
// - Đổi sprite tim đầy hoặc tim vỡ theo lượng máu hiện tại
//
// Kết nối với:
// - HealthSystem (các event OnHealthChanged & OnMaxHealthChanged)
// - Prefab của tim (Image UI) để sinh ra đủ số lượng tim
// - Container chứa tim (HorizontalLayoutGroup/GridLayoutGroup khuyến nghị)
//
// Có thể mở rộng thêm:
// - Animation nhấp nháy tim khi bị trừ máu
// - Hiệu ứng phóng to thu nhỏ tim mới hồi lại
// - Thay sprite theo cấp độ nâng cấp tim

using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class HealthUI : MonoBehaviour
{
    [Header("References")]
    public HealthSystem health;        // Script quản lý HP của Player
    public Image heartPrefab;          // Prefab UI Image đại diện một trái tim
    public Transform heartContainer;   // Transform dùng để chứa các tim được tạo

    [Header("Heart Sprites")]
    public Sprite fullHeartSprite;     // Hình tim đầy
    public Sprite brokenHeartSprite;   // Hình tim bị vỡ (mất HP)

    private Image[] hearts;            // Danh sách các tim đang hiển thị

    void Start()
    {
        // Nếu chưa gán trong Inspector, hệ thống sẽ tự tìm Player có HealthSystem
        if (!health)
            health = FindObjectOfType<HealthSystem>();

        if (health == null)
        {
            Debug.LogError("HealthUI: Không tìm thấy HealthSystem trong scene. UI không thể cập nhật.");
            return;
        }

        // Đăng ký sự kiện thay đổi HP và Max HP để cập nhật UI theo thời gian thực
        health.OnHealthChanged += UpdateHearts;
        health.OnMaxHealthChanged += RebuildHearts;

        // Khởi tạo UI tim theo thông số hiện tại đầu game
        RebuildHearts(health.currentHearts, health.maxHearts);
    }

    void OnDestroy()
    {
        // Hủy đăng ký sự kiện để tránh lỗi rò rỉ tham chiếu khi object bị destroy
        if (health != null)
        {
            health.OnHealthChanged -= UpdateHearts;
            health.OnMaxHealthChanged -= RebuildHearts;
        }
    }

    // Xây lại UI tim (dùng khi Max HP thay đổi hoặc lần khởi tạo đầu tiên)
    void RebuildHearts(int current, int max)
    {
        // Xóa các tim cũ nếu tồn tại
        if (hearts != null)
        {
            foreach (var h in hearts)
                if (h) Destroy(h.gameObject);
        }

        // Tạo mảng mới chứa Image tim
        hearts = new Image[max];

        // Sinh ra đúng số lượng tim theo max HP
        for (int i = 0; i < max; i++)
        {
            hearts[i] = Instantiate(heartPrefab, heartContainer);
            hearts[i].sprite = fullHeartSprite; // Mặc định hiển thị tim đầy
        }

        // Cập nhật trạng thái đúng với lượng máu hiện tại
        UpdateHearts(current, max);
    }

    // Cập nhật toàn bộ tim theo số lượng HP còn lại
    void UpdateHearts(int current, int max)
    {
        if (hearts == null) return;

        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < current)
                hearts[i].sprite = fullHeartSprite;     // Vị trí này còn HP
            else
                hearts[i].sprite = brokenHeartSprite;   // Vị trí này đã mất HP
        }
    }
}
