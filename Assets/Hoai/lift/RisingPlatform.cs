using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class RisingPlatform : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Chọn true để đi lên, false để đi xuống.")]
    public bool moveUp = true;
    [Tooltip("Khoảng cách di chuyển.")]
    public float moveDistance = 5f;
    [Tooltip("Tốc độ di chuyển.")]
    public float speed = 3f;
    [Tooltip("Thời gian chờ tại điểm đích trước khi quay về.")]
    public float waitTimeAtEnd = 1f;

    private Vector3 startPos;
    private Vector3 endPos;
    private Vector3 targetPos;
    private Rigidbody2D rb;
    private bool canActivate = true; // Biến kiểm soát để chỉ kích hoạt 1 lần mỗi chu kỳ

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        startPos = transform.position;

        float direction = moveUp ? 1f : -1f;
        endPos = startPos + new Vector3(0, moveDistance * direction, 0);
        targetPos = startPos;
    }

    private void FixedUpdate()
    {
        // Di chuyển bệ đá
        if (Vector3.Distance(transform.position, targetPos) > 0.01f)
        {
            rb.MovePosition(Vector3.MoveTowards(transform.position, targetPos, speed * Time.fixedDeltaTime));
        }
        else
        {
            // Nếu đã về đến vị trí ban đầu, cho phép kích hoạt lại
            if (Vector3.Distance(transform.position, startPos) <= 0.01f)
            {
                canActivate = true;
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Chỉ kích hoạt nếu người chơi đứng lên VÀ bệ đá đang ở trạng thái chờ (canActivate = true)
        if (canActivate && collision.gameObject.CompareTag("Player"))
        {
            if (collision.contacts[0].normal.y < -0.5f)
            {
                StartCoroutine(MoveRoutine());
            }
        }
        
        // Vẫn giữ logic set parent để player không bị trượt
        if (collision.gameObject.CompareTag("Player") && collision.contacts[0].normal.y < -0.5f)
        {
             collision.transform.SetParent(transform);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (gameObject.activeInHierarchy)
            {
                collision.transform.SetParent(null);
            }
        }
    }

    private IEnumerator MoveRoutine()
    {
        canActivate = false; // Khóa không cho kích hoạt lại ngay

        // 1. Đặt mục tiêu là điểm cuối
        targetPos = endPos;

        // 2. Chờ cho đến khi bệ đá di chuyển đến gần điểm cuối
        while (Vector3.Distance(transform.position, endPos) > 0.05f)
        {
            yield return null; // Chờ frame tiếp theo
        }

        // 3. Đã đến đích, chờ 1 khoảng thời gian (waitTimeAtEnd)
        yield return new WaitForSeconds(waitTimeAtEnd);

        // 4. Đặt mục tiêu quay về điểm bắt đầu
        targetPos = startPos;

        // (canActivate sẽ được bật lại true trong FixedUpdate khi bệ đá về tới nơi)
    }
    
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = moveUp ? Color.green : Color.red;
        float direction = moveUp ? 1f : -1f;
        Vector3 destination = Application.isPlaying ? endPos : transform.position + new Vector3(0, moveDistance * direction, 0);
        Gizmos.DrawLine(transform.position, destination);
        Gizmos.DrawWireCube(destination, GetComponent<Collider2D>().bounds.size);
    }
}