using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class BunkerEnterTrigger : MonoBehaviour
{
    [Header("Who can enter")]
    public string playerTag = "Player";

    [Header("Teleport target (same scene)")]
    public Transform targetPoint;       // Kéo điểm spawn trong scene vào đây
    public bool oneShot = true;         // Chỉ dịch chuyển 1 lần
    public bool zeroVelocity = true;    // Về 0 vận tốc khi dịch chuyển

    bool _used;

    void Reset()
    {
        var col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (_used && oneShot) return;
        if (!other.CompareTag(playerTag)) return;
        if (!targetPoint)
        {
            Debug.LogWarning("[BunkerEnterTrigger] Chưa gán targetPoint!");
            return;
        }

        // Teleport
        var t = other.transform;
        t.position = targetPoint.position;

        // Xoá quán tính nếu muốn
        if (zeroVelocity)
        {
            var rb = other.attachedRigidbody;
            if (rb) rb.linearVelocity = Vector2.zero;
        }

        _used = true;
    }
}
