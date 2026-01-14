// File: PopupText.cs
// ----------------------------------------------------------------------
// HIỆU ỨNG TEXT BAY LÊN VÀ MỜ DẦN (EX: SOUL +1)
//
// Script này được attach lên Prefab chứa TMP_Text (TextMeshPro).
//
// Vai trò:
// - Được sinh ra khi SoulOrb chạm vào Player
// - Text tăng dần theo trục Y (floating feedback)
// - Dần mờ alpha → tự hủy khi mờ hoàn toàn
//
// Thuộc hệ thống Soul Feedback:
// SoulOrbFX → Spawn PopupText tại Player → tăng cảm giác thưởng khi đánh trúng
//
// Gợi ý sử dụng khác:
// - Hiển thị số damage khi player tấn công enemy
// - Hiện thông báo nhặt item, EXP, điểm combo…
////////////////////////////////////////////////////////////////////////////
// KẾT NỐI:
// - SoulOrbFX gọi Instantiate PopupText và set nội dung: "+1"
// - TMP_Text phải có màu có alpha < 1 để hiệu ứng fade hoạt động tốt
// - Không dùng Animator → Hiệu năng rất nhẹ, dùng transform và alpha trực tiếp
////////////////////////////////////////////////////////////////////////////
// Thiết kế để phù hợp game 2D side-scrolling camera ortho
// -> Đối tượng di chuyển theo world-space, không theo UI canvas
////////////////////////////////////////////////////////////////////////////

using UnityEngine;
using TMPro;

public class PopupText : MonoBehaviour
{
    public float riseSpeed = 1.6f;  // Tốc độ bay lên (world units/sec)
    public float fadeSpeed = 2f;    // Tốc độ mờ alpha

    private TMP_Text text;          // Tham chiếu đến component TMP
    private Color color;            // Lưu màu để chỉnh alpha

    void Start()
    {
        text = GetComponent<TMP_Text>();
        color = text.color; // Lưu lại màu gốc của chữ
    }

    void Update()
    {
        // 1) Bay lên đều theo trục Y
        transform.position += Vector3.up * riseSpeed * Time.deltaTime;

        // 2) Giảm alpha dần → mờ dần rồi biến mất
        color.a -= fadeSpeed * Time.deltaTime;
        text.color = color;

        // 3) Khi alpha <= 0 → hủy object
        if (color.a <= 0)
            Destroy(gameObject);
    }
}
