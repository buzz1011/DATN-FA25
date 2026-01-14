using UnityEngine;
using System.Collections;

public class FadeBush : MonoBehaviour
{
    [Header("Platform Settings")]
    public float fallDelay = 0.5f;     // thời gian đứng rồi sập
    public float respawnDelay = 3f;    // thời gian xuất hiện lại

    private Collider2D[] colliders;
    private Renderer spriteRenderer;   // ⬅ dùng Renderer thay SpriteRenderer
    private bool isDisappearing = false;

    void Start()
    {
        colliders = GetComponents<Collider2D>();
        spriteRenderer = GetComponent<Renderer>(); // ⬅ Sprite Shape Renderer hoạt động ở đây
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!isDisappearing && collision.collider.CompareTag("Player"))
        {
            StartCoroutine(DisappearRoutine());
        }
    }

    IEnumerator DisappearRoutine()
    {
        isDisappearing = true;
        yield return new WaitForSeconds(fallDelay);

        // 🔻 Tắt object để player rơi
        if (spriteRenderer != null)
            spriteRenderer.enabled = false;

        foreach (var col in colliders)
            col.enabled = false;

        // ⏳ chờ respawn
        yield return new WaitForSeconds(respawnDelay);

        // 🔺 Bật lại object
        if (spriteRenderer != null)
            spriteRenderer.enabled = true;

        foreach (var col in colliders)
            col.enabled = true;

        isDisappearing = false;
    }
}
