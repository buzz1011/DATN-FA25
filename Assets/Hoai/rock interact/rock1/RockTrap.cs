using UnityEngine;

public class RockTrap : MonoBehaviour
{
    [Header("Trap Settings")]
    [Tooltip("GameObject của cục đá nhọn sẽ rơi xuống.")]
    public Rigidbody2D fallingRockRb;
    [Tooltip("Vị trí mà cục đá nhọn sẽ bắt đầu rơi (tùy chọn, nếu null sẽ dùng vị trí hiện tại của fallingRock).")]
    public Transform spawnPoint;
    [Tooltip("Tốc độ rơi xuống (trọng lực scale) khi được kích hoạt.")]
    public float fallGravityScale = 3f;

    private bool hasActivated = false;

    private void Start()
    {
        // Đảm bảo cục đá nhọn ở trạng thái Kinematic ban đầu
        if (fallingRockRb != null)
        {
            fallingRockRb.bodyType = RigidbodyType2D.Kinematic;
            // Nếu có spawnPoint, đặt vị trí ban đầu
            if (spawnPoint != null)
            {
                fallingRockRb.transform.position = spawnPoint.position;
            }
        }
        else
        {
            Debug.LogError("Chưa gán Falling Rock Rigidbody cho RockTrap!");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Chỉ kích hoạt 1 lần và chỉ khi đối tượng va chạm có tag "Player"
        if (!hasActivated && other.CompareTag("Player"))
        {
            ActivateTrap();
        }
    }

    private void ActivateTrap()
    {
        hasActivated = true;

        if (fallingRockRb != null)
        {
            // Chuyển sang Dynamic để vật lý (trọng lực) tác động
            fallingRockRb.bodyType = RigidbodyType2D.Dynamic;
            fallingRockRb.gravityScale = fallGravityScale;
        }
    }

    // Tùy chọn: Vẽ gizmos để dễ nhìn thấy kết nối trong Editor
    private void OnDrawGizmosSelected()
    {
        if (spawnPoint != null && fallingRockRb != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, spawnPoint.position);
            Gizmos.DrawWireSphere(spawnPoint.position, 0.5f);
        }
    }
}