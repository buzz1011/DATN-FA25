using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class SlimePoisonController : MonoBehaviour
{
    [Header("Move Patrol")]
    [Tooltip("Tốc độ đi tuần của slime.")]
    public float moveSpeed = 1.5f;
    public Transform patrolLeft;
    public Transform patrolRight;

    [Header("Detect Player")]
    [Tooltip("Tag của Player để tìm trong scene.")]
    public string playerTag = "Player";
    [Tooltip("Khoảng cách bắt đầu phát hiện Player.")]
    public float detectRange = 5f;

    [Header("Spit Setup")]
    [Tooltip("Điểm ở miệng slime – nơi spawn viên đạn.")]
    public Transform spitPoint;
    [Tooltip("Prefab viên đạn (có script PoisonProjectileSlime).")]
    public GameObject poisonProjectile;
    [Tooltip("Thời gian chờ giữa 2 lần phun độc.")]
    public float spitCooldown = 2f;

    [Header("Aim Arc (bay lên cao nhưng rơi trúng player)")]
    [Tooltip("Tăng lên để đạn bay vọt lên cao hơn.")]
    public float arcHeight = 3.5f;

    [Tooltip("Offset điểm nhắm trên Player (vd: nhắm vào thân).")]
    public Vector2 aimOffset = new Vector2(0f, 0.6f);

    [Header("Graphics")]
    [Tooltip("Sprite gốc nhìn sang PHẢI? Nếu sprite sheet của bạn nhìn sang TRÁI thì bỏ tick này.")]
    public bool spriteFacesRight = true;

    Rigidbody2D rb;
    Animator anim;
    Transform player;

    bool movingRight = true;
    bool facingRight = true; // hướng nhìn theo THẾ GIỚI
    float spitTimer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Start()
    {
        FindPlayer();
    }

    void Update()
    {
        // bạn đang muốn luôn tìm player -> giữ nguyên theo style của bạn
        FindPlayer();

        spitTimer -= Time.deltaTime;

        if (player == null)
        {
            PatrolMove();
            return;
        }

        float dist = Vector2.Distance(transform.position, player.position);

        if (dist > detectRange)
        {
            PatrolMove();
        }
        else
        {
            FacePlayer();
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
#else
            rb.velocity = new Vector2(0f, rb.velocity.y);
#endif

            if (spitTimer <= 0f)
            {
                SpitPoison();               // chỉ bật anim
                spitTimer = spitCooldown;
            }
        }
    }

    void FindPlayer()
    {
        GameObject p = GameObject.FindGameObjectWithTag(playerTag);
        if (p != null) player = p.transform;
    }

    void PatrolMove()
    {
        if (patrolLeft == null || patrolRight == null) return;

        Vector2 pos = transform.position;

        if (movingRight)
        {
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = new Vector2(moveSpeed, rb.linearVelocity.y);
#else
            rb.velocity = new Vector2(moveSpeed, rb.velocity.y);
#endif
            if (pos.x >= patrolRight.position.x) movingRight = false;
            SetFacing(true);
        }
        else
        {
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = new Vector2(-moveSpeed, rb.linearVelocity.y);
#else
            rb.velocity = new Vector2(-moveSpeed, rb.velocity.y);
#endif
            if (pos.x <= patrolLeft.position.x) movingRight = true;
            SetFacing(false);
        }
    }

    void FacePlayer()
    {
        if (player == null) return;
        bool faceRightWorld = player.position.x >= transform.position.x;
        SetFacing(faceRightWorld);
    }

    void SetFacing(bool faceRightWorld)
    {
        facingRight = faceRightWorld;

        Vector3 scale = transform.localScale;
        float baseAbs = Mathf.Abs(scale.x);

        if (spriteFacesRight)
            scale.x = baseAbs * (faceRightWorld ? 1f : -1f);
        else
            scale.x = baseAbs * (faceRightWorld ? -1f : 1f);

        transform.localScale = scale;
    }

    void SpitPoison()
    {
        if (anim != null)
        {
            anim.Play("Slime B Attack 0");
            // hoặc anim.SetTrigger("Attack");
        }
    }

    // ===== Animation Event: gọi đúng frame bắn =====
    public void AE_SpitShoot()
    {
        if (poisonProjectile == null || spitPoint == null) return;

        GameObject projGO = Instantiate(poisonProjectile, spitPoint.position, Quaternion.identity);

        // ĐỔI SANG class mới: PoisonProjectileSlime
        PoisonProjectileSlime proj = projGO.GetComponent<PoisonProjectileSlime>();
        Rigidbody2D projRb = projGO.GetComponent<Rigidbody2D>();

        // Nếu không có player -> bắn “ước lượng” theo hướng nhìn
        if (player == null || projRb == null)
        {
            float dirX = facingRight ? 1f : -1f;
            Vector2 fallbackDir = new Vector2(dirX, 0.6f);
            if (proj != null) proj.Launch(fallbackDir);
            return;
        }

        Vector2 start = spitPoint.position;
        Vector2 target = (Vector2)player.position + aimOffset;

        float g = Mathf.Abs(Physics2D.gravity.y * projRb.gravityScale);
        if (g < 0.0001f)
        {
            // gravity = 0 -> fallback
            float dirX = (target.x >= start.x) ? 1f : -1f;
            Vector2 fallbackDir = new Vector2(dirX, 0.6f);
            if (proj != null) proj.Launch(fallbackDir);
            return;
        }

        // Tính vận tốc parabol để bay lên cao rồi rơi đúng target
        Vector2 v0 = CalculateBallisticVelocity(start, target, arcHeight, g);

        // bắn theo vận tốc (không dùng dir nữa)
        if (proj != null) proj.LaunchVelocity(v0);
#if UNITY_6000_0_OR_NEWER
        else projRb.linearVelocity = v0;
#else
        else projRb.velocity = v0;
#endif
    }

    Vector2 CalculateBallisticVelocity(Vector2 start, Vector2 target, float arcHeight, float g)
    {
        float peakY = Mathf.Max(start.y, target.y) + Mathf.Max(0.1f, arcHeight);

        float vy = Mathf.Sqrt(2f * g * (peakY - start.y));

        float timeUp = vy / g;
        float timeDown = Mathf.Sqrt(2f * (peakY - target.y) / g);
        float totalTime = Mathf.Max(0.05f, timeUp + timeDown);

        float vx = (target.x - start.x) / totalTime;

        return new Vector2(vx, vy);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, detectRange);
    }
}
