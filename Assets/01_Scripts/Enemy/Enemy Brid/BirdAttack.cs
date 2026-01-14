using UnityEngine;
using System.Collections;

public class BirdAttack : MonoBehaviour
{
    // --- References ---
    public Transform player;
    public BirdPatrol patrol;
    public Rigidbody2D rb;
    public Animator anim;
    public BoxCollider2D hitbox;

    // --- Hunter Behavior Config ---
    [Header("Hunter Settings")]
    [Header("Phạm vi tấn công ")]
    public float detectionRange = 12f;   // Phát hiện tấn công
    [Header("Tốc độ di khi lao xuống")]
    public float diveSpeed = 20f;        // Lao xuống nhanh
    [Header("Tốc độ di khi bay qua")]
    public float flyThroughSpeed = 14f;  // Bay xuyên ngang qua player
    [Header("Tốc độ di khi rise")]
    public float riseSpeed = 16f;        // Bay lên mượt
    [Header("Điểm chim lao xuống thấp hơn player")]
    public float diveDepthOffset = 1f;   // Điểm dive thấp hơn player
    [Header("Khoảng cách bay ngang trước khi bay lên")]
    public float passHorizontalDistance = 2.3f; // Bay ngang trước khi rise
    [Header("Độ cong khi bay lên")]
    public float riseCurveStrength = 0.25f; // Bo cong đường rise
    [Header("Thời gian hồi chiêu sau khi tấn công")]
    public float cooldown = 2f;          // Hồi chiêu
    [Header("Độ cao trả về khi kết thúc tấn công")]
    
    public float patrolHeightReturnBoost = 3f; // Trả về cao hơn để không chạm đất

    // --- State ---
    bool diving = false;
    bool flyingThrough = false;
    bool rising = false;
    bool cooling = false;

    bool lockFacing = false;
    bool passedPlayer = false;

    // Target points
    Vector2 diveTarget;    // Điểm B
    Vector2 flyThroughTarget; // Điểm B2
    Vector2 riseTarget;    // Điểm C gần patrol

    void Update()
    {
        if (!player)
        {
            GameObject obj = GameObject.FindGameObjectWithTag("Player");
            if (obj != null)
                player = obj.transform;
        }

        // Nếu đang attack hoặc cooldown hoặc chưa quay về patrol thì KHÔNG được tấn công
        if (!patrol.enabled || cooling || diving || rising || flyingThrough)
            return;

        float dist = Vector2.Distance(transform.position, player.position);

        // Chỉ tấn công khi đang ở patrol và player trong range
        if (dist <= detectionRange)
        {
            StartDive();
        }
    }

    void FixedUpdate()
    {
        if (diving)
        {
            MoveToward(diveTarget, diveSpeed);

            // Đã vượt qua player → chuyển sang bay ngang
            if (!passedPlayer && transform.position.y <= diveTarget.y)
            {
                passedPlayer = true;
                anim.SetBool("Fly", true);
                anim.SetBool("Attack", false);
                StartFlyThrough();
            }
        }
        else if (flyingThrough)
        {
            MoveToward(flyThroughTarget, flyThroughSpeed);

            if (Vector2.Distance(transform.position, flyThroughTarget) < 0.35f)
            {
                StartRise();
            }
        }
        else if (rising)
        {
            RiseMovement();

            if (Vector2.Distance(transform.position, riseTarget) < 0.4f)
            {
                FinishAttack();
            }
        }
    }

    // --- A → B Dive ---
    void StartDive()
    {
        patrol.enabled = false;
        passedPlayer = false;
        cooling = true;

        diving = true;
        flyingThrough = false;
        rising = false;
        lockFacing = true;

        diveTarget = new Vector2(player.position.x, player.position.y - diveDepthOffset);

        anim.SetBool("Fly", false);
        anim.SetBool("Attack", true);

        Face(diveTarget);
        hitbox.enabled = false;
    }

    // --- B → B2 Fly Through ---
    void StartFlyThrough()
    {
        diving = false;
        flyingThrough = true;

        float direction = Mathf.Sign(transform.position.x - player.position.x); 
        flyThroughTarget = new Vector2(
            transform.position.x + (direction * passHorizontalDistance),
            transform.position.y
        );
    }

    // --- B2 → C Rise ---
    void StartRise()
    {
        flyingThrough = false;
        rising = true;
        hitbox.enabled = false;

        anim.SetBool("Attack", true);
        anim.SetBool("Fly", false);

        float flipX = transform.localScale.x;
        float angleZ = flipX > 0 ? -70f : 70f;
        transform.rotation = Quaternion.Euler(0, 0, angleZ);

        Vector2 patrolDir = (patrol.GetCurrentPatrolPoint() - (Vector2)transform.position).normalized;
        riseTarget = (Vector2)transform.position +
                     patrolDir * 4f +
                     new Vector2(0, patrolHeightReturnBoost);

        Face(riseTarget);
    }

    // --- Smooth Rise Movement ---
    void RiseMovement()
    {
        Vector2 dir = (riseTarget - (Vector2)transform.position).normalized;
        dir.y += riseCurveStrength; // Tạo đường cong

        rb.linearVelocity = dir.normalized * riseSpeed;
    }

    // --- Done Attack ---
    void FinishAttack()
    {
        rising = false;
        lockFacing = false;
        rb.linearVelocity = Vector2.zero;
        transform.rotation = Quaternion.identity;

        anim.SetBool("Attack", false);
        anim.SetBool("Fly", true);

        patrol.ReturnToPatrol(riseTarget);
        patrol.enabled = true;
        hitbox.enabled = true;

        StartCoroutine(CooldownRoutine());
    }

    IEnumerator CooldownRoutine()
    {
        yield return new WaitForSeconds(cooldown);
        cooling = false;
    }

    // --- Utilities ---
    void MoveToward(Vector2 target, float speed)
    {
        Vector2 dir = (target - (Vector2)transform.position).normalized;
        rb.linearVelocity = dir * speed;
    }

    void Face(Vector2 target)
    {
        bool goRight = target.x > transform.position.x;
        transform.localScale = new Vector3(goRight ? -1 : 1, 1, 1);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}
