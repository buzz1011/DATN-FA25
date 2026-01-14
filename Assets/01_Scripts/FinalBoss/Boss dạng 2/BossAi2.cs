using UnityEngine;
using System.Collections;

public class BossAi2 : MonoBehaviour
{
    [Header("Player")]
    public Transform player;

    [Header("Ranges")]
    public float detectRange = 12f;
    public float stopDistance = 2.5f;

    [Header("Movement")]
    public float moveSpeed = 4f;

    [Header("Attack Settings")]
    public float attack1Cooldown = 1.5f;
    public float attack2Cooldown = 2f;
    public float attack2FaceTime = 1f;

    [Header("Point A & B")]
    public Transform pointA;
    public Transform pointB;

    [Header("Dash To Player")]
    public float dashSpeed = 12f;
    public float dashDuration = 0.5f;
    public float delayBeforeDash = 0.3f;

    [Header("Attack 4")]
    public float attack4Duration = 4f;
    public float attack4JumpHeight = 2f;
    public float attack4JumpDuration = 0.6f;

    [Header("Components")]
    public Animator animator;

    private bool isAttacking = false;
    private Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale;
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (isAttacking)
        {
            SetRunning(false);
            return;
        }

        if (distance > detectRange)
        {
            SetRunning(false);
            return;
        }

        if (distance <= stopDistance)
        {
            SetRunning(false);

            if (!isAttacking)
                StartCoroutine(AttackCombo());

            return;
        }

        MoveToPlayer();
    }

    void MoveToPlayer()
    {
        FacePlayer();

        Vector3 dir = (player.position - transform.position).normalized;
        dir.y = 0;

        transform.position += dir * moveSpeed * Time.deltaTime;
        SetRunning(true);
    }

    // ================================
    // ATTACK COMBO FULL
    // ================================
    IEnumerator AttackCombo()
    {
        isAttacking = true;

        // --- Attack 1 ---
        animator.Play("Attack1");
        yield return new WaitForSeconds(attack1Cooldown);

        // --- Attack 2 ---
        animator.Play("Attack2");
        yield return StartCoroutine(FacePlayerDuringAttack2());
        yield return new WaitForSeconds(attack2Cooldown - attack2FaceTime);
        animator.Play("Idle");
        yield return null;

        // --- Jump → Point A ---
        yield return StartCoroutine(JumpToPoint(pointA));
        animator.Play("Attack3");
        yield return new WaitForSeconds(delayBeforeDash);
        yield return StartCoroutine(DashToPlayer());

        // --- Jump → Point B ---
        yield return StartCoroutine(JumpToPoint(pointB));
        animator.Play("Attack3");
        yield return new WaitForSeconds(delayBeforeDash);
        yield return StartCoroutine(DashToPlayer());

        // --- Attack 4 ---
        animator.Play("Attack4");
        yield return new WaitForSeconds(attack4Duration);

        // --- Nhảy thẳng tới Player ---
        yield return StartCoroutine(JumpToPlayer());

        // --- Attack2 khi ở Player (phải/trái trong 6s) ---
        yield return StartCoroutine(Attack2AtPlayer(6f));

        animator.Play("Idle");
        isAttacking = false;
    }

    // ================================
    // FACE PLAYER DURING ATTACK 2
    // ================================
    IEnumerator FacePlayerDuringAttack2()
    {
        float t = 0f;
        while (t < attack2FaceTime)
        {
            FacePlayer();
            t += Time.deltaTime;
            yield return null;
        }
    }

    // ================================
    // JUMP TO POINT (A / B)
    // ================================
    IEnumerator JumpToPoint(Transform target)
    {
        if (target == null) yield break;

        animator.SetTrigger("Jump");

        Vector3 startPos = transform.position;
        Vector3 targetPos = target.position;

        float jumpHeight = 3f;
        float duration = 0.6f;
        float t = 0f;

        while (t < duration)
        {
            float p = t / duration;
            float x = Mathf.Lerp(startPos.x, targetPos.x, p);
            float y = startPos.y + Mathf.Sin(p * Mathf.PI) * jumpHeight;
            transform.position = new Vector3(x, y, startPos.z);
            t += Time.deltaTime;
            yield return null;
        }

        transform.position = new Vector3(targetPos.x, startPos.y, startPos.z);
    }

    // ================================
    // JUMP THẲNG TỚI PLAYER (SAU ATTACK4)
    // ================================
    IEnumerator JumpToPlayer()
    {
        if (player == null) yield break;

        animator.SetTrigger("Jump");

        Vector3 startPos = transform.position;
        Vector3 targetPos = player.position;

        float t = 0f;
        while (t < attack4JumpDuration)
        {
            float p = t / attack4JumpDuration;
            float x = Mathf.Lerp(startPos.x, targetPos.x, p);
            float y = startPos.y + Mathf.Sin(p * Mathf.PI) * attack4JumpHeight;
            transform.position = new Vector3(x, y, startPos.z);
            t += Time.deltaTime;
            yield return null;
        }

        transform.position = new Vector3(targetPos.x, startPos.y, startPos.z);
    }

    // ================================
    // ATTACK2 KHI Ở PLAYER (6s, phải/trái)
    // ================================
    IEnumerator Attack2AtPlayer(float duration)
    {
        float t = 0f;
        bool hitRight = true;

        while (t < duration)
        {
            // Face hướng đánh
            transform.localScale = new Vector3(hitRight ? originalScale.x : -originalScale.x, originalScale.y, originalScale.z);

            // Chạy animation Attack2
            animator.Play("Attack2");

            // Đập một lần
            float attackTime = 0.3f;
            float elapsed = 0f;
            while (elapsed < attackTime && t < duration)
            {
                elapsed += Time.deltaTime;
                t += Time.deltaTime;
                yield return null;
            }

            // Chuyển hướng đập tiếp
            hitRight = !hitRight;
        }

        animator.Play("Idle");
    }

    // ================================
    // DASH TO PLAYER
    // ================================
    IEnumerator DashToPlayer()
    {
        float t = 0f;
        Vector3 dir = (player.position - transform.position).normalized;
        dir.y = 0;
        FaceDirection(dir);

        while (t < dashDuration)
        {
            transform.position += dir * dashSpeed * Time.deltaTime;
            t += Time.deltaTime;
            yield return null;
        }
    }

    // ================================
    // ANIMATION / FACE
    // ================================
    void SetRunning(bool state)
    {
        animator.SetBool("IsRunning", state);
    }

    void FacePlayer()
    {
        if (player.position.x > transform.position.x)
            transform.localScale = new Vector3(-originalScale.x, originalScale.y, originalScale.z);
        else
            transform.localScale = new Vector3(originalScale.x, originalScale.y, originalScale.z);
    }

    void FaceDirection(Vector3 dir)
    {
        if (dir.x > 0)
            transform.localScale = new Vector3(-originalScale.x, originalScale.y, originalScale.z);
        else
            transform.localScale = new Vector3(originalScale.x, originalScale.y, originalScale.z);
    }

    // ================================
    // GIZMOS
    // ================================
    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, stopDistance);

        if (pointA != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawSphere(pointA.position, 0.3f);
        }

        if (pointB != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(pointB.position, 0.3f);
        }
    }
}
