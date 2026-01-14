using System.Collections;
using UnityEngine;

public class MiniSlimeAI : MonoBehaviour
{
    [Header("Refs")]
    public Animator animator;                 // Animator ở ROOT
    public Rigidbody2D rb;                    // Rigidbody2D (Kinematic) ở ROOT
    public Transform player;                  // Transform Player
    public MiniSlimeAttackRelay attackRelay;  // Relay ở ROOT

    [Header("Flip (không cần GFX)")]
    [Tooltip("Để trống = flip ngay chính ROOT.")]
    public Transform flipTarget;
    [Tooltip("TRUE: scale.x > 0 = nhìn PHẢI. FALSE: scale.x > 0 = nhìn TRÁI (nếu art quay ngược).")]
    public bool spriteLooksRightWhenScalePositive = true;

    Vector3 _baseScale;   // độ lớn gốc (abs)
    bool facingRight = true;               // trạng thái hướng logic
    public bool FacingRight => facingRight;

    [Header("Attack")]
    public bool useAnimationEvents = true;    // false = dùng cửa sổ thời gian
    public float attackActiveTime = 0.25f;    // chỉ dùng khi không có Event
    public float detectRange = 6f;            // phát hiện
    public float attackRange = 3.2f;          // dừng để tấn công
    public float attackCooldown = 1.4f;
    [Tooltip("Chỉ cho phép tấn công khi Player đang ở phía trước (đúng hướng quay).")]
    public bool requireFacingToAttack = true;
    public float attackBuffer = 0.15f;        // nới nhẹ mép tầm đánh

    [Header("Di chuyển")]
    public bool canMove = false;              // để OFF
    [Tooltip("Đứng yên, nhưng khi phát hiện thì dí tới attackRange.")]
    public bool chaseOnDetect = true;
    public float moveSpeed = 1.6f;

    [Header("Agro")]
    public float forgetSeconds = 2.5f;        // thời gian còn nhớ mục tiêu sau khi rời detectRange
    float agroT;
    float cd;

    void Awake()
    {
        if (!flipTarget) flipTarget = transform; // không GFX → flip root

        // Lưu độ lớn gốc (giữ nguyên size, chỉ đổi dấu trục X)
        _baseScale = flipTarget.localScale;
        _baseScale.x = Mathf.Abs(_baseScale.x);

        // Suy ra facing ban đầu từ scale hiện tại + cực hướng
        float signed = flipTarget.localScale.x;
        if (!spriteLooksRightWhenScalePositive) signed = -signed; // art mặc định quay trái
        facingRight = signed >= 0f;

        ApplyScaleFromFacing();
    }

    void Update()
    {
        if (!player) return;

        if (cd > 0f) cd -= Time.deltaTime;
        if (agroT > 0f) agroT -= Time.deltaTime;

        float dx = player.position.x - transform.position.x;
        float dist = Mathf.Abs(dx);

        // vào vùng phát hiện → gia hạn agro
        if (dist <= detectRange) agroT = forgetSeconds;

        // Chỉ dí khi đang agro (không patrol thường trực)
        bool shouldChase =
            (canMove && dist > attackRange) ||
            (!canMove && chaseOnDetect && agroT > 0f && dist > attackRange);

        if (shouldChase) MoveToward(dx);

        // ----- QUYẾT ĐỊNH TẤN CÔNG: quay xong là đánh NGAY -----
        bool inAttack = dist <= (attackRange + attackBuffer);
        bool playerOnRight = dx > 0f;
        bool facingOk = !requireFacingToAttack || (playerOnRight == facingRight);

        if (agroT > 0f && cd <= 0f && inAttack)
        {
            // Nếu đang nhìn sai phía → quay ngay
            if (!facingOk)
            {
                Face(dx);
                facingOk = !requireFacingToAttack || ((dx > 0f) == facingRight);
            }

            // Sau khi quay đúng phía → tấn công TRONG CÙNG FRAME
            if (facingOk)
            {
                cd = attackCooldown;
                animator?.SetTrigger("AttackTrig");
                if (!useAnimationEvents) StartCoroutine(CoArmWindow());
            }
        }
        else
        {
            // Ngoài khung tấn công: vẫn quay cho đúng hướng để lần tới bắn chuẩn
            if (agroT > 0f && !facingOk) Face(dx);
        }
    }

    void MoveToward(float dx)
    {
        float dir = Mathf.Sign(dx);
    Face(dx);

    // Khoảng cách còn thiếu để chạm mép tầm đánh
    float gap = Mathf.Max(0f, Mathf.Abs(dx) - attackRange);
    if (gap <= 0f) return;

    float step = moveSpeed * Time.deltaTime;

    // Tránh vượt mép: đi đúng bằng min(step, gap - nửa buffer)
    float targetStep = Mathf.Max(0f, Mathf.Min(step, gap - (attackBuffer * 0.5f)));

    if (targetStep > 0f)
        transform.Translate(Vector3.right * dir * targetStep, Space.Self);
    }

    void Face(float dx)
    {
        if (dx == 0f) return;
        bool wantRight = dx > 0f;
        if (wantRight == facingRight) return;

        facingRight = wantRight;
        ApplyScaleFromFacing();
    }

    void ApplyScaleFromFacing()
    {
        float sign = facingRight ? 1f : -1f;
        if (!spriteLooksRightWhenScalePositive) sign = -sign; // đảo nếu art mặc định quay trái
        flipTarget.localScale = new Vector3(_baseScale.x * sign, _baseScale.y, _baseScale.z);
    }

    IEnumerator CoArmWindow()
    {
        attackRelay?.AttackOn();
        yield return new WaitForSeconds(attackActiveTime);
        attackRelay?.AttackOff();
    }

    // Cho phép gọi trực tiếp từ Animation Event
    public void AttackOn()  => attackRelay?.AttackOn();
    public void AttackOff() => attackRelay?.AttackOff();

    // Vẽ gizmo tầm phát hiện/đánh để dễ canh
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
