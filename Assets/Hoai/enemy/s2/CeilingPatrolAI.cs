using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(EnemyHealth))] // Giả sử bạn có script EnemyHealth này
public class CeilingPatrolAI : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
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
        
        // --- THAY ĐỔI LỚN ---
        // Tắt trọng lực để bám lên trần nhà
        rb.gravityScale = 0f; 
    }

    void OnEnable()
    {
        // Đăng ký event
        if (healthSystem != null)
        {
            healthSystem.OnTakeDamage += EnterDefenseState;
            healthSystem.OnDied += OnDeath;
        }
    }

    void Start()
    {
        // Gán pointA và pointB ở trên trần nhà
        if (pointA == null || pointB == null)
        {
            Debug.LogError("Vui lòng gán Point A và Point B cho " + name, this);
            canMove = false;
            return;
        }
        
        // Gợi ý: Bạn có thể lật sprite Y = -1 
        // trong Prefab để nó trông ngược
        // transform.localScale = new Vector3(transform.localScale.x, -transform.localScale.y, transform.localScale.z);

        currentTarget = pointA;
        khienTankHash = Animator.StringToHash("khien");
        dieHash = Animator.StringToHash("die");
    }

    void FixedUpdate()
    {
        if (canMove)
            PatrolByVelocity();
        else
            HoldHorizontalOnly(); // Dừng ngang (và cũng không rơi)
    }
    
    // --- CÁC HÀM CŨ GIỮ NGUYÊN ---
    // (Knockback, Defense, v.v...)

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

    private void PatrolByVelocity()
    {
        var target = currentTarget != null ? currentTarget : pointA;
        float dx = target.position.x - rb.position.x;
        float dir = Mathf.Sign(dx);

        float targetScaleX = (dir > 0f) ? -1f : 1f;
        if (transform.localScale.x != targetScaleX)
        {
            transform.localScale = new Vector3(targetScaleX, transform.localScale.y, transform.localScale.z);
        }

        // --- THAY ĐỔI NHỎ ---
        // Di chuyển ngang, và không có vận tốc Y
        rb.linearVelocity = new Vector2(speed * dir, 0f); 

        if (Mathf.Abs(dx) < 0.1f)
            currentTarget = (target == pointA) ? pointB : pointA;
    }

    private void HoldHorizontalOnly()
    {
        // --- THAY ĐỔI NHỎ ---
        // Dừng hoàn toàn (vì không có trọng lực)
        // Nếu đang chết, OnDeath() sẽ bật trọng lực
        if (rb.gravityScale == 0)
        {
            rb.linearVelocity = Vector2.zero;
        }
        else
        {
            // Nếu đang chết (trọng lực đã bật), chỉ giữ X, để Y rơi
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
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

        // --- THAY ĐỔI NHỎ ---
        rb.linearVelocity = Vector2.zero; // Dừng hoàn toàn

        yield return new WaitForSeconds(defenseDuration);

        if (healthSystem != null && healthSystem.currentHearts > 0)
        {
            animator.SetBool(khienTankHash, false);
            canMove = true;
            healthSystem.isDefending = false;
        }
    }

    // --- HÀM ON DEATH ĐÃ SỬA ---
    private void OnDeath()
    {
        canMove = false;
        StopAllCoroutines(); 
        animator.SetTrigger(dieHash);

        // --- THAY ĐỔI LỚN ---
        // BẬT LẠI TRỌNG LỰC ĐỂ RƠI XUỐNG
        rb.gravityScale = fallGravityScale;
        rb.linearVelocity = new Vector2(0f, 0f); // Dừng ngang, bắt đầu rơi

        // Tắt collider để không cản đường
        var col = GetComponent<Collider2D>();
        if (col) col.enabled = false;

        // Bắt đầu đếm ngược để tự hủy
        StartCoroutine(DestroyAfter(destroyDelay));
    }

    /// <summary>
    // Hàm mới để hủy đối tượng sau 2 giây
    /// </summary>
    private IEnumerator DestroyAfter(float delay)
    {
        yield return new WaitForSeconds(delay);
        Destroy(gameObject);
    }

    void OnDisable()
    {
        // Hủy đăng ký event
        if (healthSystem != null)
        {
            healthSystem.OnTakeDamage -= EnterDefenseState;
            healthSystem.OnDied -= OnDeath;
        }
    }
}