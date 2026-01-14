using UnityEngine;

public class BossAttackEffect : MonoBehaviour
{
    [Header("Attack Effect")]
    public GameObject hitEffectPrefab;   // Prefab hiệu ứng (bụi / nổ / shockwave)
    public Transform hitPoint;            // Điểm tay đập xuống (hand / ground point)

    [Header("Offset")]
    public Vector3 spawnOffset;

    // =========================
    // GỌI TỪ ANIMATION EVENT
    // =========================
    public void SpawnAttackEffect()
    {
        if (hitEffectPrefab == null)
        {
            Debug.LogWarning("Chưa gán hitEffectPrefab!");
            return;
        }

        Vector3 spawnPos;

        if (hitPoint != null)
            spawnPos = hitPoint.position + spawnOffset;
        else
            spawnPos = transform.position + spawnOffset;

        Instantiate(hitEffectPrefab, spawnPos, Quaternion.identity);
    }
}
