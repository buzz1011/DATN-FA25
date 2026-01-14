// File: PlayerInput.cs
using UnityEngine;

// ------------------------------------------------------------------
// PlayerInput: Script duy nhất đọc input từ người chơi.
// Các script khác không tự đọc phím → chỉ sử dụng dữ liệu Input từ đây.
// Điều này giúp dễ quản lý, debug và remap phím sau này.
//
// Kết nối dữ liệu cho:
// - PlayerMovement: horizontal, jumpPressed, jumpHeld, isRunning
// - PlayerAttack: attackPressed, vertical → bắn hướng trái/phải/lên/xuống
// - FocusHealOneHeart: focusPressed, focusHeld, focusReleased
// - PlayerController: script trung gian gọi ReadInput()
// ------------------------------------------------------------------

public class PlayerInput : MonoBehaviour
{
    [HideInInspector] public float horizontal;   // Input trục trái/phải → Move/Run
    [HideInInspector] public float vertical;     // Input trục lên/xuống → hướng bắn

    [HideInInspector] public bool jumpPressed;   // Nhấn 1 lần để nhảy (Space Down)
    [HideInInspector] public bool jumpHeld;      // Giữ Space để nhảy cao hơn (Hold Jump Physics)
    [HideInInspector] public bool attackPressed; // Nhấn tấn công (J Down)
    [HideInInspector] public bool isRunning;     // Giữ Shift để chạy nhanh

    // === Heal / Focus Skill ===
    [Header("Keys (có thể remap sau này)")]
    public KeyCode focusKey = KeyCode.E;        // Phím hồi máu tập trung

    [HideInInspector] public bool focusPressed;  // Bắt đầu giữ phím E
    [HideInInspector] public bool focusHeld;     // Đang giữ phím E
    [HideInInspector] public bool focusReleased; // Thả phím E → kiểm tra dừng heal

    // Hàm đọc input mỗi frame — được gọi từ PlayerController.Update()
    public void ReadInput()
    {
        // Nhận trục di chuyển (-1 → 0 → 1)
        horizontal = Input.GetAxisRaw("Horizontal");
        vertical   = Input.GetAxisRaw("Vertical");

        // Input nhảy
        jumpPressed = Input.GetKeyDown(KeyCode.Space); // Nhấn xuống
        jumpHeld    = Input.GetKey(KeyCode.Space);     // Giữ nút

        // Input tấn công & chạy
        attackPressed = Input.GetKeyDown(KeyCode.J);
        isRunning     = Input.GetKey(KeyCode.LeftShift);

        // Input heal / focus skill
        focusPressed  = Input.GetKeyDown(focusKey);
        focusHeld     = Input.GetKey(focusKey);
        focusReleased = Input.GetKeyUp(focusKey);
    }
}
