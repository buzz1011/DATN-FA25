using UnityEngine;
using System.Collections;

public class FireSlashSkill : MonoBehaviour
{
    public Transform player;
    public Transform startPoint;
    public float speed;
    private bool isReturning = false;
    private bool isDestroying = false; // để tránh gọi destroy nhiều lần
    public float lifeTime = 4f; // tổng thời gian tồn tại

    public void Init(Transform playerTransform, float moveSpeed)
    {
        player = playerTransform;
        startPoint = playerTransform;
        speed = moveSpeed;
    }

    void Update()
    {
        if (!isReturning)
        {
            // Di chuyển ra xa theo hướng player đang đối mặt
            transform.Translate(Vector2.right * speed * Time.deltaTime);
        }
        else
        {
            // Rút về player
            transform.position = Vector2.MoveTowards(transform.position, player.position, speed * 2 * Time.deltaTime);

            // Nếu đã gần player rồi thì chờ 1s rồi destroy
            if (!isDestroying && Vector2.Distance(transform.position, player.position) < 0.2f)
            {
                StartCoroutine(DestroyAfterDelay(1f)); // chờ 1s rồi xóa
                isDestroying = true;
            }
        }
    }

    public void ReturnToPlayer()
    {
        isReturning = true;
    }

    IEnumerator DestroyAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        Destroy(gameObject);
    }
}
