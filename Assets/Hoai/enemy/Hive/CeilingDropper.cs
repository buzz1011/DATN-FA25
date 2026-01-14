using UnityEngine;
using System.Collections;

public class CeilingDropper : MonoBehaviour
{
    [Header("Cài đặt chung")]
    // Tách riêng thời gian rơi cho từng loại
    public float beeDropInterval = 3f;  // Ong rơi cách nhau 3s
    public float lavaDropInterval = 2f; // Dung nham rơi cách nhau 2s
    
    [Header("Phạm vi kích hoạt")]
    public float beeDetectRange = 10f;  
    public float lavaDetectRange = 30f; 
    
    [Tooltip("Tích: Ong, Bỏ tích: Dung Nham")]
    public bool spawnBee = false; 

    [Header("Prefabs")]
    public GameObject beePrefab;
    public GameObject lavaPrefab;

    [Header("References")]
    public Transform spawnPoint;      // Điểm sinh ra ONG
    public Transform lavaSpawnPoint;  // Điểm sinh ra DUNG NHAM (Mới)
    private Animator anim;
    private Transform player;
    
    // --- TRẠNG THÁI ---
    private bool isDroppingLava = false; 
    private bool hasSpawnedBees = false; // Biến này sẽ KHÔNG bao giờ được reset về false nữa
    private bool isSpawningBees = false; 

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
            else return; 
        }

        float dist = Vector2.Distance(transform.position, player.position);

        if (spawnBee)
        {
            // --- LOGIC ONG (CHỈ KÍCH HOẠT 1 LẦN DUY NHẤT) ---
            if (dist <= beeDetectRange)
            {
                // Chỉ thả khi CHƯA TỪNG thả (hasSpawnedBees == false)
                // Và không đang trong quá trình thả (isSpawningBees == false)
                if (!hasSpawnedBees && !isSpawningBees)
                {
                    isSpawningBees = true; 
                    StartCoroutine(SpawnBeesRoutine());
                }
            }
            // Đã xóa bỏ phần else reset hasSpawnedBees 
            // -> Ong thả xong là xong luôn, đi ra vào lại cũng không thả nữa.
        }
        else
        {
            // --- LOGIC DUNG NHAM ---
            if (dist <= lavaDetectRange)
            {
                if (!isDroppingLava)
                {
                    isDroppingLava = true;
                    StartCoroutine(SpawnLavaRoutine());
                }
            }
            else
            {
                if (isDroppingLava)
                {
                    StopAllCoroutines();
                    isDroppingLava = false;
                }
            }
        }
    }

    // --- RƠI ONG (DÙNG ĐIỂM SPAWN POINT CŨ) ---
    IEnumerator SpawnBeesRoutine()
    {
        hasSpawnedBees = true; // Đánh dấu đã dùng skill này rồi

        for (int i = 0; i < 2; i++)
        {
            // Ong dùng spawnPoint mặc định
            PerformSpawn(beePrefab, spawnPoint);
            yield return new WaitForSeconds(beeDropInterval);
        }
        
        isSpawningBees = false; 
    }

    // --- RƠI DUNG NHAM (DÙNG ĐIỂM LAVA SPAWN POINT MỚI) ---
    IEnumerator SpawnLavaRoutine()
    {
        while (true)
        {
            // Dung nham dùng lavaSpawnPoint riêng
            // Nếu quên gán lavaSpawnPoint thì dùng tạm spawnPoint cũ
            Transform targetPoint = (lavaSpawnPoint != null) ? lavaSpawnPoint : spawnPoint;
            
            // --- CẬP NHẬT: Rơi trễ 0.3s so với Animation ---
            
            // 1. Chạy Animation trước
            if (anim != null) anim.SetTrigger("Drop");

            // 2. Chờ 0.3s cho hiệu ứng mở miệng/rung lắc
            yield return new WaitForSeconds(0.6f);

            // 3. Sinh ra viên dung nham
            if (targetPoint != null && lavaPrefab != null)
            {
                Instantiate(lavaPrefab, targetPoint.position, Quaternion.identity);
            }
            
            // 4. Chờ thời gian hồi chiêu
            yield return new WaitForSeconds(lavaDropInterval);
        }
    }

    // Hàm chung đã sửa để nhận vị trí sinh cụ thể
    void PerformSpawn(GameObject prefabToSpawn, Transform location)
    {
        if (anim != null) anim.SetTrigger("Drop");
        
        if (location != null && prefabToSpawn != null)
        {
            Instantiate(prefabToSpawn, location.position, Quaternion.identity);
        }
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = spawnBee ? Color.red : Color.yellow;
        float currentRange = spawnBee ? beeDetectRange : lavaDetectRange;
        Gizmos.DrawWireSphere(transform.position, currentRange);
    }
}