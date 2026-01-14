using UnityEngine;

public struct HitData {
    public int damage;            // sát thương
    public Vector2 knockback;     // lực đẩy (impulse)
    public Vector2 point;         // điểm va chạm (tuỳ chọn)
    public Transform attacker;    // kẻ tấn công (tuỳ chọn)
}

public interface IHittable {
    void Hit(HitData data);
}
