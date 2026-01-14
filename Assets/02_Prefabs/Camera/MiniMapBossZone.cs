using UnityEngine;

public class MiniMapBossZone : MonoBehaviour
{
    [Header("Nhóm minimap (Camera + UI)")]
    public GameObject miniMapRoot;      // Kéo parent minimap vào đây

    [Header("Bật lại minimap khi ra khỏi vùng?")]
    public bool reEnableOnExit = false; // Nếu muốn ra khỏi vùng sẽ bật lại thì tick

    private void Reset()
    {
        // Đảm bảo collider là trigger
        var col = GetComponent<Collider2D>();
        if (col != null)
            col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (miniMapRoot != null)
            miniMapRoot.SetActive(false);   // ❌ Tắt minimap khi vào vùng boss
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (miniMapRoot != null && reEnableOnExit)
            miniMapRoot.SetActive(true);    // ✅ Bật lại nếu cần
    }
}
