using System.Collections;
using UnityEngine;

public class FrogGreenControl : MonoBehaviour
{
    /*
    Mục tiêu:
    - Khi người chơi đến gần, con ếch sẽ chạy về phía người chơi (escapeTargetPoint = player).
    - Nếu chạy xa hơn 20m khỏi vị trí ban đầu → ếch sẽ chết sau 3 giây.
    - Nếu người chơi chạm vào ếch → ếch chết ngay.
    */

    [Header("Thiết lập Mục tiêu & Phạm vi")]
    [SerializeField] private Transform escapeTargetPoint;   
    [SerializeField] private float activationRange = 5f;
    [SerializeField] private float escapeSpeed = 5f;
    [SerializeField] private Rigidbody2D rb;

    [Header("Animation")]
    [SerializeField] private Animator animator;
    private int dieHash, walkHash;

    [Header("Tham chiếu")]
    private Transform playerTransform;
    private bool isActivated = false;
    private bool isEscaping = false;
    private const string PLAYER_TAG = "Player";

    private Vector2 startPosition;


    private void Start()
    {
        dieHash = Animator.StringToHash("Die");
        walkHash = Animator.StringToHash("chay");
        startPosition = transform.position;

        FindPlayerDynamically();
    }

    private void Update()
    {
        if (playerTransform == null)
        {
            FindPlayerDynamically();
            if (playerTransform == null)
                return;
        }

        // Khi chưa kích hoạt, kiểm tra nếu Player ở gần
        if (!isActivated)
        {
            float distanceToPlayer = Vector2.Distance(transform.position, playerTransform.position);
            if (distanceToPlayer <= activationRange)
            {
                isActivated = true;
                ActivateEscape();
            }
        }

        // Khi đang chạy → tiếp tục di chuyển
        if (isEscaping && escapeTargetPoint != null)
        {
            MoveTowardsEscapePoint();
        }
    }

    private void FindPlayerDynamically()
    {
        GameObject player = GameObject.FindGameObjectWithTag(PLAYER_TAG);
        if (player != null)
        {
            playerTransform = player.transform;
            escapeTargetPoint = playerTransform;
        }
    }

    private void MoveTowardsEscapePoint()
    {
        Vector2 newPosition = Vector2.MoveTowards(
            transform.position,
            escapeTargetPoint.position,
            escapeSpeed * Time.deltaTime
        );
        transform.position = newPosition;

        // Lật mặt theo hướng chạy
        float direction = escapeTargetPoint.position.x - transform.position.x;
        float correctedFlipFactor = -Mathf.Sign(direction);
        transform.localScale = new Vector3(
            Mathf.Abs(transform.localScale.x) * correctedFlipFactor,
            transform.localScale.y,
            transform.localScale.z
        );

        // Nếu chạy quá xa (20m so với vị trí ban đầu) → chết sau 3s
        if (Vector2.Distance(transform.position, startPosition) >= 20f)
        {
            StartCoroutine(DieAfter3Seconds());

        }
    }

    private void ActivateEscape()
    {
        animator.SetBool(walkHash, true);
        isEscaping = true;
    }

    private void FinishEscape()
    {
        if (isEscaping)
        {
            isEscaping = false;
        }
    }

    private void EndGoToEscapePoint()
    {
        isEscaping = false;
        animator.SetBool(walkHash, false);
    }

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
        FinishEscape();
        rb.linearVelocity = Vector2.zero;
        rb.isKinematic = true;
        GetComponent<Collider2D>().enabled = false;
        this.enabled = false;
        Destroy(gameObject, 7f);
    }

    private IEnumerator DieAfter3Seconds()
    {
        yield return new WaitForSeconds(3f);
        Die();
        
    }
}
