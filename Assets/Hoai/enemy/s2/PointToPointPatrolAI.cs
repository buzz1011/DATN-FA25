using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(EnemyHealth))]
public class PointToPointPatrolAI : MonoBehaviour // Đổi tên class
{
    [Header("Movement")]
    [SerializeField] private Transform pointA; // Điểm 1
    [SerializeField] private Transform pointB; // Điểm 2
    [SerializeField] private float speed = 2f;

    [Header("Physics")]
    [Tooltip("Trọng lực khi chết (để rơi xuống)")]
    [SerializeField] private float fallGravityScale = 2f;
    [Tooltip("Thời gian chờ trước khi biến mất (sau khi chết)")]
    [SerializeField] private float destroyDelay = 2f;

    [Header("Defense State")]
    [SerializeField] private float defenseDuration = 3f;

    // Components
    private Rigidbody2D rb;
    private Animator animator;
    private EnemyHealth healthSystem;

    // State
    private bool canMove = true;
    private Transform currentTarget;
    private float baseSpriteScaleX; // Dùng để lật sprite

    // Animator Hashes
    private int khienTankHash;
    private int dieHash;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        healthSystem = GetComponent<EnemyHealth>();

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.simulated = true;
        rb.freezeRotation = true;

        // Tắt trọng lực để "bay"
        rb.gravityScale = 0f;
    }

    void OnEnable()
    {
        if (healthSystem != null)
        {
            healthSystem.OnTakeDamage += EnterDefenseState;
            healthSystem.OnDied += OnDeath;
        }
    }

    void Start()
    {
        if (pointA == null || pointB == null)
        {
            Debug.LogError("Vui lòng gán Point A và Point B cho " + name, this);
            canMove = false;
            return;
        }

        // --- THAY ĐỔI: Giả sử sprite gốc HƯỚNG PHẢI (X+) ---
        baseSpriteScaleX = transform.localScale.x; // Lưu scale X gốc

        // Bắt đầu tại A, mục tiêu là B
        transform.position = pointA.position;
        currentTarget = pointB;

        khienTankHash = Animator.StringToHash("khien");
        dieHash = Animator.StringToHash("die");
    }

    void FixedUpdate()
    {
        if (canMove)
            PatrolByVelocity();
        else
            HoldPosition();
    }

    // --- HÀM TUẦN TRA ĐÃ SỬA ĐỂ ĐI 2D (Chéo) ---
    private void PatrolByVelocity()
    {
        var target = currentTarget != null ? currentTarget : pointB;

        // --- THAY ĐỔI 1: Tính toán vector hướng 2D ---
        // Lấy vector chỉ hướng từ vị trí hiện tại đến mục tiêu
        Vector2 direction = ((Vector2)target.position - rb.position).normalized;

        // --- THAY ĐỔI 2: Lật sprite theo hướng X ---
        // Giả sử sprite gốc hướng Phải (X+).
        if (direction.x > 0.05f) // Đang đi sang phải
        {
            // Giữ nguyên scale X
            transform.localScale = new Vector3(Mathf.Abs(baseSpriteScaleX), transform.localScale.y, transform.localScale.z);
        }
        else if (direction.x < -0.05f) // Đang đi sang trái
        {
            // Lật ngược scale X
            transform.localScale = new Vector3(-Mathf.Abs(baseSpriteScaleX), transform.localScale.y, transform.localScale.z);
        }
        // Nếu direction.x gần 0 (đi thẳng lên/xuống), không lật

        // --- THAY ĐỔI 3: Di chuyển theo vector hướng ---
        rb.linearVelocity = direction * speed;

        // --- THAY ĐỔI 4: Kiểm tra khoảng cách 2D (Distance) ---
        if (Vector2.Distance(rb.position, target.position) < 0.1f)
            currentTarget = (target == pointA) ? pointB : pointA;
    }

    private void HoldPosition()
    {
        if (rb.gravityScale == 0) // Nếu đang sống/thủ
        {
            rb.linearVelocity = Vector2.zero; // Dừng hoàn toàn
        }
        else // Nếu đang chết (trọng lực đã bật)
        {
            // Dừng ngang, để rơi theo trục Y
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
    }

    // --- CÁC HÀM CÒN LẠI GIỮ NGUYÊN ---

    public void StopMoveForKnockback(float duration)
    {
        StartCoroutine(KnockbackRoutine(duration));
    }

    private IEnumerator KnockbackRoutine(float duration)
    {
        canMove = false;
        yield return new WaitForSeconds(duration);
        canMove = true;
    }

    private void EnterDefenseState()
    {
        if (!canMove) return;
        StartCoroutine(DefenseRoutine());
    }

    private IEnumerator DefenseRoutine()
    {
        canMove = false;
        if (healthSystem) healthSystem.isDefending = true;
        animator.SetBool(khienTankHash, true);
        rb.linearVelocity = Vector2.zero; // Dừng hoàn toàn

        yield return new WaitForSeconds(defenseDuration);

        if (healthSystem != null && healthSystem.currentHearts > 0)
        {
            animator.SetBool(khienTankHash, false);
            canMove = true;
            healthSystem.isDefending = false;
        }
    }

    private void OnDeath()
    {
        canMove = false;
        StopAllCoroutines();
        animator.SetTrigger(dieHash);

        rb.gravityScale = fallGravityScale;
        rb.linearVelocity = new Vector2(0f, 0f);

        var col = GetComponent<Collider2D>();
        if (col) col.enabled = false;

        StartCoroutine(DestroyAfter(destroyDelay));
    }

    private IEnumerator DestroyAfter(float delay)
    {
        yield return new WaitForSeconds(delay);
        Destroy(gameObject);
    }

    void OnDisable()
    {
        if (healthSystem != null)
        {
            healthSystem.OnTakeDamage -= EnterDefenseState;
            healthSystem.OnDied -= OnDeath;
        }
    }
}
