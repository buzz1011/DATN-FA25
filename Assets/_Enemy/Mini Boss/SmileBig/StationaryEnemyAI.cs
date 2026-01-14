using UnityEngine;
using System.Collections;

public class StationaryEnemyAI : MonoBehaviour
{
    private enum State { Idle, Attack, Hit, Dead }
    private State currentState;

    [Header("Components")]
    [Tooltip("Component Animator của enemy")]
    [SerializeField] private Animator animator;
    [Tooltip("Collider 2D của enemy (để tắt khi chết)")]
    [SerializeField] private Collider2D enemyCollider;

    [Header("Activation & Targeting")]
    [Tooltip("Tag của đối tượng người chơi")]
    [SerializeField] private string playerTag = "Player";
    private Transform playerTransform;
    [Header("Kích hoạt đánh auto or manual")]
    [SerializeField] private bool isActivated = true;

    [Header("Attack Logic")]
    [Tooltip("Phạm vi tấn công của enemy")]
    [SerializeField] private float attackRange = 5f;
    [Tooltip("Thời gian chờ giữa mỗi lần tấn công")]
    [SerializeField] private float attackCooldown = 2f;
    private float timeSinceLastAttack = 0f;

    [Header("Death Logic")]
    [Tooltip("Prefab của quái con sẽ spawn")]
    [SerializeField] private GameObject childMonsterPrefab;
    [Tooltip("Số lượng quái con sẽ spawn")]
    [SerializeField] private int numberOfChildrenToSpawn = 3;

    // THAY ĐỔI 1: Khai báo các biến int để lưu trữ Hash
    private int attackHash;
    private int hitHash;
    private int dieHash;
    // Lưu ý: Chúng ta không cần 'idleHash' vì Idle là trạng thái mặc định
    // mà các animation khác sẽ tự quay về, chứ ta không 'kích hoạt' nó.

    void Start()
    {
        currentState = State.Idle;
        timeSinceLastAttack = attackCooldown;

        GameObject player = GameObject.FindGameObjectWithTag(playerTag);
        if (player != null)
        {
            playerTransform = player.transform;
        }
        else
        {
            Debug.LogError("Không tìm thấy người chơi với tag: " + playerTag);
        }

        if (animator == null) animator = GetComponent<Animator>();
        if (enemyCollider == null) enemyCollider = GetComponent<Collider2D>();

        attackHash = Animator.StringToHash("Attack");
        hitHash = Animator.StringToHash("Hit");
        dieHash = Animator.StringToHash("Die");
    }

    void Update()
    {
        if (currentState == State.Dead || playerTransform == null) return;
        if (currentState == State.Hit) return;
        if (!isActivated) return;

        timeSinceLastAttack += Time.deltaTime;

        if (IsPlayerInAttackRange())
        {
            currentState = State.Attack;
            TryAttack();
        }
        else
        {
            currentState = State.Idle;
        }
    }

    private bool IsPlayerInAttackRange()
    {
        float distanceToPlayer = Vector2.Distance(transform.position, playerTransform.position);
        return distanceToPlayer <= attackRange;
    }

    private void TryAttack()
    {
        if (timeSinceLastAttack >= attackCooldown)
        {
            timeSinceLastAttack = 0f;

            // THAY ĐỔI 3: Sử dụng biến hash thay vì string
            animator.SetTrigger(attackHash);
            Debug.Log(gameObject.name + " tấn công người chơi!");
        }
    }

    public void HandleHit()
    {
        if (currentState == State.Dead) return;

        if (!isActivated)
        {
            isActivated = true;
            Debug.Log(gameObject.name + " đã được kích hoạt!");
        }

        currentState = State.Hit;

        // THAY ĐỔI 4: Sử dụng biến hash thay vì string
        animator.SetTrigger(hitHash);
    }

    public void HandleDeath()
    {
        currentState = State.Dead;

        // THAY ĐỔI 5: Sử dụng biến hash thay vì string
        animator.SetTrigger(dieHash);

        if (enemyCollider != null)
        {
            enemyCollider.enabled = false;
        }

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.isKinematic = true;
        }

        SpawnChildren();
    }

    private void SpawnChildren()
    {
        if (childMonsterPrefab == null)
        {
            Debug.LogWarning("Chưa gán prefab quái con!");
            return;
        }

        for (int i = 0; i < numberOfChildrenToSpawn; i++)
        {
            Vector2 spawnPos = (Vector2)transform.position + Random.insideUnitCircle * 0.5f;
            Instantiate(childMonsterPrefab, spawnPos, Quaternion.identity);
        }
    }

    // --- Các hàm Animation Event (Giữ nguyên) ---

    public void OnHitAnimationFinished()
    {
        currentState = State.Idle;
    }

    public void OnDeathAnimationFinished()
    {
        Destroy(gameObject);
    }

    // --- Debug (Giữ nguyên) ---
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }

    //Kiểm tra vachạm với player
   
}