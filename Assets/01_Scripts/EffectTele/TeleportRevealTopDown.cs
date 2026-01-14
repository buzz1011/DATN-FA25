using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class TeleportRevealTopDown : MonoBehaviour
{
    [Header("Teleport Target")]
    public Transform teleportTarget;

    [Header("Materials")]
    public Material revealMaterial;       // material có shader _Cutoff topdown
    private Material originalMaterial;

    [Header("Reveal Settings")]
    public float revealDuration = 0.6f;   // thời gian hiện từ trên xuống

    [Header("Fade Black Screen")]
    public CanvasGroup fadeScreen;        // UI fade screen (alpha 0 → 1)
    public float fadeDuration = 0.35f;    // thời gian fade sang đen

    [Header("VFX Optional")]
    public GameObject flashVFX;           // hiệu ứng flash (không bắt buộc)
    public GameObject Lava;  

    private bool isBusy = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player") || isBusy) return;
        StartCoroutine(TeleportRoutine(collision.gameObject));
        Destroy(Lava, 3f);
        if (QuestManager.Instance != null)
            QuestManager.Instance.SetQuest("New quest!", "Gắn đá vào trụ.");
    }

    IEnumerator TeleportRoutine(GameObject player)
    {
        isBusy = true;

        SpriteRenderer sr = player.GetComponent<SpriteRenderer>();
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;

        originalMaterial = sr.material;

        // 🔥 Fade đen dần
        float t = 0;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            fadeScreen.alpha = Mathf.Lerp(0f, 1f, t / fadeDuration);
            yield return null;
        }
        fadeScreen.alpha = 1f;

        // ⏩ Teleport trong lúc màn hình đen
        player.transform.position = teleportTarget.position;

        // Flash trong bóng tối
        if (flashVFX != null)
            Instantiate(flashVFX, player.transform.position, Quaternion.identity);

        // 👇 Player reveal top-down TRONG BÓNG TỐI
        sr.material = new Material(revealMaterial);
        sr.material.SetFloat("_Cutoff", 1f);

        t = 0;
        while (t < revealDuration)
        {
            t += Time.deltaTime;
            float cutoff = Mathf.Lerp(1f, 0f, t / revealDuration);
            sr.material.SetFloat("_Cutoff", cutoff);
            yield return null;
        }

        // đảm bảo hiện hoàn toàn
        sr.material.SetFloat("_Cutoff", 0f);
        sr.material = originalMaterial;

        // 🕐 GIỮ MÀN HÌNH ĐEN THÊM 0.15–0.35s (đợi camera lia xong)
        yield return new WaitForSeconds(0.25f);

        // 🔥 BÂY GIỜ mới fade sáng dần
        t = 0;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            fadeScreen.alpha = Mathf.Lerp(1f, 0f, t / fadeDuration);
            yield return null;
        }
        fadeScreen.alpha = 0;

        isBusy = false;
    }

}
