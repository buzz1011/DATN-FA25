using UnityEngine;

public class CrabControl : MonoBehaviour
{
    [Header("Crab Movement")]
    [SerializeField] private float crabSpeed = 2f;
    [SerializeField] private float patrolRadius = 5f;
    [SerializeField] private float returnRange = 10f;

    [Header("Crab Combat")]
    [SerializeField] private float detectRange = 5f;
    [SerializeField] private float attackRange = 3f;
    [SerializeField] private float attackCooldown = 2f;

    [Header("Crab Defense")]
    [SerializeField] private float defenseDuration = 5f; 

    [Header("References")]
    public Transform playerTarget;
    private Rigidbody2D crabRb;
    private Animator crabAnim;
    
    // States
    private Vector2 startPos;
    private float lastAttackTime;
    private bool isReturningToNest = false;

    // Defense State
    private bool isDefending = false;
    private float defenseTimer = 0f;

    // Animation Hashes
    private int crabMoveHash;
    private int crabAttackHash;
    private int crabKoHash; 

    void Awake()
    {
        crabRb = GetComponent<Rigidbody2D>();
        crabAnim = GetComponent<Animator>();

        crabMoveHash = Animator.StringToHash("isCrabMoving");
        crabAttackHash = Animator.StringToHash("crabAttack");
        crabKoHash = Animator.StringToHash("crabKo");
    }

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        // 1. NẾU ĐANG THỦ
        if (isDefending)
        {
            HandleDefenseLogic();
            return; 
        }

        // 2. LOGIC AI BÌNH THƯỜNG
        if (playerTarget == null || !playerTarget.gameObject.activeInHierarchy)
        {
            FindPlayer();
            if (!isReturningToNest) PatrolArea();
            else ReturnToNest();
            return;
        }

        float distToPlayer = Vector2.Distance(transform.position, playerTarget.position);
        float distToNest = Vector2.Distance(transform.position, startPos);

        if (distToNest > returnRange) isReturningToNest = true;

        if (isReturningToNest)
        {
            ReturnToNest();
            if (distToNest < 0.5f) isReturningToNest = false;
            return;
        }

        if (distToPlayer <= detectRange || (distToPlayer <= returnRange && distToPlayer > attackRange))
        {
            if (distToPlayer < attackRange)
            {
                StopCrab();
                if (Time.time >= lastAttackTime + attackCooldown)
                {
                    CrabAttack();
                }
            }
            else
            {
                MoveCrab(playerTarget.position);
            }
        }
        else
        {
            PatrolArea();
        }
    }

    // ================= XỬ LÝ TRIGGER (MƯỢT HƠN) =================

    // Dùng Trigger thay vì Collision để tránh va chạm vật lý giật cục
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Chỉ bật thủ nếu chưa thủ
            if (!isDefending) 
            {
                EnterDefenseState();
            }
        }
    }

    // Nếu Player đứng yên trong vùng Trigger của cua
    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Reset thời gian liên tục để cua không tỉnh lại khi player còn đứng đó
            defenseTimer = defenseDuration;
        }
    }

    void EnterDefenseState()
    {
        isDefending = true;
        defenseTimer = defenseDuration; 

        StopCrab();
        
        // Bật animation thủ
        crabAnim.SetBool(crabKoHash, true);
    }

    void HandleDefenseLogic()
    {
        defenseTimer -= Time.deltaTime;
        
        // Khi dùng Trigger, Cua không bị Player đẩy đi nên chỉ cần đứng yên là được
        crabRb.linearVelocity = Vector2.zero; 

        if (defenseTimer <= 0)
        {
            isDefending = false;
            crabAnim.SetBool(crabKoHash, false); 
        }
    }

    // ================= CÁC HÀM CŨ GIỮ NGUYÊN =================

    void PatrolArea()
    {
        float x = startPos.x + Mathf.PingPong(Time.time * crabSpeed, patrolRadius * 2) - patrolRadius;
        MoveCrab(new Vector2(x, transform.position.y));
    }

    void ReturnToNest()
    {
        MoveCrab(startPos);
    }

    void MoveCrab(Vector2 target)
    {
        crabAnim.SetBool(crabMoveHash, true);
        Vector2 direction = (target - (Vector2)transform.position).normalized;
        crabRb.linearVelocity = new Vector2(direction.x * crabSpeed, crabRb.linearVelocity.y);
        FaceDirection(target.x - transform.position.x);
    }

    void StopCrab()
    {
        crabRb.linearVelocity = Vector2.zero;
        crabAnim.SetBool(crabMoveHash, false);
    }

    void CrabAttack()
    {
        lastAttackTime = Time.time;
        crabAnim.SetTrigger(crabAttackHash);
    }

    void FindPlayer()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) playerTarget = p.transform;
    }

    void FaceDirection(float direction)
    {
        if (direction > 0.1f) transform.localScale = new Vector3(1, 1, 1);
        else if (direction < -0.1f) transform.localScale = new Vector3(-1, 1, 1);
    }
}