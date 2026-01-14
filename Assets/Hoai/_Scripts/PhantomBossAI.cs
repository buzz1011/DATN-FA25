using UnityEngine;
using System.Collections;

public class SimplePhantomBoss : MonoBehaviour
{
    [Header("1. Cài đặt Dịch chuyển")]
    public Transform[] teleportPoints;
    public float hiddenTime = 1.0f;

    [Header("2. Cài đặt Tấn công")]
    public float waitBeforeAttack = 0.5f;
    public float dashSpeed = 25f;
    public float dashDuration = 0.3f;

    [Header("3. Cài đặt Lùi (Retreat)")]
    public float retreatSpeed = 10f;
    public float retreatDuration = 0.5f;

    [Header("Components")]
    private Rigidbody2D rb;
    // private Animator anim;
    private Transform player;
    
    // [QUAN TRỌNG] Dùng mảng để chứa tất cả hình ảnh và collider
    private Renderer[] allRenderers; 
    private Collider2D[] allColliders; // [MỚI]

    private bool isDead = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        // anim = GetComponent<Animator>();

        // 1. Tự động tìm hết các hình ảnh (ở boss và các con)
        allRenderers = GetComponentsInChildren<Renderer>();

        // 2. Tự động tìm hết các collider (ở boss và các con)
        allColliders = GetComponentsInChildren<Collider2D>(); // [MỚI]

        // Kiểm tra lỗi để báo
        if (allRenderers.Length == 0) Debug.LogWarning("Boss chưa có hình ảnh (Sprite/Mesh)!");
        if (allColliders.Length == 0) Debug.LogError("Boss chưa có Collider nào! Hãy thêm BoxCollider2D hoặc CapsuleCollider2D.");

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;

        if (teleportPoints.Length == 0)
        {
            Debug.LogError("CHƯA GÁN ĐIỂM DỊCH CHUYỂN!");
            return;
        }

        StartCoroutine(BossPattern());
    }

    void Update()
    {
        // Lấy trạng thái hiển thị của renderer đầu tiên để quyết định lật mặt
        if (allRenderers.Length > 0 && allRenderers[0].enabled && player != null)
        {
            Flip();
        }
    }

    // Hàm bật/tắt toàn bộ Boss (cả hình lẫn va chạm)
    void SetBossActive(bool isActive)
    {
        // Bật/tắt hình ảnh
        foreach (Renderer r in allRenderers)
        {
            r.enabled = isActive;
        }

        // Bật/tắt va chạm
        foreach (Collider2D c in allColliders)
        {
            c.enabled = isActive;
        }
    }

    IEnumerator BossPattern()
    {
        yield return new WaitForSeconds(1f);

        while (!isDead)
        {
            // --- BƯỚC 1: BIẾN MẤT ---
            SetBossActive(false); // Tắt hình + Tắt va chạm
            
            int randomIndex = Random.Range(0, teleportPoints.Length);
            transform.position = teleportPoints[randomIndex].position;
            rb.linearVelocity = Vector2.zero;

            yield return new WaitForSeconds(hiddenTime);


            // --- BƯỚC 2: XUẤT HIỆN ---
            SetBossActive(true); // Bật hình + Bật va chạm
            
            // if(anim) anim.SetTrigger("Idle");
            
            yield return new WaitForSeconds(waitBeforeAttack);


            // --- BƯỚC 3: TẤN CÔNG ---
            if (player != null)
            {
                // if(anim) anim.SetTrigger("Attack");

                Vector2 direction = (player.position - transform.position).normalized;
                rb.linearVelocity = direction * dashSpeed;

                yield return new WaitForSeconds(dashDuration);
                rb.linearVelocity = Vector2.zero; 
            }


            // --- BƯỚC 4: LÙI RA ---
            if (player != null)
            {
                // if(anim) anim.SetTrigger("Idle");

                Vector2 retreatDir = (transform.position - player.position).normalized;
                rb.linearVelocity = retreatDir * retreatSpeed;

                yield return new WaitForSeconds(retreatDuration);
                rb.linearVelocity = Vector2.zero;
            }

            yield return new WaitForSeconds(0.5f);
        }
    }

    void Flip()
    {
        if (transform.position.x < player.position.x)
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, 1);
        else
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, 1);
    }
}