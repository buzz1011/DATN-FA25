using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    [Header("Hiệu ứng máu khi va chạm")]
    public GameObject bloodEffectPrefab; // Gán prefab máu trong Inspector
    public float destroyAfter = 2f;       // Xóa hiệu ứng sau bao lâu

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Tạo hiệu ứng máu tại vị trí va chạm
            if (bloodEffectPrefab != null)
            {
                Vector3 hitPos = collision.ClosestPoint(transform.position);
                GameObject blood = Instantiate(bloodEffectPrefab, hitPos, Quaternion.identity);
                Destroy(blood, destroyAfter);
            }

            // Gọi hàm trừ máu của Player (nếu có script máu)
            PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                //playerHealth.TakeDamage(10); // Ví dụ trừ 10 máu
            }
        }
    }
}
