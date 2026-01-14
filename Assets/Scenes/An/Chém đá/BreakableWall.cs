using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class BreakableWallSimple : MonoBehaviour
{
    [Header("HP của tường/đá")]
    [Tooltip("Số lần chém cần để phá.")]
    public int maxHP = 3;

    [Tooltip("Mỗi lần chém trừ bao nhiêu HP.")]
    public int damagePerHit = 1;

    int _currentHP;

    [Header("Nhận hit từ Player")]
    [Tooltip("Tag của hitbox chém Player (vd: 'PlayerAttack').")]
    public string playerAttackTag = "PlayerAttack";

    [Header("VFX rơi vỡ")]
    public GameObject breakVfxPrefab;
    public Transform breakVfxSpawn;
    public float breakVfxLifetime = 2f;

    [Header("Xử lý object sau khi bể")]
    public Collider2D solidCollider;
    public SpriteRenderer spriteRenderer;
    public GameObject[] extraDisableOnBreak;
    public bool destroyObject = true;
    public float destroyDelay = 0.05f;

    [Header("Run MAP khi bể (KHÔNG đụng camera)")]
    public bool shakeOnBreak = true;
    public float shakeDuration = 0.2f;
    public float shakeStrength = 0.12f;

    private void Awake()
    {
        _currentHP = Mathf.Max(1, maxHP);

        if (solidCollider == null)
            solidCollider = GetComponent<Collider2D>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        Debug.Log($"[BreakableWall] Awake trên {name}, HP = {_currentHP}");
    }

    // ─────────────────────────────────────────────────────────
    // 1) TRIGGER: trường hợp hitbox chém là Trigger
    // ─────────────────────────────────────────────────────────
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"[BreakableWall] OnTriggerEnter2D với {other.name}, tag = {other.tag}");

        if (!other.CompareTag(playerAttackTag))
        {
            Debug.Log($"[BreakableWall] → Bỏ qua vì tag != {playerAttackTag}");
            return;
        }

        TakeDamage(damagePerHit);
    }

    // ─────────────────────────────────────────────────────────
    // 2) COLLISION: trường hợp hitbox chém không phải Trigger
    // ─────────────────────────────────────────────────────────
    private void OnCollisionEnter2D(Collision2D collision)
    {
        var other = collision.collider;
        Debug.Log($"[BreakableWall] OnCollisionEnter2D với {other.name}, tag = {other.tag}");

        if (!other.CompareTag(playerAttackTag))
        {
            // Debug.Log($"[BreakableWall] → Bỏ qua vì tag != {playerAttackTag}");
            return;
        }

        TakeDamage(damagePerHit);
    }

    // ─────────────────────────────────────────────────────────
    public void TakeDamage(int amount)
    {
        if (_currentHP <= 0)
            return;

        _currentHP -= Mathf.Max(1, amount);
        Debug.Log($"[BreakableWall] {name} bị chém, HP còn lại = {_currentHP}");

        if (_currentHP <= 0)
        {
            Debug.Log($"[BreakableWall] {name} BỂ!");
            BreakNow();
        }
    }

    void BreakNow()
    {
        // VFX rơi vỡ
        if (breakVfxPrefab != null)
        {
            Transform spawn = breakVfxSpawn != null ? breakVfxSpawn : transform;
            GameObject vfx = Instantiate(breakVfxPrefab, spawn.position, spawn.rotation);

            if (breakVfxLifetime > 0f)
                Destroy(vfx, breakVfxLifetime);
        }

        // RUN MAP (nếu bạn có WorldShakeManager, nếu chưa thì đoạn này tự bỏ qua)
        if (shakeOnBreak && WorldShakeManager.Instance != null)
        {
            WorldShakeManager.Instance.Shake(shakeDuration, shakeStrength);
        }

        // Tắt collider
        if (solidCollider != null)
            solidCollider.enabled = false;

        // Ẩn sprite
        if (spriteRenderer != null)
            spriteRenderer.enabled = false;

        // Tắt thêm object phụ
        if (extraDisableOnBreak != null)
        {
            foreach (var go in extraDisableOnBreak)
            {
                if (go != null)
                    go.SetActive(false);
            }
        }

        // Destroy object (tuỳ chọn)
        if (destroyObject)
            Destroy(gameObject, destroyDelay);
    }

    private void OnDrawGizmosSelected()
    {
        if (solidCollider != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(solidCollider.bounds.center, solidCollider.bounds.size);
        }
    }
}
