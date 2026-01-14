using UnityEngine;
using System.Collections;

public class ReturnProjectile : MonoBehaviour
{
    public Transform player;
    public float speed = 10f;
    public float flyOutTime = 0.5f;
    public float waitTime = 2f;
    public float destroyDistance = 0.3f;

    private Vector2 direction;
    private bool isReturning = false;

    void Start()
    {
        direction = player.localScale.x > 0 ? Vector2.right : Vector2.left;
        StartCoroutine(ProjectileBehavior());
    }

    IEnumerator ProjectileBehavior()
    {
        float timer = 0f;
        while (timer < flyOutTime)
        {
            transform.Translate(direction * speed * Time.deltaTime);
            timer += Time.deltaTime;
            yield return null;
        }

        yield return new WaitForSeconds(waitTime);
        isReturning = true;
    }

    void Update()
    {
        if (isReturning && player != null)
        {
            Collider2D col = GetComponent<Collider2D>();
            if (col != null && col.enabled)
                col.enabled = false;

            // Giữ nguyên độ cao Y
            Vector2 targetPos = new Vector2(player.position.x, transform.position.y);
            transform.position = Vector2.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);

            // Hủy khi gần player theo trục X
            if (Mathf.Abs(transform.position.x - player.position.x) <= destroyDistance)
            {
                Destroy(gameObject);
            }
        }
    }
}
