using UnityEngine;
using System.Collections;

public class ExplodingCrab : MonoBehaviour
{
    [Header("Stats")]
    [Tooltip("Khoảng cách (từ vị trí ban đầu) để phát hiện và đuổi theo Player")]
    public float detectionRange = 10f; // Tầm phát hiện (Cố định quanh StartPos)
    public float stopDistance = 1f;    // Tầm nổ (Tính từ tâm Cua)
    public float warningDistance = 3f; // Tầm cảnh báo (Tính từ tâm Cua)
    public int damage = 1; 

    [Header("Movement Speed")]
    public float minSpeed = 3f; 
    public float maxSpeed = 6f; 

    [Header("Size Settings")]
    public float crabScale = 0.4f; 
    public float explosionRadius = 1.5f; 

    [Header("References")]
    public GameObject explosionVfx;   

    private Transform player;
    private Rigidbody2D rb;
    private Animator anim;
    
    // --- XỬ LÝ NHIỀU RENDER ---
    private SpriteRenderer[] allRenderers;
    
    // --- TRẠNG THÁI (STATE MACHINE) ---
    private enum CrabState { Sleeping, Chasing, Returning }
    private CrabState currentState = CrabState.Sleeping;

    private bool isExploding = false; 
    private bool isWarning = false;
    private bool canMove = false; 
    
    private float currentSpeed;   
    private bool hasDealtDamage = false; 
    private Vector2 startPos; // Vị trí ban đầu (Nhà)

    // Animator Hashes
    private int sleepHash;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        
        allRenderers = GetComponentsInChildren<SpriteRenderer>();
        sleepHash = Animator.StringToHash("slep"); 
    }

    void Start()
    {
        startPos = transform.position; // Ghi nhớ vị trí nhà
        currentSpeed = Random.Range(minSpeed, maxSpeed); 
        
        float direction = transform.localScale.x > 0 ? 1 : -1;
        transform.localScale = new Vector3(direction * crabScale, crabScale, 1);
        
        StartCoroutine(StartDelayRoutine());
    }

    IEnumerator StartDelayRoutine()
    {
        canMove = false; 
        float delay = Random.Range(0.5f, 1.5f);
        yield return new WaitForSeconds(delay);
        canMove = true; 
    }

    void FixedUpdate()
    {
        if (isExploding || !canMove) return;

        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
            else return; 
        }

        // --- CÁC KHOẢNG CÁCH QUAN TRỌNG ---
        // 1. Khoảng cách Cua <-> Player (Dùng cho Nổ/Cảnh báo)
        float distCrabToPlayer = Vector2.Distance(transform.position, player.position);
        
        // 2. Khoảng cách Nhà <-> Player (Dùng cho Phạm vi lãnh thổ - Fixed Range)
        float distHomeToPlayer = Vector2.Distance(startPos, player.position);
        
        // 3. Khoảng cách Cua <-> Nhà (Dùng để kiểm tra đã về đến nơi chưa)
        float distCrabToHome = Vector2.Distance(transform.position, startPos);

        // --- STATE MACHINE LOGIC ---
        switch (currentState)
        {
            case CrabState.Sleeping:
                HandleSleepState(distHomeToPlayer);
                break;
            case CrabState.Chasing:
                HandleChaseState(distCrabToPlayer, distHomeToPlayer);
                break;
            case CrabState.Returning:
                HandleReturnState(distHomeToPlayer, distCrabToHome);
                break;
        }
    }

    // --- CÁC HÀM XỬ LÝ TRẠNG THÁI ---

    void HandleSleepState(float distHomeToPlayer)
    {
        // Logic: Nếu Player bước vào lãnh thổ (tính từ startPos) -> Thức dậy
        if (distHomeToPlayer <= detectionRange)
        {
            WakeUp();
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    void HandleChaseState(float distCrabToPlayer, float distHomeToPlayer)
    {
        // 1. Nếu Player chạy ra khỏi lãnh thổ (tính từ startPos) -> Quay về
        if (distHomeToPlayer > detectionRange)
        {
            currentState = CrabState.Returning;
            StopWarning(); // Tắt cảnh báo nổ
        }
        // 2. Nếu Player ở trong lãnh thổ nhưng lại gần Cua -> Nổ
        else if (distCrabToPlayer <= stopDistance)
        {
            StartDieSequence();
        }
        // 3. Đuổi theo
        else
        {
            // Cảnh báo dựa trên khoảng cách thực tế giữa Cua và Player
            if (distCrabToPlayer <= warningDistance)
            {
                if (!isWarning) StartCoroutine(WarningBlinkRoutine());
            }
            else
            {
                StopWarning();
            }

            MoveToTarget(player.position);
        }
    }

    void HandleReturnState(float distHomeToPlayer, float distCrabToHome)
    {
        // 1. Nếu Player quay lại lãnh thổ -> Đuổi tiếp
        if (distHomeToPlayer <= detectionRange)
        {
            currentState = CrabState.Chasing;
        }
        // 2. Nếu đã về đến nhà (rất gần startPos) -> Ngủ
        else if (distCrabToHome <= 0.1f)
        {
            GoToSleep();
        }
        // 3. Đi về nhà
        else
        {
            MoveToTarget(startPos);
        }
    }

    // --- CÁC HÀM HÀNH ĐỘNG ---

    void WakeUp()
    {
        currentState = CrabState.Chasing;
        anim.SetBool(sleepHash, false); 
    }

    void GoToSleep()
    {
        currentState = CrabState.Sleeping;
        rb.linearVelocity = Vector2.zero;
        transform.position = startPos; // Snap vào vị trí
        anim.SetBool(sleepHash, true); 
        StopWarning();
    }

    void MoveToTarget(Vector2 target)
    {
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        Vector2 dir = (target - (Vector2)transform.position).normalized;
        rb.linearVelocity = new Vector2(dir.x * currentSpeed, rb.linearVelocity.y);
        
        if (dir.x != 0) 
        {
            transform.localScale = new Vector3(-Mathf.Sign(dir.x) * crabScale, crabScale, 1); 
        }
    }

    void StartDieSequence()
    {
        isExploding = true;
        rb.linearVelocity = Vector2.zero; 
        rb.constraints = RigidbodyConstraints2D.FreezeAll; 
        StopWarning(); 
        ResetColor();  
        anim.SetTrigger("Die"); 
    }

    public void CheckExplosionDamage()
    {
        // 1. Kiểm tra khóa: Nếu đã gây damage rồi thì DỪNG NGAY
        if (hasDealtDamage) return;

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius);

        foreach (Collider2D hit in hits)
        {
            if (hit.gameObject == gameObject) continue;

            if (hit.CompareTag("Player"))
            {
                // Cố gắng lấy script máu (thử cả trên object và parent)
                // Lưu ý: Thay 'PlayerHealth' bằng tên script máu thực tế của bạn nếu khác
                var playerHealth = hit.GetComponent("PlayerHealth") as MonoBehaviour; 
                // Fallback nếu bạn dùng interface hoặc tên khác, ở đây mình dùng SendMessage cho an toàn chung
                
                if (playerHealth != null)
                {
                     hit.SendMessage("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);
                     Debug.Log("Trừ máu thành công!");
                     hasDealtDamage = true; 
                     return; 
                }
                else 
                {
                    // Fallback cơ bản
                    hit.SendMessage("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);
                    hasDealtDamage = true;
                    return;
                }
            }
        }
    }

    public void FinishExplosion()
    {
        CheckExplosionDamage(); 

        if (explosionVfx != null)
            Instantiate(explosionVfx, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }

    // --- COROUTINES & VISUALS ---

    IEnumerator WarningBlinkRoutine()
    {
        isWarning = true;
        bool isRed = false;

        while (isWarning)
        {
            isRed = !isRed;
            Color targetColor = isRed ? Color.red : Color.white;

            if (allRenderers != null)
            {
                foreach (var r in allRenderers)
                {
                    if(r != null) r.color = targetColor;
                }
            }

            yield return new WaitForSeconds(0.1f); 
        }
    }

    void StopWarning()
    {
        if (isWarning)
        {
            isWarning = false;
            StopAllCoroutines();
            ResetColor();
        }
    }

    void ResetColor()
    {
        if (allRenderers != null)
        {
            foreach (var r in allRenderers)
            {
                if(r != null) r.color = Color.white;
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        // Vẽ tầm phát hiện (Màu vàng)
        // Nếu đang chạy game, vẽ quanh startPos (cố định)
        // Nếu chưa chạy, vẽ quanh transform (để dễ setup)
        Vector2 center = Application.isPlaying ? startPos : (Vector2)transform.position;
        
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(center, detectionRange); 

        // Vẽ tầm nổ (Màu đỏ - luôn quanh Cua)
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, stopDistance); 

        // Vẽ đường về nhà
        if (Application.isPlaying)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawLine(transform.position, startPos);
        }
    }
}