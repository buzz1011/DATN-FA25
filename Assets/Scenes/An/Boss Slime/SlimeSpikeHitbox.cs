using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class SlimeSpikeHitbox : MonoBehaviour
{
    [Header("Damage")]
    public int damage = 10;

    [Header("Knockback")]
    [Tooltip("Dùng hướng quay mặt của AI để xác định hướng hất văng (khuyên dùng).")]
    public bool useAIFacingForKnockback = true;
    public MiniSlimeAI aiFacing;              // Kéo AI của slime (ROOT) vào đây
    [Tooltip("Nếu tắt, sẽ đẩy xa khỏi vị trí gai thay vì theo hướng quay.")]
    public bool fallbackUseScaleIfNoAI = true;
    public Transform scaleSource;             // để trống = root
    [Tooltip("Đảo chiều knockback nếu sprite của bạn mặc định quay trái.")]
    public bool invertKnockbackDirection = false;

    public float knockback = 6f;
    public Vector2 extraUp = new Vector2(0f, 2f);

    Collider2D col;
    bool armed = false;
    HashSet<IHittable> hitThisActivation = new HashSet<IHittable>();
    Transform myRoot;

    void Awake()
    {
        col = GetComponent<Collider2D>();
        col.isTrigger = true;
        col.enabled = false;
        myRoot = transform.root;
        if (!scaleSource) scaleSource = myRoot;
    }

    public void Arm()
    {
        armed = true;
        hitThisActivation.Clear();
        col.enabled = true;
    }

    public void Disarm()
    {
        armed = false;
        col.enabled = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!armed) return;

        // an toàn: không đánh chính mình
        Transform otherRoot = other.attachedRigidbody ? other.attachedRigidbody.transform.root : other.transform.root;
        if (otherRoot == myRoot) return;

        var hittable = other.GetComponentInParent<IHittable>() ?? other.GetComponent<IHittable>();
        if (hittable == null || hitThisActivation.Contains(hittable)) return;

        hitThisActivation.Add(hittable);

        // Xác định hướng knockback
        Vector2 dir;
        if (useAIFacingForKnockback && aiFacing != null)
        {
            float sx = aiFacing.FacingRight ? 1f : -1f;
            if (invertKnockbackDirection) sx = -sx;
            dir = new Vector2(sx, 0f);
        }
        else if (fallbackUseScaleIfNoAI && scaleSource != null)
        {
            float sx = Mathf.Sign(scaleSource.lossyScale.x);
            if (invertKnockbackDirection) sx = -sx;
            dir = new Vector2(sx, 0f);
        }
        else
        {
            // dự phòng: đẩy ra xa khỏi điểm va chạm
            dir = (Vector2)(other.bounds.center - transform.position);
            if (dir.sqrMagnitude < 0.0001f) dir = Vector2.right;
            dir.Normalize();
        }

        Vector2 kb = dir * knockback + extraUp;

        hittable.Hit(new HitData {
            damage = damage,
            knockback = kb,
            point = transform.position,
            attacker = myRoot
        });
    }
}
