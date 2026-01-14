using System.Collections;
using UnityEngine;

public class LavaGeyser : MonoBehaviour
{
    [Header("Prefab VIÊN LAVA")]
    [Tooltip("Kéo prefab viên lava (có Rigidbody2D + LavaProjectile) vào đây.")]
    public GameObject lavaProjectilePrefab;

    [Header("Vị trí phun")]
    [Tooltip("Điểm spawn viên lava. Nếu bỏ trống sẽ dùng chính vị trí object này.")]
    public Transform spawnPoint;

    [Header("Tần suất phun")]
    [Tooltip("Delay (giây) trước khi phun lần đầu.")]
    public float firstDelay = 1f;

    [Tooltip("Khoảng thời gian TỐI THIỂU giữa 2 lần phun (giây).")]
    public float intervalMin = 2f;

    [Tooltip("Khoảng thời gian TỐI ĐA giữa 2 lần phun (giây).")]
    public float intervalMax = 4f;

    [Header("Số viên mỗi lần phun")]
    [Tooltip("Số viên lava ít nhất mỗi lần phun.")]
    public int minCount = 2;

    [Tooltip("Số viên lava nhiều nhất mỗi lần phun.")]
    public int maxCount = 4;

    [Header("Hướng & lực phun")]
    [Tooltip("Tốc độ bắn lên (càng cao thì lava bay càng cao).")]
    public float launchSpeed = 8f;

    [Tooltip("Góc phun tính bằng độ. 90 = bắn thẳng đứng từ dưới lên.")]
    public float angleMin = 85f;   // gần 90 cho cảm giác phun thẳng lên
    public float angleMax = 95f;

    [Tooltip("Random lệch ngang vị trí spawn (tạo cảm giác không quá đều).")]
    public float randomXOffset = 0.3f;

    private void Start()
    {
        // Nếu không gán spawnPoint thì dùng luôn vị trí của object này
        if (spawnPoint == null)
            spawnPoint = transform;

        // Bắt đầu vòng lặp phun lava
        StartCoroutine(Co_Loop());
    }

    /// <summary>
    /// Vòng lặp phun lava vĩnh viễn: đợi -> phun -> đợi -> phun...
    /// </summary>
    IEnumerator Co_Loop()
    {
        // Đợi phát đầu tiên
        if (firstDelay > 0f)
            yield return new WaitForSeconds(firstDelay);

        while (true)
        {
            // Phun 1 đợt nhiều viên
            SpawnBurst();

            // Random thời gian giữa 2 lần phun
            float wait = Random.Range(intervalMin, intervalMax);
            yield return new WaitForSeconds(wait);
        }
    }

    /// <summary>
    /// Tạo ra nhiều viên lava trong 1 lần phun.
    /// </summary>
    void SpawnBurst()
    {
        if (lavaProjectilePrefab == null)
        {
            Debug.LogWarning("[LavaGeyser] Chưa gán lavaProjectilePrefab!");
            return;
        }

        // Random số viên trong khoảng [minCount, maxCount]
        int count = Random.Range(minCount, maxCount + 1);

        for (int i = 0; i < count; i++)
        {
            // Vị trí spawn: lệch ngang 1 chút cho tự nhiên
            Vector3 pos = spawnPoint.position;
            pos.x += Random.Range(-randomXOffset, randomXOffset);

            // Tạo viên lava
            GameObject obj = Instantiate(lavaProjectilePrefab, pos, Quaternion.identity);

            // Đẩy viên lava bay lên
            Rigidbody2D rb = obj.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                // Chọn góc phun (gần 90 độ = bắn từ dưới lên)
                float angleDeg = Random.Range(angleMin, angleMax);
                float rad = angleDeg * Mathf.Deg2Rad;

                // Hướng bắn (Vector2) từ góc
                Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));

                // Gán vận tốc ban đầu (đi lên). Gravity sẽ kéo xuống → bay lên rồi rơi xuống.
                rb.linearVelocity = dir * launchSpeed;
            }
        }
    }
}
