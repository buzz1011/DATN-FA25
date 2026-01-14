using UnityEngine;

public class ShieldDamage : MonoBehaviour
{
    [Header("Damage Settings")]
    public int damage = 20;               // Sát thương gây ra
    public bool destroyOnHitChain = true; // Có phá dây xích không

    // Đã xóa các biến Knockback ở đây vì EnemyHealth tự lo việc đó

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 1. Gây sát thương cho Enemy
        if (other.CompareTag("Enemy"))
        {
            // Tìm EnemyHealth (hệ thống mới)
            var enemyHealth = other.GetComponent<EnemyHealth>();
            
            if (enemyHealth != null)
            {
                // QUAN TRỌNG: Truyền "gameObject" (cái khiên) vào
                // Để Enemy biết nó bị cái khiên đập trúng và bay ngược lại
                enemyHealth.TakeDamage(damage, gameObject);
            }

            // Hỗ trợ đánh Boss (nếu có)
            var bossHealth = other.GetComponent<BossMap1Health>();
            if (bossHealth != null)
            {
                bossHealth.TakeDamage(damage);
            }

        }
        if (other.CompareTag("Boss"))
        {
            var bossHealthMap1 = other.GetComponent<HealMiniBoss1>();

            if (bossHealthMap1 != null)
            {
                bossHealthMap1.TakeDamage(damage);
            }
            var healthBossFinal2 = other.GetComponent<HealthBossFinal2>();

            if (healthBossFinal2 != null)
            {
                healthBossFinal2.TakeDamage(damage);
            }
            var HealthBossFinal = other.GetComponent<HealthBossFinal>();

            if (HealthBossFinal != null)
            {
                HealthBossFinal.TakeDamage(damage);
            }

        }

        //// 2. Phá dây xích (Chain / Rope)
        //if (destroyOnHitChain && other.CompareTag("Chain"))
        //{
        //    Destroy(other.gameObject);
        //}
    }
}