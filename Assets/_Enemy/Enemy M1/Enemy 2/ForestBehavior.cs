using System.Collections;
using UnityEngine;
public class ForestBehavior : MonoBehaviour
{
    /*
    xây dựng logic cho người cây: 
    khi player đánh cây--> va chạm với vũ khí, cây sẽ chạy tới vị trí được chỉ định (escapeTargetPoint) với tốc độ escapeSpeed.
    or k chạy nếu bỏ tick canEscape
    Cây chỉ chạy khi bị đánh lần đầu tiên và chỉ chạy một lần.  
    Cây có thể bị đánh nhiều lần (maxHits) và mỗi lần bị đánh có % cơ hội rơi ra một vật phẩm (itemToDrop).
    Khi đến vị trí đó, cây sẽ dừng lại và trở về trạng thái bình thường, không chạy nữa
    */

    [Header("Cài đặt Hành vi")]
    [SerializeField] private bool canEscape = true;
    [SerializeField] private Transform escapeTargetPoint;
    [SerializeField] private float escapeSpeed = 5f;
    [SerializeField] private Rigidbody2D rb;

    [Header("Cài đặt Sát thương & Vật phẩm")]
    [SerializeField] private int maxHits = 3; // Số lần tối đa cây có thể bị đánh
    [SerializeField] private GameObject itemToDrop;
    [SerializeField] private float dropChance = 0.5f; // tỉ lệ rơi item 0 - 1
    [SerializeField] private string nameTagWeapons;
    private int currentHits = 0;
    private bool isEscaping = false; // Trạng thái chạy trốn

    [Header("Animation")]
    [SerializeField] private Animator animator;
    private int idleHash, walkHash, dieHash;




    private void Start()
    {
        idleHash = Animator.StringToHash("idle");
        walkHash = Animator.StringToHash("walk");
        dieHash = Animator.StringToHash("die");
    }

    private void Update()
    {
        if (isEscaping && escapeTargetPoint != null)
        {
            Vector2 newPosition = Vector2.MoveTowards(
                transform.position,
                escapeTargetPoint.position,
                escapeSpeed * Time.deltaTime
            );
            transform.position = newPosition;

            float direction = escapeTargetPoint.position.x - transform.position.x;
            if (direction != 0)
            {
                float correctedFlipFactor = -Mathf.Sign(direction);
                transform.localScale = new Vector3(
                    Mathf.Abs(transform.localScale.x) * correctedFlipFactor,
                    transform.localScale.y,
                    transform.localScale.z
                );
            }

            if (Vector2.Distance(transform.position, escapeTargetPoint.position) < 0.1f)
            {
                FinishEscape();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(nameTagWeapons) && !isEscaping)
        {
            if (currentHits >= maxHits)
            {
                Debug.Log("Cây đã đạt giới hạn đánh.");
                animator.SetBool(idleHash, false);
                animator.SetTrigger(dieHash);
                return;
            }

            currentHits++;
            Debug.Log("Cây bị đánh! Lần đánh: " + currentHits);

            if (Random.value < dropChance) // Random.value trả về từ 0.0 đến 1.0       
                DropItem();

            if (currentHits == 1 && canEscape) // chạy khi đánh lần đầu + điều kiên true      
                ActivateEscape();

        }
    }

    private void DropItem()
    {
        if (itemToDrop != null)
        {
            Instantiate(itemToDrop, transform.position, Quaternion.identity);
        }

    }

    private void ActivateEscape()
    {
        animator.SetBool(walkHash, true);
        rb.bodyType = RigidbodyType2D.Kinematic;
        StartCoroutine(DelayGoTransform(0.5f));
    }

    private IEnumerator DelayGoTransform(float delay)
    {
        yield return new WaitForSeconds(delay);
        isEscaping = true;
    }

    // Hàm kết thúc hành vi chạy trốn (sau khi đến điểm)
    private void FinishEscape()
    {
        if (isEscaping)
        {
            isEscaping = false;
            rb.bodyType = RigidbodyType2D.Dynamic;
            animator.SetBool(walkHash, false);
            animator.SetBool(idleHash, true);
        }
    }
}
