using UnityEngine;

public class BoxDamage : MonoBehaviour
{
    [Header("Cấu hình Sát Thương")]
    public int damage = 20;
    public float slowDuration = 0.5f; // Thời gian bị làm chậm (0.5s)

    private SwingingMovement movementScript;

    void Start()
    {
        movementScript = GetComponentInParent<SwingingMovement>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // 1. Trừ máu
            var stats = other.GetComponent<PlayerHealth>(); 
            if (stats != null)
            {
                stats.TakeDamage(damage);
            }

            // 2. Gọi lệnh làm chậm
            if (movementScript != null)
            {
                movementScript.ApplyHitSlow(slowDuration);
            }
        }
    }
}