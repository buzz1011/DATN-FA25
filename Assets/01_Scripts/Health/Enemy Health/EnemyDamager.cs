// File: EnemyDamager.cs
//
// Script gắn trên Hitbox của Enemy để gây sát thương cho Player.
//
// Đặc điểm chính:
//  - Sử dụng Collider2D dạng Trigger (ưu tiên OnTriggerEnter2D)
//  - Mỗi cú chạm → gây sát thương 1 lần → cooldown
//  - Lấy đúng HealthSystem của Player ở Root (tránh lấy nhầm Collider con)
//  - Check i-frames (HitFeedback) → không gây damage trong thời gian bất tử
//  - Gọi Knockback2D nếu Player có → tạo phản hồi rõ ràng khi bị đánh
//
// Hỗ trợ:
//  - Cả Trigger và Collision (fallback nếu cần dùng va chạm cứng)
//  - Có thể bật OnStay nếu muốn đè vào gây sát thương liên tục (không khuyến nghị)

using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Collider2D))]
public class EnemyDamager : MonoBehaviour
{
    // =========================================================
    // THIẾT LẬP SÁT THƯƠNG
    // =========================================================
    [Header("Damage")]
    [SerializeField] private int damageToPlayer = 1;
    [SerializeField] private float damageCooldown = 0.8f; // chống spam damage

    // =========================================================
    // FILTER TAG
    // =========================================================
    [Header("Filter")]
    [SerializeField] private string playerTag = "Player";

    private bool canDealDamage = true;

    // Tự cấu hình Collider dùng Trigger khi kéo script vào object
    void Reset()
    {
        var col = GetComponent<Collider2D>();
        if (col) col.isTrigger = true;
    }

    // =========================================================
    // ON ENTER — ƯU TIÊN xử lý sát thương tại frame va chạm đầu tiên
    // =========================================================
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!canDealDamage) return;
        Vector2 hitPoint = other.ClosestPoint(transform.position);
        TryHit(other.gameObject, hitPoint);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!canDealDamage) return;
        Vector2 hitPoint = (collision.contactCount > 0)
            ? collision.GetContact(0).point
            : collision.collider.ClosestPoint(transform.position);

        TryHit(collision.collider.gameObject, hitPoint);
    }

    // =========================================================
    // OPTIONAL: nếu muốn đè lên Player vẫn gây sát thương (không khuyến nghị)
    // =========================================================
    // private void OnTriggerStay2D(Collider2D other)
    // => if (canDealDamage) TryHit(other.gameObject, other.ClosestPoint(transform.position));
    // private void OnCollisionStay2D(Collision2D c)
    // => if (canDealDamage) TryHit(c.collider.gameObject, ...);

    // =========================================================
    // DAMAGE PROCESS
    // =========================================================
    private void TryHit(GameObject hitObject, Vector2 hitPoint)
    {
        if (!hitObject || !hitObject.CompareTag(playerTag)) return;

        // ✅ Lấy đúng Root Player (trường hợp Collider ở child)
        GameObject root = hitObject.transform.root ? hitObject.transform.root.gameObject : hitObject;
        if (!root) return;

        // Check đang bất tử → bỏ qua
        var hf = root.GetComponent<HitFeedback>();
        if (hf && hf.IsInvulnerable()) return;

        // Gây damage
        var health = root.GetComponent<HealthSystem>();
        if (!health) return;
        health.TakeDamage(damageToPlayer, gameObject);

        // Knockback rõ ràng từ vị trí va chạm
        var kb = root.GetComponent<Knockback2D>();
        if (kb != null) kb.ApplyFromPoint(hitPoint);

        // Chống spam damage
        StartCoroutine(CoCooldown());
    }

    private IEnumerator CoCooldown()
    {
        canDealDamage = false;
        yield return new WaitForSeconds(damageCooldown);
        canDealDamage = true;
    }
}
