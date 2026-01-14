using UnityEngine;

public class UniversalEnemyItemDrop : MonoBehaviour
{
    [Header("Kéo Prefab Coin/Item vào đây")]
    public GameObject itemDropPrefab;

    [Header("Vị trí bắn ra (Tùy chọn)")]
    [Tooltip("Tạo 1 Empty GameObject con, đặt vào vị trí muốn bắn ra rồi kéo vào đây. Nếu để trống sẽ bắn ra từ tâm.")]
    public Transform dropPoint; 

    [Header("Cấu hình giá trị")]
    public ItemPickup.PickupType type = ItemPickup.PickupType.Currency;
    public int amountToAdd = 10;
    public int slotIndexToUnlock = 0;

    [Header("Tỉ lệ rơi (0 -> 1)")]
    [Range(0f, 1f)] public float dropChance = 1f;

    private bool isDropped = false;

    public void DropItem()
    {
        if (isDropped) return;
        if (Random.value > dropChance) return;

        if (itemDropPrefab == null)
        {
            Debug.LogWarning("Chưa gắn Prefab vào UniversalEnemyItemDrop!");
            return;
        }

        isDropped = true;

        // --- SỬA Ở ĐÂY ---
        // Nếu có gắn dropPoint thì lấy vị trí đó, không thì lấy vị trí của quái
        Vector3 spawnPosition = (dropPoint != null) ? dropPoint.position : transform.position;

        GameObject go = Instantiate(itemDropPrefab, spawnPosition, Quaternion.identity);

        var pickup = go.GetComponent<ItemPickup>();
        if (pickup != null)
        {
            pickup.type = type;
            pickup.amountToAdd = amountToAdd;
            pickup.slotIndexToUnlock = slotIndexToUnlock;
        }
    }
}