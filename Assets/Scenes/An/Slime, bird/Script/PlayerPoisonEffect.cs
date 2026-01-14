using System.Collections;
using UnityEngine;

//
// Script này gắn lên Player.
// Nhiệm vụ:
//  - Khi bị gọi ApplyPoison(): bật trạng thái nhiễm độc trong X giây
//  - Trong thời gian đó: định kỳ trừ máu (damagePerTick / tickInterval)
//  - Có thể kèm theo VFX dính độc (poisonVfx) để nhìn cho đẹp
//
[RequireComponent(typeof(PlayerHealth))]
public class PlayerPoisonEffect : MonoBehaviour
{
    [Header("Poison VFX")]
    [Tooltip("GameObject VFX hiển thị khi đang bị nhiễm độc (có thể để trống).")]
    public GameObject poisonVfx;   // ví dụ 1 particle xanh dán trên Player

    [Header("Trạng thái hiện tại (chỉ để debug xem trong Inspector)")]
    [Tooltip("Đang bị nhiễm độc hay không.")]
    public bool isPoisoned;        // true = đang dính độc

    [Tooltip("Thời gian độc còn lại (giây).")]
    public float remainingTime;    // độc còn lại bao nhiêu giây

    // --- Biến nội bộ ---
    PlayerHealth _health;          // tham chiếu tới PlayerHealth trên Player
    Coroutine _poisonRoutine;      // coroutine đang xử lý vòng lặp trừ máu

    void Awake()
    {
        // Lấy component PlayerHealth trên chính GameObject này
        _health = GetComponent<PlayerHealth>();
    }

    /// <summary>
    /// Gọi hàm này khi Player dính độc từ vũng độc / kỹ năng… 
    /// duration     = thời gian nhiễm độc (giây)
    /// damagePerTick= mỗi nhịp trừ bao nhiêu máu
    /// tickInterval = bao lâu trừ 1 lần
    /// </summary>
    public void ApplyPoison(float duration, int damagePerTick, float tickInterval)
    {
        // Nếu đã bị độc sẵn -> cộng dồn / gia hạn thời gian
        // Ví dụ: đang còn 2s mà dính thêm 5s -> lấy cái lớn hơn = 5s
        remainingTime = Mathf.Max(remainingTime, duration);

        // Nếu đây là lần đầu bị độc (trước đó không bị)
        if (!isPoisoned)
        {
            isPoisoned = true;

            // Bật VFX (nếu có gán)
            if (poisonVfx != null)
                poisonVfx.SetActive(true);

            // Bắt đầu coroutine lo phần trừ máu dần dần
            _poisonRoutine = StartCoroutine(Co_PoisonLoop(damagePerTick, tickInterval));
        }
    }

    /// <summary>
    /// Vòng lặp chính: cứ mỗi tickInterval giây trừ máu 1 lần,
    /// tới khi remainingTime <= 0 thì dừng.
    /// </summary>
    IEnumerator Co_PoisonLoop(int damagePerTick, float tickInterval)
    {
        while (remainingTime > 0f)
        {
            // Mỗi nhịp trừ máu
            if (_health != null)
            {
                // 🔴 LƯU Ý:
                // Nếu script PlayerHealth của bạn dùng hàm tên khác
                // (ví dụ TakeDame, ApplyDamage, Hurt...) thì đổi dòng dưới lại cho đúng.
                _health.TakeDamage(damagePerTick);
            }

            // Chờ tickInterval giây rồi mới trừ tiếp
            yield return new WaitForSeconds(tickInterval);

            // Giảm thời gian độc còn lại
            remainingTime -= tickInterval;
        }

        // Hết thời gian độc
        isPoisoned = false;
        remainingTime = 0f;

        // Tắt VFX (nếu có)
        if (poisonVfx != null)
            poisonVfx.SetActive(false);

        _poisonRoutine = null;
    }

    /// <summary>
    /// Hàm này dùng nếu bạn muốn có cơ chế giải độc (uống thuốc, dùng skill…)
    /// Gọi từ nơi khác để tắt trạng thái độc ngay lập tức.
    /// </summary>
    public void ClearPoison()
    {
        remainingTime = 0f;
        isPoisoned = false;

        // Dừng coroutine nếu đang chạy
        if (_poisonRoutine != null)
            StopCoroutine(_poisonRoutine);

        // Tắt VFX
        if (poisonVfx != null)
            poisonVfx.SetActive(false);

        _poisonRoutine = null;
    }

    /*
    // 🔵 ĐOẠN TEST TÙY CHỌN – nếu muốn bấm phím P để tự dính độc thử:
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            // dính độc 5 giây, mỗi 0.5s trừ 5 máu
            ApplyPoison(5f, 5, 0.5f);
        }
    }
    */
}
