using UnityEngine;

public class FrogV2 : MonoBehaviour
{
    [Header("Thiết lập Điểm Đuổi (MỚI)")]
    [Tooltip("Điểm trung tâm của khu vực đuổi.")]
    [SerializeField] private Transform chaseOriginPoint;
    [Tooltip("Bán kính Player đi vào để KÍCH HOẠT quái đuổi.")]
    [SerializeField] private float chaseRadius = 10f;

    // BIẾN MỚI ĐỂ CHỐNG GIẬT (FLICKERING)
    [Tooltip("Bán kính Player phải VƯỢT QUA để DỪNG đuổi. (Phải lớn hơn Chase Radius)")]
    [SerializeField] private float stopChaseRadius = 11f;

    [Header("Thiết lập Quái")]
    [SerializeField] private float escapeSpeed = 5f;
    [SerializeField] private Rigidbody2D rb;
    [Tooltip("Phạm vi 'chết' theo chiều ngang. Nếu Player ở trong khoảng này (so với quái), quái sẽ không di chuyển ngang.")]
    [SerializeField] private float horizontalDeadZone = 0.1f;

    [Header("Animation")]
    [SerializeField] private Animator animator;
    private int dieHash, walkHash;

    [Header("Tham chiếu")]
    private Transform playerTransform;
    private bool isEscaping = false;
    private const string PLAYER_TAG = "Player";


    private void Start()
    {
        dieHash = Animator.StringToHash("Die");
        walkHash = Animator.StringToHash("chay");

        if (chaseOriginPoint == null)
        {
            Debug.LogError("Bạn chưa gán 'Chase Origin Point' cho " + this.name, this.gameObject);
        }

        // Tự động kiểm tra để đảm bảo logic Vùng Đệm hoạt động
        if (stopChaseRadius <= chaseRadius)
        {
            Debug.LogWarning("Stop Chase Radius nên LỚN HƠN Chase Radius. Đang tự động tăng thêm 1.", this.gameObject);
            stopChaseRadius = chaseRadius + 1f;
        }
    }

    private void Update()
    {
        if (playerTransform == null)
        {
            FindPlayerDynamically();
            if (playerTransform == null)
            {
                if (isEscaping) FinishEscape();
                return;
            }
        }

        if (chaseOriginPoint == null)
        {
            if (isEscaping) FinishEscape();
            return;
        }

        float distanceToPlayer = Vector2.Distance(chaseOriginPoint.position, playerTransform.position);

        // ==================================================
        // LOGIC MỚI VỚI VÙNG ĐỆM (HYSTERESIS)
        // ==================================================
        if (distanceToPlayer <= chaseRadius)
        {
            // 1. Nếu Player đi vào VÒNG TRONG (10) -> Luôn luôn đuổi
            // ActivateEscape();
            animator.SetBool(walkHash, true);
            MoveTowardsPlayer();
        }
        else if (distanceToPlayer > stopChaseRadius)
        {
            // 2. Nếu Player đi ra VÒNG NGOÀI (11) -> Luôn luôn dừng
            if (isEscaping)
            {
                FinishEscape();
                animator.SetBool(walkHash, false);
            }
        }
        // 3. Nếu Player ở giữa (từ 10 đến 11) -> Giữ nguyên trạng thái (không gọi hàm gì cả)
        // (Nếu đang đuổi thì tiếp tục đuổi, nếu đang dừng thì tiếp tục dừng)
    }

    // private void FixedUpdate()
    // {
    //     if (!isEscaping) return;
    //     if (isEscaping && playerTransform != null)
    //     {
    //         MoveTowardsPlayer();
    //     }
    // }

    private void FindPlayerDynamically()
    {
        GameObject player = GameObject.FindGameObjectWithTag(PLAYER_TAG);
        if (player != null)
            playerTransform = player.transform;
    }

    /// <summary>
    /// Di chuyển VÀ XOAY MẶT về phía người chơi
    /// </summary>
    private void MoveTowardsPlayer()
    {
        float directionX = playerTransform.position.x - transform.position.x;
        float newVelocityX;

        // KIỂM TRA DEAD ZONE (chống giật khi ở trên đầu)
        if (Mathf.Abs(directionX) > horizontalDeadZone)
        {
            newVelocityX = Mathf.Sign(directionX) * escapeSpeed;

            // Logic lật sprite khi đuổi
            float correctedFlipFactor = -Mathf.Sign(directionX);
            transform.localScale = new Vector3(
                Mathf.Abs(transform.localScale.x) * correctedFlipFactor,
                transform.localScale.y,
                transform.localScale.z
            );
        }
        else
        {
            newVelocityX = 0; // Đứng yên nếu Player ở trên đầu
        }

        rb.linearVelocity = new Vector2(newVelocityX, rb.linearVelocity.y);
    }

    // ==========================================================
    // CÁC HÀM CHO ANIMATOR
    // ==========================================================

    private void ActivateEscape()
    {
        if (isEscaping) return;

        // animator.SetBool(walkHash, true);
        isEscaping = true;
    }

    /// <summary>
    /// Dừng đuổi (ĐÃ XÓA LOGIC LẬT SPRITE)
    /// </summary>
    private void FinishEscape()
    {
        if (!isEscaping) return;

        isEscaping = false;
        // animator.SetBool(walkHash, false);

        // if (rb.bodyType == RigidbodyType2D.Dynamic)
        // {
        //     rb.linearVelocity = new Vector2(0, rb.linearVelocity.y); // Dừng di chuyển ngang
        // }
    }

    // ==========================================================

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(PLAYER_TAG))
        {
            Die();
        }
    }

    private void Die()
    {
        animator.SetBool(walkHash, false);
        animator.SetTrigger(dieHash);
        FinishEscape(); // Gọi hàm dừng
        rb.linearVelocity = Vector2.zero;
        rb.isKinematic = true;
        GetComponent<Collider2D>().enabled = false;
        this.enabled = false;
    }
}