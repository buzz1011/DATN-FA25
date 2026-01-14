using UnityEngine;

/// <summary>
/// ======================= ZONE TẮT DẪN ĐƯỜNG (Hang boss / vùng đặc biệt) =======================
/// 
/// ✅ Khi Player vào vùng:
/// - spirit.noGuideZone = true
/// => tinh linh CHỈ follow player, KHÔNG dẫn waypoint
///
/// ✅ Khi Player ra vùng:
/// - spirit.noGuideZone = false
/// => tinh linh quay lại dẫn waypoint bình thường
///
/// NOTE:
/// - Gắn script này lên GameObject có Collider2D và tick IsTrigger.
/// - Nên kéo reference tinh linh vào Inspector (đỡ FindObjectOfType).
/// =================================================================================================
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class SpiritNoGuideZone2D : MonoBehaviour
{
    [Tooltip("Tag Player.")]
    public string playerTag = "Player";

    [Tooltip("NOTE: Kéo tinh linh (GameObject đang gắn GuidingSpirit_PointLeashWaitReturn2D) vào đây.")]
    public GuidingSpirit_PointLeashWaitReturn2D spirit;

    private void Reset()
    {
        var c = GetComponent<Collider2D>();
        c.isTrigger = true;
        playerTag = "Player";
    }

    private void Awake()
    {
        // NOTE: nếu bạn quên kéo spirit thì tự tìm (ok nhưng không tối ưu)
        if (!spirit) spirit = FindObjectOfType<GuidingSpirit_PointLeashWaitReturn2D>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag)) return;
        if (!spirit) return;

        // NOTE: bật chế độ no guide
        spirit.noGuideZone = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag)) return;
        if (!spirit) return;

        // NOTE: tắt chế độ no guide
        spirit.noGuideZone = false;
    }
}
