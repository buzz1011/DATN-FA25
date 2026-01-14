using UnityEngine;

//
// Script này gắn lên VFX vũng độc trên mặt đất.
// Nhiệm vụ:
//  - Tồn tại lifeTime giây rồi tự hủy.
//  - Khi Player bước vào collider (IsTrigger):
//      → tìm PlayerPoisonEffect trên Player
//      → gọi ApplyPoison() để Player bị dính độc (mất máu từ từ, kể cả khi đã bước ra)
//

[RequireComponent(typeof(Collider2D))]
public class PoisonSlimePool : MonoBehaviour
{
    [Header("Thời gian tồn tại của vũng độc")]
    [Tooltip("Sau bao nhiêu giây thì vũng độc tự biến mất.")]
    public float lifeTime = 4f;

    [Header("Cấu hình hiệu ứng độc cho Player")]
    [Tooltip("Player sẽ bị nhiễm độc trong bao lâu (giây), tính từ lúc dính.")]
    public float poisonDuration = 5f;

    [Tooltip("Mỗi nhịp dính độc trừ bao nhiêu máu.")]
    public int damagePerTick = 5;

    [Tooltip("Khoảng thời gian giữa 2 lần trừ máu (giây).")]
    public float tickInterval = 0.5f;

    [Header("Tag của Player")]
    public string playerTag = "Player";

    void Start()
    {
        // Sau lifeTime giây, hủy cả vũng độc + VFX đi
        Destroy(gameObject, lifeTime);
    }

    // Gọi khi 1 collider khác vừa bước vào vùng Trigger của vũng độc
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Không phải Player thì bỏ qua
        if (!other.CompareTag(playerTag))
            return;

        // Tìm component PlayerPoisonEffect trên Player
        var poison = other.GetComponent<PlayerPoisonEffect>();
        if (poison == null)
            poison = other.GetComponentInParent<PlayerPoisonEffect>();

        if (poison != null)
        {
            // Bảo Player tự xử lý nhiễm độc:
            // - Trừ máu từ từ
            // - Có VFX dính độc (nếu gán)
            poison.ApplyPoison(poisonDuration, damagePerTick, tickInterval);
        }
        else
        {
            // Nếu Player chưa gắn PlayerPoisonEffect thì chỉ cảnh báo để bạn biết mà gắn thêm
            Debug.LogWarning("Player chưa có PlayerPoisonEffect nên không bị dính độc! Hãy gắn script này lên Player.");
        }
    }
}
