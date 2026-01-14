using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class PlayerHurtbox : MonoBehaviour, IHittable
{
    public PlayerHealth health;       // kéo PlayerHealth (ở root)
    public Rigidbody2D rb;            // (tuỳ chọn) nếu muốn bị hất lùi
    public float knockbackScale = 1f; // 1 = giữ nguyên, 0 = bỏ đẩy

    void Reset()
    {
        var col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    public void Hit(HitData data)
    {
        //if (!health) return;

        //health.Damage(data.damage, data.knockback, data.point);

        //if (rb && data.knockback.sqrMagnitude > 0.0001f && knockbackScale > 0f)
        //{
        //    rb.AddForce(data.knockback * knockbackScale, ForceMode2D.Impulse);
        //}
    }
}
