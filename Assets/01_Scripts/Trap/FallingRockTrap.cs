using System.Collections;
using UnityEngine;

public class FallingRockTrap : MonoBehaviour
{
    public Rigidbody2D rb;
    public float shakeDuration = 0.5f;
    public float shakeIntensity = 0.1f;
    public float delayBeforeFall = 0.5f;
    private Vector3 originalPos;
    private bool hasFallen = false;

    [Header("Rock Effect")]
    public GameObject rockDebrisPrefab; // Prefab mảnh đá vỡ
    public int debrisCount = 5;         // Số mảnh vỡ sinh ra
    public float debrisForce = 5f;      // Lực văng của mảnh đá

    [Header("Damage")]
    public float damage = 50f;

    void Start()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        originalPos = transform.position;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Chỉ dùng trigger để bắt Player đi vào vùng để đá bắt đầu rơi
        if (hasFallen) return;
        if (other.CompareTag("Player"))
        {
            StartCoroutine(FallRoutine());
        }
    }

    IEnumerator FallRoutine()
    {
        float elapsed = 0f;
        while (elapsed < shakeDuration)
        {
            transform.position = originalPos + (Vector3)Random.insideUnitCircle * shakeIntensity;
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = originalPos;
        yield return new WaitForSeconds(delayBeforeFall);

        rb.bodyType = RigidbodyType2D.Dynamic;
        hasFallen = true;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Nếu đụng Player thì gây damage (giữ logic cũ)
        if (collision.collider.CompareTag("Player"))
        {
            // Nếu PlayerHealth nằm ở parent thì dùng InParent cho chắc
            PlayerHealth hp = collision.collider.GetComponentInParent<PlayerHealth>();
            if (hp != null) hp.TakeDamage(damage);
        }

        // ✅ ĐỤNG BẤT KỲ THỨ GÌ => VỠ + BIẾN MẤT
        SpawnDebris();
        Destroy(gameObject);
    }

    void SpawnDebris()
    {
        if (rockDebrisPrefab == null) return;

        for (int i = 0; i < debrisCount; i++)
        {
            GameObject debris = Instantiate(rockDebrisPrefab, transform.position, Quaternion.identity);
            Rigidbody2D debrisRb = debris.GetComponent<Rigidbody2D>();
            if (debrisRb != null)
            {
                Vector2 randomDir = Random.insideUnitCircle.normalized;
                debrisRb.AddForce(randomDir * debrisForce, ForceMode2D.Impulse);
            }
            Destroy(debris, 2f);
        }
    }
}
