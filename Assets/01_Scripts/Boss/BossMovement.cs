using UnityEngine;
using FirstGearGames.SmoothCameraShaker;

[RequireComponent(typeof(Rigidbody2D))]
public class BossMovement : MonoBehaviour
{
    public float moveSpeed = 2f;

    [Header("Camera Shake")]
    public CameraShaker shaker;
    public ShakeData pushShakeData; // ✅ để rung khi đòn Push xảy ra

    [HideInInspector] public Rigidbody2D rb;
    private Transform player;
    [SerializeField] public float normalSpeed = 2f;
    [SerializeField] public float fastSpeed = 4f;


    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.mass = 9999f;
    }

    public void SetTarget(Transform target)
    {
        player = target;
    }

    public void MoveTowardsPlayer()
    {
        if (!player) return;
        Vector2 dir = (player.position - transform.position).normalized;
        rb.linearVelocity = new Vector2(dir.x * moveSpeed, rb.linearVelocity.y);

        transform.localScale = new Vector3(dir.x > 0 ? 1 : -1, 1, 1);
    }

    public void Stop()
    {
        rb.linearVelocity = Vector2.zero;
    }

    // ✅ Chỉ rung khi animation Push gọi event HitShake()
    public void TriggerShake()
    {
        if (shaker && pushShakeData)
            shaker.Shake(pushShakeData);
    }
}
