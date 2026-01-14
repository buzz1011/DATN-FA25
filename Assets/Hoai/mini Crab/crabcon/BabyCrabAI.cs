using UnityEngine;
using System.Collections;

public class BabyCrabAI : MonoBehaviour
{
    [Header("Stats")]
    public float stopDistance = 1f;   
    public float warningDistance = 3f;
    public int damage = 1; 

    [Header("Size Settings")]
    public float crabScale = 0.2f; 
    public float explosionRadius = 1.5f; 

    [Header("References")]
    public GameObject warningIconObj; 
    public GameObject explosionVfx;   

    private Transform player;
    private Rigidbody2D rb;
    private Animator anim;
    
    private bool isExploding = false; 
    private bool isWarning = false;
    private bool canMove = false; 
    private float currentSpeed;   

    // --- BIẾN MỚI QUAN TRỌNG NHẤT ---
    private bool hasDealtDamage = false; // Biến khóa: Đã gây dame chưa?
    // --------------------------------

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        
        if (warningIconObj != null) warningIconObj.SetActive(false);
    }

    void Start()
    {
        currentSpeed = Random.Range(3, 6); 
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

        float dist = Vector2.Distance(transform.position, player.position);

        if (dist <= warningDistance && dist > stopDistance)
        {
            if (!isWarning) StartCoroutine(WarningBlinkRoutine());
        }
        else
        {
            StopWarning();
        }

        if (dist <= stopDistance)
        {
            StartDieSequence();
        }
        else
        {
            MoveToPlayer();
        }
    }

    void MoveToPlayer()
    {
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        Vector2 dir = (player.position - transform.position).normalized;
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
        anim.SetTrigger("Die"); 
    }

    // --- HÀM KIỂM TRA DAMAGE (SỬA LẠI TUYỆT ĐỐI) ---
    public void CheckExplosionDamage()
    {
        // 1. Kiểm tra khóa: Nếu đã gây damage rồi thì DỪNG NGAY, không làm gì nữa
        if (hasDealtDamage) return;

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius);

        foreach (Collider2D hit in hits)
        {
            if (hit.gameObject == gameObject) continue;

            if (hit.CompareTag("Player"))
            {
                var playerHealth = hit.GetComponent<PlayerHealth>();
                if (playerHealth == null) playerHealth = hit.GetComponentInParent<PlayerHealth>();

                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(damage);
                    Debug.Log("Trừ máu thành công!");

                    // 2. KHÓA LẠI NGAY LẬP TỨC
                    // Dù vòng lặp có chạy tiếp hay Animation Event có gọi lại lần nữa
                    // thì dòng 'if (hasDealtDamage) return' ở trên cùng sẽ chặn lại hết.
                    hasDealtDamage = true; 
                    
                    // Thoát luôn cho an toàn
                    return; 
                }
            }
        }
    }

    public void FinishExplosion()
    {
        // Gọi check damage lần cuối để vớt vát nếu Animation Event bị trượt
        // (Nhưng nhờ biến hasDealtDamage, nó sẽ không bao giờ trừ trùng)
        CheckExplosionDamage(); 

        if (explosionVfx != null)
            Instantiate(explosionVfx, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }

    IEnumerator WarningBlinkRoutine()
    {
        isWarning = true;
        while (isWarning)
        {
            if (warningIconObj != null) warningIconObj.SetActive(!warningIconObj.activeSelf);
            yield return new WaitForSeconds(0.1f);
        }
    }

    void StopWarning()
    {
        if (isWarning)
        {
            isWarning = false;
            StopAllCoroutines();
            if (warningIconObj != null) warningIconObj.SetActive(false);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}