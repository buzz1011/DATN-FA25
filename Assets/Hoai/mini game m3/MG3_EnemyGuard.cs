using UnityEngine;
using System.Collections;

public class MG3_EnemyGuard : MonoBehaviour
{
    public Transform player;
    public Transform homePosition;
    public Transform bridgeEdge;

    public float chaseRange = 10f;
    public float speed = 5f;
    public float returnSpeed = 4f;

    public bool bridgeCollapsed = false;
    private bool isReturning = false;
    private bool isDead = false;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
    }

    void Update()
    {
        if (isDead) return;

        float distance = Vector2.Distance(transform.position, player.position);

        if (!bridgeCollapsed)
        {
            if (!isReturning && distance <= chaseRange)
                ChasePlayer();
            else if (!isReturning)
                StayIdle();
        }
        else
        {
            if (!isReturning)
            // MoveToBridgeEdge();
            {
                // vô hiệu hóa di chuyển khi cầu sập, và rơi xuống
                rb.linearVelocity = Vector2.zero;
                // trọng lực =1
                rb.gravityScale = 1;
                isDead = true;

            }
        }
    }

    void ChasePlayer()
    {
        Vector2 dir = (player.position - transform.position).normalized;
        rb.linearVelocity = dir * speed;
    }

    void StayIdle()
    {
        rb.linearVelocity = Vector2.zero;
    }

    void MoveToBridgeEdge()
    {
        float dist = Vector2.Distance(transform.position, bridgeEdge.position);

        if (dist < 0.2f)
        {
            rb.linearVelocity = Vector2.zero;
            StartCoroutine(WaitThenReturn());
            return;
        }

        Vector2 dir = (bridgeEdge.position - transform.position).normalized;
        rb.linearVelocity = dir * speed;
    }

    public void HitPlayer()
    {
        if (isReturning || isDead) return;
        StartCoroutine(ReturnToHome());
    }

    IEnumerator ReturnToHome()
    {
        isReturning = true;
        rb.linearVelocity = Vector2.zero;

        while (Vector2.Distance(transform.position, homePosition.position) > 0.2f)
        {
            Vector2 dir = (homePosition.position - transform.position).normalized;
            rb.linearVelocity = dir * returnSpeed;
            yield return null;
        }

        rb.linearVelocity = Vector2.zero;
        isReturning = false;
    }

    IEnumerator WaitThenReturn()
    {
        isReturning = true;
        rb.linearVelocity = Vector2.zero;

        yield return new WaitForSeconds(1f);

        while (Vector2.Distance(transform.position, homePosition.position) > 0.2f)
        {
            Vector2 dir = (homePosition.position - transform.position).normalized;
            rb.linearVelocity = dir * returnSpeed;
            yield return null;
        }

        rb.linearVelocity = Vector2.zero;
        isReturning = false;
    }

    public void FallAndDie()
    {
        isDead = true;
        rb.gravityScale = 4;
        rb.linearVelocity = Vector2.zero;
    }
}
