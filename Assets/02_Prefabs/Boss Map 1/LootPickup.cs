using UnityEngine;

public class LootPickup : MonoBehaviour
{
    public int amount = 1; // giá trị +1 tiền hoặc +1 linh hồn
    public float destroyDelay = 0.05f;

    private bool picked = false;

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (picked) return; // tránh nhặt lặp
        if (!col.CompareTag("Player")) return;

        picked = true;

        // 🎯 gọi hệ thống tiền
        if (CurrencyManager.Instance != null)
            CurrencyManager.Instance.Add(amount);

        // 🔥 hiệu ứng nhặt (nếu có)
        var anim = GetComponent<Animator>();
        if (anim != null)
            anim.SetTrigger("Collect");

        // tắt collider để không nhặt 2 lần
        var c = GetComponent<Collider2D>();
        if (c != null) c.enabled = false;

        Destroy(gameObject, destroyDelay);
    }
}
