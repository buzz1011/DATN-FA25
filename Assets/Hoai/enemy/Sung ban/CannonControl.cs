using UnityEngine;

public class CannonControl : MonoBehaviour
{
    [Header("Cannon Settings")]
    public float attackRange = 10f;     // Phạm vi phát hiện
    public float fireRate = 2f;         // Tốc độ bắn (2s/viên)
    
    [Header("References")]
    public Transform rotatingBarrel;    // Kéo Nòng pháo (Sprite con) vào đây
    public Transform muzzlePoint;       // Kéo Điểm bắn (đầu nòng) vào đây
    public GameObject bulletPrefab;     // Kéo Prefab viên đạn (CannonBullet) vào đây
    
    // Không cần kéo Player, code tự tìm
    private Transform player;            
    private float fireTimer = 0f;

    void Start()
    {
        // Không tìm ở đây nữa vì có thể Player chưa sinh ra
    }

    void Update()
    {
        // 1. Nếu chưa có Player -> Đi tìm
        if (player == null)
        {
            FindPlayer();
            // Nếu tìm xong mà vẫn chưa thấy (chưa spawn) -> Dừng, chờ frame sau tìm tiếp
            if (player == null) return;
        }

        // --- TỪ ĐÂY LÀ KHI ĐÃ CÓ PLAYER ---

        float dist = Vector2.Distance(transform.position, player.position);

        // Nếu trong tầm bắn
        if (dist <= attackRange)
        {
            RotateBarrel();
            HandleShooting();
        }
    }

    void FindPlayer()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) 
        {
            player = p.transform;
        }
    }

    void RotateBarrel()
    {
        if (rotatingBarrel == null) return;

        Vector2 direction = player.position - rotatingBarrel.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        
        // Xoay nòng pháo theo hướng Player
        // (Giả sử sprite gốc của nòng pháo vẽ hướng sang Phải)
        rotatingBarrel.rotation = Quaternion.Euler(0, 0, angle);
    }

    void HandleShooting()
    {
        fireTimer -= Time.deltaTime;

        if (fireTimer <= 0f)
        {
            Shoot();
            fireTimer = fireRate; // Reset thời gian chờ
        }
    }

    void Shoot()
    {
        if (bulletPrefab == null || muzzlePoint == null) return;

        // Sinh ra đạn tại đầu nòng, góc quay theo nòng pháo
        Instantiate(bulletPrefab, muzzlePoint.position, rotatingBarrel.rotation);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}