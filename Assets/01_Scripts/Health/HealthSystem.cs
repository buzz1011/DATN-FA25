using UnityEngine;
using System;

// ----------------------------------------------------------------------
// HealthSystem: Hệ thống máu chung cho cả Player & Enemy
//
// Vai trò:
// - Quản lý currentHearts và maxHearts
// - Xử lý lấy damage, heal
// - Quản lý trạng thái bất tử (iFrames) sau khi trúng đòn
// - Kích hoạt sự kiện chết theo 2 pha (StartDeath -> FinishDeath)
//
// KẾT NỐI:
// - EnergyAbsorbManager: tăng Soul khi bị Player gây damage/kill
// - EnemyHealth / PlayerHealth sẽ kế thừa và override hành vi chết
// - UI Health (Heart UI) subscribe OnHealthChanged để cập nhật
// ----------------------------------------------------------------------

[DisallowMultipleComponent]
public class HealthSystem : MonoBehaviour
{
    [Header("Health Settings")]
    [Min(1)] public int maxHearts = 5;     // Số tim tối đa ban đầu
    public int currentHearts;              // Số tim hiện tại

    [Header("Invincibility Settings")]
    public float invincibleTime = 0.6f;    // Bất tử trong ~0.6s mỗi khi bị đánh

    protected bool isInvincible;           // Đánh dấu đang bất tử hay không
    protected float invincibleTimer;       // Thời gian còn lại của bất tử

    // ====================== EVENTS ==========================
    // Gửi UI biết HP thay đổi (hiện tại / tối đa)
    public event Action<int, int> OnHealthChanged;

    // Khi nâng maxHearts (nhặt mask mới chẳng hạn)
    public event Action<int, int> OnMaxHealthChanged;

    // Gửi hiệu ứng hit (flash / hitstop)
    public event Action OnTakeDamage;

    // Pha 1: vừa chết (Disable behavior, phát Anim Die)
    public event Action OnDeathStarted;

    // Pha 2: chết hoàn toàn (Destroy object)
    public event Action OnDied;
    // ========================================================

    protected virtual void Awake()
    {
        // Nếu currentHearts <=0 thì set full HP khi spawn
        currentHearts = Mathf.Clamp(currentHearts <= 0 ? maxHearts : currentHearts, 0, maxHearts);
    }

    protected virtual void Update()
    {
        // Đếm ngược bất tử sau hit
        if (isInvincible)
        {
            invincibleTimer -= Time.deltaTime;
            if (invincibleTimer <= 0f)
                isInvincible = false;
        }
    }

    // ========================================================
    // Gây damage lên entity này
    // ========================================================
    public virtual void TakeDamage(int amount, GameObject attacker)
    {
        if (amount <= 0) return; // Damage bé hơn hoặc bằng 0 → bỏ qua
        if (isInvincible || currentHearts <= 0) return; // Đang bất tử hoặc đã chết

        // Kích hoạt bất tử tạm
        isInvincible = true;
        invincibleTimer = invincibleTime;

        // Trừ máu và gửi sự kiện đổi máu
        currentHearts = Mathf.Max(0, currentHearts - amount);
        OnHealthChanged?.Invoke(currentHearts, maxHearts);

        OnTakeDamage?.Invoke(); // Gửi hiệu ứng trúng đòn

        // Check chết hay chưa
        if (currentHearts <= 0)
            StartDeath();

        // Nếu người gây damage là Player → hồi Soul ít
        if (attacker && attacker.CompareTag("Player"))
        {
            var absorb = attacker.GetComponent<EnergyAbsorbManager>();
            if (absorb)
                absorb.AbsorbFromHit(transform.position);
        }
    }

    // ========================================================
    // Hồi máu + gọi sự kiện UI
    // ========================================================
    public virtual void Heal(int amount)
    {
        if (amount <= 0 || currentHearts <= 0) return; // Không hồi nếu đã chết

        currentHearts = Mathf.Min(currentHearts + amount, maxHearts);
        OnHealthChanged?.Invoke(currentHearts, maxHearts);
    }

    // Kiểm tra xem có hồi được hay không
    public bool CanHeal(int amount = 1)
        => currentHearts > 0 && currentHearts < maxHearts && amount > 0;

    // API hạn chế: hồi nhưng clamp đúng max
    public int HealClamped(int amount)
    {
        if (amount <= 0 || currentHearts <= 0) return 0;

        int before = currentHearts;
        currentHearts = Mathf.Min(currentHearts + amount, maxHearts);
        int gained = currentHearts - before;

        if (gained != 0)
            OnHealthChanged?.Invoke(currentHearts, maxHearts);

        return gained;
    }

    // ========================================================
    // Giới hạn max tim và có thể tự đầy máu
    // Nghĩ đến cơ chế nhặt Mask như Hollow Knight
    // ========================================================
    public void SetMaxHearts(int newMax, bool fillToMax = false)
    {
        newMax = Mathf.Clamp(newMax, 1, 9); // Khóa max = 9 theo yêu cầu
        maxHearts = newMax;

        currentHearts = fillToMax ? maxHearts : Mathf.Clamp(currentHearts, 0, maxHearts);

        OnMaxHealthChanged?.Invoke(currentHearts, maxHearts);
        OnHealthChanged?.Invoke(currentHearts, maxHearts);
    }

    // ========================================================
    // CHẾT 2 PHA — TÍCH HỢP ANIMATION
    // ========================================================

    // Pha 1: Bắt đầu chết → ngắt hành vi nhưng KHÔNG destroy ngay
    protected virtual void StartDeath()
    {
        OnDeathStarted?.Invoke();
    }

    // Pha 2: Được gọi bởi Animation Event hoặc logic Enemy riêng
    public virtual void FinishDeath()
    {
        OnDied?.Invoke();

        // Nếu Player là người giết → hồi Soul nhiều hơn (kill bonus)
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player)
        {
            var absorb = player.GetComponent<EnergyAbsorbManager>();
            if (absorb)
                absorb.AbsorbFromKill(transform.position);
        }

        Destroy(gameObject); // Hủy object hoàn toàn
    }

    // Legacy support (code cũ còn gọi Die() thì không bug)
    protected virtual void Die() => StartDeath();
}
