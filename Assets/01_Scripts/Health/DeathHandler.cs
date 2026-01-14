// File: DeathHandler.cs
// Script quản lý quy trình chết của nhân vật hoặc enemy theo 2 pha:
//
// - Pha 1: HP về 0 → HealthSystem gọi OnDeathStarted → script này xử lý:
//   + Khóa các hệ thống điều khiển
//   + Tắt va chạm
//   + Dừng chuyển động
//   + Phát animation chết
//
// - Pha 2: Sau khi animation kết thúc → gọi health.FinishDeath()
//   + Hệ thống Soul & hủy object được xử lý bên trong HealthSystem
//
// Script này KHÔNG tự hủy object — mọi logic hủy nằm trong HealthSystem.FinishDeath()
// Nhờ vậy có thể tách biệt chủ động giữa Animator và Gameplay

using UnityEngine;
using System.Collections;

[DisallowMultipleComponent]
public class DeathHandler : MonoBehaviour
{
    [Header("Refs")]
    public HealthSystem health;         // Đối tượng quản lý máu, phát sự kiện OnDeathStarted
    public Animator animator;           // Phát trigger anim chết
    public string dieTrigger = "Die";   // Tên Trigger trong Animator
    public string dieStateName = "Death";   // Tên State chứa animation chết (để đợi chạy xong)
    public float fallbackDuration = 0.75f;  // Nếu không tìm thấy anim hoặc không chạy hết → delay mặc định

    [Header("Disable On Death")]
    public bool disableAllColliders = true;
    public MonoBehaviour[] componentsToDisable; 
    // Liệt kê các component điều khiển (Movement / AI / Attack / Input…)

    [Header("Stop Motion (optional)")]
    public Rigidbody2D rb;
    public bool stopMotionOnDeath = true;

    public bool IsDead { get; private set; }

    void Awake()
    {
        if (!health)   health   = GetComponent<HealthSystem>();
        if (!animator) animator = GetComponentInChildren<Animator>();
        if (!rb)       rb       = GetComponent<Rigidbody2D>();
    }

    void OnEnable()
    {
        if (health) health.OnDeathStarted += HandleDeathStart;
    }

    void OnDisable()
    {
        if (health) health.OnDeathStarted -= HandleDeathStart;
    }

    private void HandleDeathStart()
    {
        if (IsDead) return;
        IsDead = true;

        // 1) Tắt các script gameplay để không điều khiển được nữa
        if (componentsToDisable != null)
            foreach (var c in componentsToDisable) if (c) c.enabled = false;

        // 2) Tắt va chạm để không còn ảnh hưởng môi trường
        if (disableAllColliders)
            foreach (var col in GetComponentsInChildren<Collider2D>()) col.enabled = false;

        // 3) Dừng chuyển động vật lý
        if (stopMotionOnDeath && rb)
        {
#if UNITY_6000_0_OR_NEWER
            try { rb.linearVelocity = Vector2.zero; }
            catch { rb.Sleep(); rb.WakeUp(); }
#else
            rb.velocity = Vector2.zero;
#endif
            rb.angularVelocity = 0f;
        }

        // 4) Gửi trigger animation chết nếu animator tồn tại
        if (animator && !string.IsNullOrEmpty(dieTrigger))
            animator.SetTrigger(dieTrigger);

        // 5) Chờ animation kết thúc (hoặc fallback) → gọi FinishDeath()
        StartCoroutine(CoWaitThenFinish());
    }

    private IEnumerator CoWaitThenFinish()
    {
        bool usedAnimState = false;

        // Kiểm tra Animator State có hợp lệ không
        if (animator && !string.IsNullOrWhiteSpace(dieStateName))
        {
            float t = 0f, enterTimeout = 0.35f;

            // Chờ Animator chuyển vào state chết
            while (t < enterTimeout)
            {
                var info = animator.GetCurrentAnimatorStateInfo(0);
                if (info.IsName(dieStateName)) break;
                t += Time.deltaTime;
                yield return null;
            }

            // Chờ animation chơi hết
            var infoNow = animator.GetCurrentAnimatorStateInfo(0);
            if (infoNow.IsName(dieStateName))
            {
                usedAnimState = true;

                while (true)
                {
                    infoNow = animator.GetCurrentAnimatorStateInfo(0);
                    if (!infoNow.IsName(dieStateName)) break;
                    if (infoNow.normalizedTime >= 1f) break;
                    yield return null;
                }
            }
        }

        // Nếu Animator không đúng state → xài thời gian dự phòng
        if (!usedAnimState)
            yield return new WaitForSeconds(fallbackDuration);

        // Pha 2: chuyển quyền sang HealthSystem để xử lý hậu kỳ & destroy object
        if (health) health.FinishDeath();
    }
}
