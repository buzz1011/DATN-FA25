using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class SpikePatrol : MonoBehaviour
{
    [Header("Patrol Settings")]
    public float moveSpeed = 2f;
    public Transform leftLimit;
    public Transform rightLimit;

    [Header("Player Detection")]
    public Transform player;
    public float detectionRadius = 6f;
    public float stopChaseDistance = 8f;
    public float attackRange = 3.5f;

    [Header("Attack Settings")]
    public float attackCooldown = 2f;
    private float nextAttackTime;
    public GameObject projectilePrefab;
    public Transform firePoint;

    [Header("Animation")]
    public string moveBool = "isMoving";
    public string attackTrigger = "Attack";

    private Rigidbody2D rb;
    private Animator anim;
    private bool movingRight = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    void Update()
    {
        if (!player)
        {
            Patrol();
            return;
        }

        float dist = Vector2.Distance(transform.position, player.position);

        // Player quá xa => về tuần tra
        if (dist > stopChaseDistance)
        {
            Patrol();
            return;
        }

        // Trong vùng tấn công => Attack (nhưng kiểm tra khoảng cách tối thiểu)
        if (dist <= attackRange)
        {
            Attack();
        }
        // Trong vùng phát hiện nhưng ngoài vùng tấn công => Chase
        else if (dist <= detectionRadius)
        {
            ChasePlayer();
        }
        else
        {
            Patrol();
        }
    }

    // ✅ Attack nhưng không đứng quá gần
    void Attack()
    {
        // Giữ cự ly chuẩn
        float dist = Vector2.Distance(transform.position, player.position);
        if (dist < attackRange * 0.7f)
        {
            ChasePlayer();
            return;
        }

        rb.linearVelocity = Vector2.zero;
        anim.SetBool(moveBool, false);

        FacePlayer();

        if (Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + attackCooldown;
            anim.SetTrigger(attackTrigger);
            Invoke(nameof(ShootProjectile), 0.35f); // delay khớp animation
        }
    }

    void ShootProjectile()
    {
        if (!projectilePrefab || !firePoint) return;

        GameObject proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);

        Vector2 dir = (player.position - firePoint.position).normalized;
        var rbProj = proj.GetComponent<Rigidbody2D>();
        rbProj.linearVelocity = dir * 7f;

        // Gán owner để tránh tự bắn chính mình
        if (proj.TryGetComponent(out SpikeProjectile bullet))
            bullet.owner = this.gameObject;

        Destroy(proj, 4f);
    }

    void ChasePlayer()
    {
        anim.SetBool(moveBool, true);

        Vector2 dir = (player.position - transform.position).normalized;
        rb.linearVelocity = new Vector2(dir.x * moveSpeed, rb.linearVelocity.y);

        FacePlayer();
    }

    void Patrol()
    {
        anim.SetBool(moveBool, true);

        if (movingRight)
        {
            rb.linearVelocity = new Vector2(moveSpeed, rb.linearVelocity.y);
            transform.localScale = new Vector3(1, 1, 1);

            if (transform.position.x >= rightLimit.position.x)
                movingRight = false;
        }
        else
        {
            rb.linearVelocity = new Vector2(-moveSpeed, rb.linearVelocity.y);
            transform.localScale = new Vector3(-1, 1, 1);

            if (transform.position.x <= leftLimit.position.x)
                movingRight = true;
        }
    }

    void FacePlayer()
    {
        if (player.position.x > transform.position.x)
            transform.localScale = new Vector3(1, 1, 1);
        else
            transform.localScale = new Vector3(-1, 1, 1);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow; // detection
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
        Gizmos.color = Color.red; // attack
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
