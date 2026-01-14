using UnityEngine;
using System.Collections;

public class TeleportGate : MonoBehaviour
{
    [Header("Teleport Settings")]
    public TeleportGate targetGate;          // Cổng đến (kéo từ Hierarchy)
    public float teleportDelay = 0.5f;       // Thời gian chờ giữa fade out và fade in
    public bool canTeleport = true;          // Ngăn loop dịch chuyển

    [Header("Fade Effect")]
    public ScreenFader screenFader;          // Kéo từ Canvas fade đen (có Image)

    [Header("Visual Effects")]
    public ParticleSystem teleportEffect;    // Hiệu ứng hạt sáng (optional)
    public ParticleSystem targetEffect;      // Hiệu ứng hạt tại cổng đến (optional)

    private bool isTeleporting = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!canTeleport || isTeleporting) return;

        if (other.CompareTag("Player") && targetGate != null)
        {
            StartCoroutine(TeleportPlayer(other.gameObject));
        }
    }

    IEnumerator TeleportPlayer(GameObject player)
    {
        isTeleporting = true;

        // Fade đen màn hình
        if (screenFader != null)
            yield return screenFader.FadeOut();

        // Hiệu ứng tại cổng đi
        if (teleportEffect != null)
            teleportEffect.Play();

        // Dịch chuyển player sang cổng đến
        player.transform.position = targetGate.transform.position;

        // Khóa tạm cổng đến để tránh loop
        targetGate.canTeleport = false;

        // Đợi một chút (tạo cảm giác dịch chuyển)
        yield return new WaitForSeconds(teleportDelay);

        // Hiệu ứng tại cổng đến (nếu có)
        if (targetGate.teleportEffect != null)
            targetGate.teleportEffect.Play();

        if (targetEffect != null)
            targetEffect.Play();

        // Fade sáng trở lại
        if (screenFader != null)
            yield return screenFader.FadeIn();

        // Mở lại khả năng dịch chuyển sau 1s
        yield return new WaitForSeconds(1f);
        targetGate.canTeleport = true;
        isTeleporting = false;
    }
}
