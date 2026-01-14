// using UnityEngine;
// using System.Collections;
// using System.Collections.Generic;

// public class CrabBehaviorV2 : MonoBehaviour
// {
//     [Header("Settings")]
//     public float moveSpeed = 3f;
//     public float patrolRange = 20f;
//     public float attackRange = 4f;
//     public float defenseDuration = 4f;
//     public float attackAnimDuration = 0.5f;

//     [Header("Skill Cycle Settings")]
//     public float skillDelay = 2f;
//     private bool isSpawnCrabTurn = true;

//     [Header("1. Baby Crab Settings")]
//     public GameObject babyCrabPrefab;
//     public int minCrabs = 2;
//     public int maxCrabs = 4;
//     public float crabSpawnRangeX = 2f;

//     [Header("2. Rock Fall Settings")]
//     public GameObject rockPrefab;
//     public List<Transform> rockSpawnPoints;
//     public float rockSpawnDelay = 0.2f;

//     [Header("References")]
//     public Transform player; // Không cần kéo cũng được, tự tìm
//     private Rigidbody2D rb;
//     private Animator anim;
//     private Vector2 startPos;

//     // States
//     private bool isBusy = false;
//     private int moveHash, attackHash, defenseHash;

//     void Awake()
//     {
//         rb = GetComponent<Rigidbody2D>();
//         anim = GetComponent<Animator>();

//         moveHash = Animator.StringToHash("isMoving");
//         attackHash = Animator.StringToHash("Attack");
//         defenseHash = Animator.StringToHash("Defense");

//         rb.mass = 10000f;
//         rb.linearDamping = 10f;
//         rb.constraints = RigidbodyConstraints2D.FreezeRotation;
//     }

//     void Start()
//     {
//         startPos = transform.position;
//         // XÓA ĐOẠN TÌM PLAYER Ở ĐÂY VÌ NÓ CHỈ CHẠY 1 LẦN
//     }

//     void FixedUpdate()
//     {
//         // 1. Nếu đang bận (Skill) -> Nghỉ
//         if (isBusy) return;

//         // 2. KIỂM TRA PLAYER (QUAN TRỌNG)
//         // Nếu chưa có Player -> Thử đi tìm
//         if (player == null)
//         {
//             FindPlayer();

//             // Nếu tìm rồi mà vẫn chưa thấy (chưa spawn) -> Dừng lại, không làm gì cả
//             if (player == null) return;
//         }

//         // --- TỪ ĐÂY TRỞ XUỐNG LÀ KHI ĐÃ CÓ PLAYER ---

//         float distPlayerToNest = Vector2.Distance(startPos, player.position);
//         float distCrabToPlayer = Vector2.Distance(transform.position, player.position);

//         // --- LOGIC HÀNH VI ---
//         if (distPlayerToNest <= patrolRange)
//         {
//             if (distCrabToPlayer < attackRange)
//             {
//                 FaceTarget(player.position);
//                 StartCoroutine(AttackAndDefendRoutine());
//             }
//             else
//             {
//                 MoveTo(player.position);
//             }
//         }
//         else
//         {
//             DoPatrol();
//         }
//     }

//     // --- HÀM TÌM PLAYER (Chạy liên tục cho đến khi thấy) ---
//     void FindPlayer()
//     {
//         GameObject p = GameObject.FindGameObjectWithTag("Player");
//         if (p != null)
//         {
//             player = p.transform;
//             Debug.Log("Crab đã phát hiện Player!"); // Báo log để biết đã tìm thấy
//         }
//     }

//     // --- CÁC HÀNH ĐỘNG DI CHUYỂN ---

//     void DoPatrol()
//     {
//         float x = startPos.x + Mathf.PingPong(Time.time * moveSpeed, patrolRange) - (patrolRange / 2);
//         MoveTo(new Vector2(x, startPos.y));
//     }

//     void MoveTo(Vector2 target)
//     {
//         rb.constraints = RigidbodyConstraints2D.FreezeRotation;
//         Vector2 dir = (target - (Vector2)transform.position).normalized;
//         rb.linearVelocity = new Vector2(dir.x * moveSpeed, rb.linearVelocity.y);
//         anim.SetBool(moveHash, true);
//         FaceTarget(target);
//     }

//     void FaceTarget(Vector2 target)
//     {
//         float dx = target.x - transform.position.x;
//         if (Mathf.Abs(dx) > 0.1f)
//         {
//             transform.localScale = new Vector3(-Mathf.Sign(dx), 1, 1);
//         }
//     }

//     void StopMoving()
//     {
//         rb.linearVelocity = Vector2.zero;
//         rb.constraints = RigidbodyConstraints2D.FreezeAll;
//         anim.SetBool(moveHash, false);
//     }

//     // --- LOGIC COMBO SKILL ---
//     IEnumerator AttackAndDefendRoutine()
//     {
//         isBusy = true;
//         StopMoving();

//         // 1. Tấn công
//         if (player != null) FaceTarget(player.position);
//         anim.SetTrigger(attackHash);

//         yield return new WaitForSeconds(attackAnimDuration);

//         // 2. Phòng thủ
//         anim.SetBool(defenseHash, true);

//         // Chờ 2s
//         yield return new WaitForSeconds(skillDelay);

//         // 3. Tung Skill (Xoay vòng)
//         if (isSpawnCrabTurn)
//         {
//             SpawnBabyCrabs();
//         }
//         else
//         {
//             StartCoroutine(SpawnRocks());
//         }

//         isSpawnCrabTurn = !isSpawnCrabTurn;

//         // Chờ nốt thời gian còn lại
//         float remainingTime = defenseDuration - skillDelay;
//         if (remainingTime > 0) yield return new WaitForSeconds(remainingTime);

//         // Kết thúc
//         anim.SetBool(defenseHash, false);
//         rb.constraints = RigidbodyConstraints2D.FreezeRotation;
//         isBusy = false;
//     }

//     // --- CÁC HÀM SPAWN ---
//     void SpawnBabyCrabs()
//     {
//         if (babyCrabPrefab == null) return;
//         int count = Random.Range(minCrabs, maxCrabs + 1);
//         for (int i = 0; i < count; i++)
//         {
//             float randomX = transform.position.x + Random.Range(-crabSpawnRangeX, crabSpawnRangeX);

//             // --- SỬA Ở ĐÂY: Cộng thêm 1f vào transform.position.y ---
//             Vector2 spawnPos = new Vector2(randomX, transform.position.y + 2.0f);

//             Instantiate(babyCrabPrefab, spawnPos, Quaternion.identity);
//         }
//     }

//     IEnumerator SpawnRocks()
//     {
//         if (rockPrefab == null || rockSpawnPoints == null || rockSpawnPoints.Count == 0) yield break;
//         List<Transform> availablePoints = new List<Transform>(rockSpawnPoints);

//         int rocksToSpawn = Random.Range(3, 6);
//         rocksToSpawn = Mathf.Min(rocksToSpawn, availablePoints.Count);

//         for (int i = 0; i < rocksToSpawn; i++)
//         {
//             if (availablePoints.Count == 0) break;
//             int randomIndex = Random.Range(0, availablePoints.Count);
//             Transform targetPoint = availablePoints[randomIndex];

//             if (targetPoint != null)
//                 Instantiate(rockPrefab, targetPoint.position, Quaternion.identity);

//             availablePoints.RemoveAt(randomIndex);
//             yield return new WaitForSeconds(Random.Range(0.1f, rockSpawnDelay));
//         }
//     }

//     void OnDrawGizmosSelected()
//     {
//         Gizmos.color = Color.green;
//         Vector3 center = Application.isPlaying ? (Vector3)startPos : transform.position;
//         Gizmos.DrawWireSphere(center, patrolRange);

//         Gizmos.color = Color.red;
//         Gizmos.DrawWireSphere(transform.position, attackRange);
//     }
// }

using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CrabBehaviorV2 : MonoBehaviour
{
    [Header("Settings")]
    public float moveSpeed = 3f;
    public float patrolRange = 20f;
    public float attackRange = 4f;
    public float defenseDuration = 4f;
    public float attackAnimDuration = 0.5f;

    [Header("Wake Up Settings")]
    public float wakeUpRange = 20f; 

    [Header("Skill Cycle Settings")]
    public float skillDelay = 2f;
    private bool isSpawnCrabTurn = true;

    [Header("1. Baby Crab Settings")]
    public GameObject babyCrabPrefab;
    public int minCrabs = 2;
    public int maxCrabs = 4;
    public float crabSpawnRangeX = 2f;

    [Header("2. Rock Fall Settings")]
    public GameObject rockPrefab;
    public List<Transform> rockSpawnPoints;
    public float rockSpawnDelay = 0.2f;

    [Header("VFX Settings")]
    public GameObject shieldHitVFX; 

    [Header("References")]
    public Transform player;
    private Rigidbody2D rb;
    private Animator anim;
    private Vector2 startPos;

    // States
    private bool isBusy = false;
    private bool isSleeping = true; 
    public bool isInvulnerable = false; 

    // Animator Hashes
    private int moveHash, attackHash, defenseHash, sleepHash;

    public GameObject battuIcon; // Biểu tượng bất tử (nếu cần hiển thị)

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        moveHash = Animator.StringToHash("isMoving");
        attackHash = Animator.StringToHash("Attack");
        defenseHash = Animator.StringToHash("Defense");
        sleepHash = Animator.StringToHash("Sleep"); 

        rb.mass = 10000f;
        rb.linearDamping = 10f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    void Start()
    {
        startPos = transform.position;
        
        // Bắt đầu game -> Ngủ + Bật bất tử
        isSleeping = true;
        EnableInvincibility(); // Gọi hàm bật bất tử

        anim.Play("Sleep"); 
        anim.SetBool(sleepHash, true); 

        StopMoving(); 
    }

    void FixedUpdate()
    {
        if (isSleeping)
        {
            if (player == null)
            {
                FindPlayer();
                return;
            }

            float distToWakeUp = Vector2.Distance(startPos, player.position);
            
            if (distToWakeUp <= wakeUpRange)
            {
                WakeUp(); 
            }
            else
            {
                return; 
            }
        }

        if (isBusy) return;

        if (player == null)
        {
            FindPlayer();
            if (player == null) return;
        }

        // --- LOGIC CHIẾN ĐẤU ---
        float distPlayerToNest = Vector2.Distance(startPos, player.position);
        float distCrabToPlayer = Vector2.Distance(transform.position, player.position);

        if (distPlayerToNest <= patrolRange)
        {
            if (distCrabToPlayer < attackRange)
            {
                FaceTarget(player.position);
                StartCoroutine(AttackAndDefendRoutine());
            }
            else
            {
                MoveTo(player.position);
            }
        }
        else
        {
            DoPatrol();
        }
    }

    // --- HÀM THỨC DẬY ---
    void WakeUp()
    {
        isSleeping = false;
        DisableInvincibility(); // Gọi hàm tắt bất tử

        anim.SetBool(sleepHash, false); 
        Debug.Log("Crab has woken up!");
    }

    // =========================================================
    // --- HAI HÀM RIÊNG BIỆT CHO ANIMATION EVENT ---
    // =========================================================

    // Event 1: Gắn vào lúc Khiên bắt đầu bật lên (Bất tử ON)
    public void EnableInvincibility()
    {
        isInvulnerable = true;
        gameObject.tag = "Untagged"; // Đổi tag để đạn không tìm thấy
        battuIcon.SetActive(true); // Hiển thị biểu tượng bất tử (nếu có)
    }

    // Event 2: Gắn vào lúc Khiên hạ xuống (Bất tử OFF)
    public void DisableInvincibility()
    {
        isInvulnerable = false;
        gameObject.tag = "Enemy";    // Trả lại tag Enemy để nhận damage
        battuIcon.SetActive(false); // Ẩn biểu tượng bất tử (nếu có)
    }
    // =========================================================

    void FindPlayer()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            player = p.transform;
        }
    }

    void DoPatrol()
    {
        float x = startPos.x + Mathf.PingPong(Time.time * moveSpeed, patrolRange) - (patrolRange / 2);
        MoveTo(new Vector2(x, startPos.y));
    }

    void MoveTo(Vector2 target)
    {
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        Vector2 dir = (target - (Vector2)transform.position).normalized;
        rb.linearVelocity = new Vector2(dir.x * moveSpeed, rb.linearVelocity.y);
        anim.SetBool(moveHash, true);
        FaceTarget(target);
    }

    void FaceTarget(Vector2 target)
    {
        float dx = target.x - transform.position.x;
        if (Mathf.Abs(dx) > 0.1f)
        {
            transform.localScale = new Vector3(-Mathf.Sign(dx), 1, 1);
        }
    }

    void StopMoving()
    {
        rb.linearVelocity = Vector2.zero;
        rb.constraints = RigidbodyConstraints2D.FreezeAll;
        anim.SetBool(moveHash, false);
    }

    IEnumerator AttackAndDefendRoutine()
    {
        isBusy = true;
        StopMoving();

        // 1. Tấn công
        if (player != null) FaceTarget(player.position);
        anim.SetTrigger(attackHash);

        yield return new WaitForSeconds(attackAnimDuration);

        // 2. Phòng thủ
        // Lưu ý: Code ở đây là dự phòng. 
        // Nếu bạn đã gắn Event "EnableInvincibility" trong Animation Defense thì dòng này sẽ chạy chồng lên (không sao cả).
        EnableInvincibility(); 
        anim.SetBool(defenseHash, true);

        yield return new WaitForSeconds(skillDelay);

        // 3. Tung Skill
        if (isSpawnCrabTurn)
        {
            SpawnBabyCrabs();
        }
        else
        {
            StartCoroutine(SpawnRocks());
        }

        isSpawnCrabTurn = !isSpawnCrabTurn;

        float remainingTime = defenseDuration - skillDelay;
        if (remainingTime > 0) yield return new WaitForSeconds(remainingTime);

        // Kết thúc phòng thủ
        anim.SetBool(defenseHash, false);
        DisableInvincibility(); // Tắt bất tử (Dự phòng nếu animation chưa kịp tắt)

        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        isBusy = false;
    }

    void SpawnBabyCrabs()
    {
        if (babyCrabPrefab == null) return;
        int count = Random.Range(minCrabs, maxCrabs + 1);
        for (int i = 0; i < count; i++)
        {
            float randomX = transform.position.x + Random.Range(-crabSpawnRangeX, crabSpawnRangeX);
            Vector2 spawnPos = new Vector2(randomX, transform.position.y + 2.0f);
            Instantiate(babyCrabPrefab, spawnPos, Quaternion.identity);
        }
    }

    IEnumerator SpawnRocks()
    {
        if (rockPrefab == null || rockSpawnPoints == null || rockSpawnPoints.Count == 0) yield break;
        List<Transform> availablePoints = new List<Transform>(rockSpawnPoints);

        int rocksToSpawn = Random.Range(3, 6);
        rocksToSpawn = Mathf.Min(rocksToSpawn, availablePoints.Count);

        for (int i = 0; i < rocksToSpawn; i++)
        {
            if (availablePoints.Count == 0) break;
            int randomIndex = Random.Range(0, availablePoints.Count);
            Transform targetPoint = availablePoints[randomIndex];

            if (targetPoint != null)
                Instantiate(rockPrefab, targetPoint.position, Quaternion.identity);

            availablePoints.RemoveAt(randomIndex);
            yield return new WaitForSeconds(Random.Range(0.1f, rockSpawnDelay));
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Shield"))
        {
            Vector2 contactPoint = collision.contacts[0].point;

            if (shieldHitVFX != null)
            {
                Instantiate(shieldHitVFX, contactPoint, Quaternion.identity);
            }
            Debug.Log("Crab's shield was hit!");
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Shield"))
        {
            Vector2 contactPoint = other.ClosestPoint(transform.position);

            if (shieldHitVFX != null)
            {
                Instantiate(shieldHitVFX, contactPoint, Quaternion.identity);
            }
            Debug.Log("Crab's shield was hit!");
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 center = Application.isPlaying ? (Vector3)startPos : transform.position;
        Gizmos.DrawWireSphere(center, wakeUpRange);

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(center, patrolRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}