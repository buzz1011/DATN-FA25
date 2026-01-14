using UnityEngine;

public class Missile : MonoBehaviour
{
    [Header("Effect Prefabs")]
    public GameObject smokeEffectPrefab;
    public GameObject explosionEffectPrefab;

    [Header("References")]
    public Transform smokePoint;
    public Transform explosionPoint;

    [Header("Settings")]
    public float lifeTime = 10f; // tự hủy nếu rơi lâu quá

    private GameObject smokeInstance;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Tạo khói ở đuôi
        if (smokeEffectPrefab && smokePoint)
        {
            smokeInstance = Instantiate(smokeEffectPrefab, smokePoint.position, Quaternion.identity);
            smokeInstance.transform.SetParent(smokePoint); // khói đi theo tên lửa
        }

        // Hủy nếu quá lâu
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        // Xoay đầu tên lửa theo hướng rơi
        if (rb != null)
        {
            float angle = Mathf.Atan2(rb.linearVelocity.y, rb.linearVelocity.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle - 90f);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Khi đầu tên lửa chạm đất hoặc vật cứng
        if (explosionEffectPrefab && explosionPoint)
        {
            Instantiate(explosionEffectPrefab, explosionPoint.position, Quaternion.identity);
        }

        // Xóa khói
        if (smokeInstance != null)
            Destroy(smokeInstance);

        // Hủy tên lửa
        Destroy(gameObject);
    }
}
