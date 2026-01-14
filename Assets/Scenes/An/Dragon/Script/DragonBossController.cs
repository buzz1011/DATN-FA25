using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class DragonBossController : MonoBehaviour
{
    [Header("Refs")]
    public Animator animator;
    public Transform player;

    [Header("Detect Player")]
    [Tooltip("Tag của Player để tự động tìm nếu Player chưa gán")]
    public string playerTag = "Player";
    [Tooltip("Khoảng cách để rồng 'tỉnh dậy' khi Player lại gần / ngủ lại khi Player rời xa")]
    public float detectRadius = 8f;

    [Header("Tấn công trên mặt đất (Attack1 & Attack2)")]
    [Tooltip("Khoảng trễ (min,max) giữa 2 lần tấn công ngẫu nhiên khi đứng đất")]
    public Vector2 groundAttackDelay = new Vector2(2f, 4f);
    [Tooltip("Thời gian ước lượng clip Attack1 (phun lửa)")]
    public float attack1Duration = 1.0f;
    [Tooltip("Thời gian ước lượng clip Attack2 (cào đất 2 lần)")]
    public float attack2Duration = 1.2f;

    [Header("Tên parameter trong Animator")]
    [Tooltip("Bool dùng cho Ngủ <-> Idle. true = thức, false = ngủ")]
    public string hasWokenBoolName = "HasWoken";
    [Tooltip("Trigger của state Attack (phun lửa)")]
    public string attack1TriggerName = "Attack1Tri";
    [Tooltip("Trigger của state AttackDragon 2actack (2 cào đất)")]
    public string attack2TriggerName = "Attack2Tri";
    [Tooltip("Bool dùng cho anim bay. true = đang bay, false = đã hạ cánh")]
    public string flyBoolName = "IsFlying";

    [Header("Attack1 – Fire VFX")]
    public GameObject fireVfxPrefab;
    public Transform fireVfxPoint;
    public float fireVfxLife = 1f;

    [Header("Attack2 – Earth Slash VFX")]
    public GameObject slashVfxPrefab;   // EarthShatter 1
    public Transform slashVfxPoint;
    public float slashVfxLife = 0.8f;

    [Header("Flip / Facing")]
    [Tooltip("Rồng quay trái/phải bằng localScale.x")]
    public bool flipWithScale = true;

    [Tooltip("Nếu animation bay bị ngược so với idle, bật cái này để đảo hướng khi đang bay")]
    public bool invertFlyingFacing = true;

    [Header("Skill Bay & Bom")]
    [Tooltip("Bật/tắt skill bay")]
    public bool enableFlySkill = true;

    [Tooltip("Khoảng thời gian (min,max) giữa 2 lần dùng skill bay")]
    public Vector2 flyInterval = new Vector2(10f, 15f);

    [Tooltip("Điểm bay bên trái")]
    public Transform flyPointLeft;
    [Tooltip("Điểm bay bên phải")]
    public Transform flyPointRight;

    [Tooltip("Thời gian cất cánh (từ đất lên point bắt đầu bay)")]
    public float flyTakeoffDuration = 0.5f;
    [Tooltip("Thời gian hạ cánh (từ trên trời về vị trí cũ)")]
    public float flyLandingDuration = 0.5f;

    [Tooltip("Tốc độ bay giữa 2 point trái/phải")]
    public float flySpeed = 6f;

    [Tooltip("Số lần bay qua lại (ví dụ 2 = trái→phải→trái)")]
    public int flyPassCount = 2;

    [Tooltip("Khoảng thời gian giữa các đợt thả bom trong lúc bay")]
    public float bombInterval = 0.6f;

    [Tooltip("Prefab bomb (đã gắn script nổ khi rơi)")]
    public GameObject bombPrefab;
    [Tooltip("Các điểm spawn bomb trên thân rồng")]
    public Transform[] bombSpawnPoints;

    [Header("Debug")]
    public bool showFlyGizmos = true;

    // ===== INTERNAL STATE =====
    private bool _hasWoken;        // đang ở trạng thái thức (Idle/Attack/Bay) hay đang ngủ
    private bool _isActing;        // đang thực hiện 1 hành động (attack hoặc bay)
    private float _nextAttackTime; // thời điểm tấn công (ground) tiếp theo
    private float _nextFlyTime;    // thời điểm dùng skill bay tiếp theo

    private void Awake()
    {
        if (!animator)
            animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        _hasWoken = false;
        _isActing = false;
        _nextAttackTime = Mathf.Infinity;
        _nextFlyTime = Mathf.Infinity;
    }

    private void Update()
    {
        // Luôn đảm bảo có tham chiếu Player
        EnsurePlayerRef();

        float dist = float.MaxValue;
        if (player != null)
        {
            dist = Vector2.Distance(transform.position, player.position);
        }

        // 1) Nếu đang NGỦ -> check xem Player có vào phạm vi không
        if (!_hasWoken)
        {
            if (player != null && dist <= detectRadius)
            {
                WakeUp();
            }
            return;
        }

        // 2) Đang THỨC nhưng Player đã RA KHỎI PHẠM VI và rồng đang RẢNH -> cho ngủ lại
        if (!_isActing && (player == null || dist > detectRadius))
        {
            GoBackToSleep();
            return;
        }

        // 3) Nếu đang làm skill/attack thì không chọn hành động mới
        if (_isActing)
            return;

        // 4) Đã thức + rảnh -> chọn skill
        float t = Time.time;

        // Ưu tiên skill bay nếu tới giờ
        if (enableFlySkill && t >= _nextFlyTime && CanUseFlySkill())
        {
            StartCoroutine(Co_FlyAndBombSequence());
            return;
        }

        // Nếu chưa tới giờ bay thì dùng attack thường
        if (t >= _nextAttackTime)
        {
            StartCoroutine(Co_DoRandomGroundAttack());
        }
    }

    private void EnsurePlayerRef()
    {
        if (!player)
        {
            GameObject p = GameObject.FindGameObjectWithTag(playerTag);
            if (p != null)
                player = p.transform;
        }
    }

    private void WakeUp()
    {
        _hasWoken = true;
        Debug.Log("[Dragon] Phát hiện Player, tỉnh dậy!");

        if (animator && !string.IsNullOrEmpty(hasWokenBoolName))
            animator.SetBool(hasWokenBoolName, true);   // Sleep -> Idle

        ScheduleNextAttack();
        ScheduleNextFly();
    }

    private void GoBackToSleep()
    {
        Debug.Log("[Dragon] Player rời xa, rồng quay lại trạng thái ngủ.");

        _hasWoken = false;
        _isActing = false;
        _nextAttackTime = Mathf.Infinity;
        _nextFlyTime = Mathf.Infinity;

        // Tắt cờ bay nếu lỡ đang bật
        if (animator && !string.IsNullOrEmpty(flyBoolName))
            animator.SetBool(flyBoolName, false);

        // Đưa animator về state Sleep bằng cách set HasWoken = false
        if (animator && !string.IsNullOrEmpty(hasWokenBoolName))
            animator.SetBool(hasWokenBoolName, false);
    }

    private void ScheduleNextAttack()
    {
        float min = Mathf.Min(groundAttackDelay.x, groundAttackDelay.y);
        float max = Mathf.Max(groundAttackDelay.x, groundAttackDelay.y);
        float delay = Random.Range(min, max);
        _nextAttackTime = Time.time + delay;
    }

    private void ScheduleNextFly()
    {
        if (!enableFlySkill)
        {
            _nextFlyTime = Mathf.Infinity;
            return;
        }

        float min = Mathf.Min(flyInterval.x, flyInterval.y);
        float max = Mathf.Max(flyInterval.x, flyInterval.y);
        float delay = Random.Range(min, max);
        _nextFlyTime = Time.time + delay;
    }

    private bool CanUseFlySkill()
    {
        return flyPointLeft != null && flyPointRight != null &&
               bombPrefab != null && bombSpawnPoints != null &&
               bombSpawnPoints.Length > 0;
    }

    // ================== GROUND ATTACKS ==================

    private IEnumerator Co_DoRandomGroundAttack()
    {
        _isActing = true;

        // 0 = Attack1 (phun lửa), 1 = Attack2 (cào đất 2 lần)
        int choice = Random.Range(0, 2);
        yield return StartCoroutine(Co_PerformGroundAttack(choice));

        _isActing = false;
        ScheduleNextAttack();
    }

    private IEnumerator Co_PerformGroundAttack(int which)
    {
        // Luôn quay mặt về phía Player trước khi tấn công trên đất
        if (player != null)
        {
            FaceTowardsGround(player.position);
        }

        if (which == 0)
        {
            Debug.Log("[Dragon] Attack1 – phun lửa");
            if (animator && !string.IsNullOrEmpty(attack1TriggerName))
                animator.SetTrigger(attack1TriggerName);

            yield return new WaitForSeconds(attack1Duration);
        }
        else
        {
            Debug.Log("[Dragon] Attack2 – cào đất 2 lần");
            if (animator && !string.IsNullOrEmpty(attack2TriggerName))
                animator.SetTrigger(attack2TriggerName);

            yield return new WaitForSeconds(attack2Duration);
        }
    }

    // ================== FLY & BOMB SEQUENCE ==================

    private IEnumerator Co_FlyAndBombSequence()
    {
        _isActing = true;

        Debug.Log("[Dragon] SKILL BAY – bay 2 vòng & thả bom");

        Vector3 groundPos = transform.position;

        // Bật trạng thái bay trong Animator (Idle -> Fly)
        if (animator && !string.IsNullOrEmpty(flyBoolName))
            animator.SetBool(flyBoolName, true);

        // Chọn point gần nhất để bắt đầu
        Transform startPoint = flyPointLeft;
        Transform otherPoint = flyPointRight;

        if (flyPointRight && flyPointLeft &&
            Vector2.Distance(groundPos, flyPointRight.position) <
            Vector2.Distance(groundPos, flyPointLeft.position))
        {
            startPoint = flyPointRight;
            otherPoint = flyPointLeft;
        }

        // 1) Cất cánh từ mặt đất đến startPoint
        FaceTowardsFlying(startPoint.position);
        yield return MoveToPosition(startPoint.position, flyTakeoffDuration);

        // 2) Bay qua lại giữa 2 point, thả bom
        Transform current = startPoint;
        Transform target = otherPoint;
        int passes = Mathf.Max(1, flyPassCount);

        for (int i = 0; i < passes; i++)
        {
            FaceTowardsFlying(target.position);
            yield return MoveWithBombs(current.position, target.position);

            // đảo hướng cho lượt tiếp theo
            Transform tmp = current;
            current = target;
            target = tmp;
        }

        // 3) Hạ cánh về vị trí mặt đất cũ
        FaceTowardsFlying(groundPos);
        yield return MoveToPosition(groundPos, flyLandingDuration);

        // Tắt trạng thái bay -> Animator chuyển từ Fly về Idle
        if (animator && !string.IsNullOrEmpty(flyBoolName))
            animator.SetBool(flyBoolName, false);

        // Ngay sau khi đã hạ cánh, chỉnh lại hướng theo quy tắc ĐỨNG ĐẤT
        if (player != null)
            FaceTowardsGround(player.position);

        // 4) Sau khi hạ cánh, thực hiện 2 đòn tấn công dưới đất
        yield return StartCoroutine(Co_PerformGroundAttack(0)); // Attack1
        yield return StartCoroutine(Co_PerformGroundAttack(1)); // Attack2

        _isActing = false;
        ScheduleNextAttack();
        ScheduleNextFly();
    }

    private IEnumerator MoveToPosition(Vector3 targetPos, float duration)
    {
        targetPos.z = transform.position.z;

        if (duration <= 0f)
        {
            transform.position = targetPos;
            yield break;
        }

        Vector3 start = transform.position;
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / duration);
            transform.position = Vector3.Lerp(start, targetPos, k);
            yield return null;
        }

        transform.position = targetPos;
    }

        private IEnumerator MoveWithBombs(Vector3 from, Vector3 to)
    {
        from.z = transform.position.z;
        to.z = transform.position.z;

        transform.position = from;

        float bombTimer = 0f;

        while (Vector2.Distance(transform.position, to) > 0.05f)
        {
            Vector3 current = transform.position;
            Vector3 next = Vector3.MoveTowards(current, to, flySpeed * Time.deltaTime);

            // Hướng bay trên trục X
            float dirX = next.x - current.x;
            FaceFlyingByDir(dirX);   // <-- QUAY MẶT THEO HƯỚNG BAY

            transform.position = next;

            bombTimer += Time.deltaTime;
            if (bombTimer >= bombInterval)
            {
                SpawnBombs();
                bombTimer = 0f;
            }

            yield return null;
        }

        transform.position = to;
        // cuối pass, thả thêm 1 lần cho chắc
        SpawnBombs();
    }

    private void SpawnBombs()
    {
        if (bombPrefab == null || bombSpawnPoints == null)
            return;

        foreach (var p in bombSpawnPoints)
        {
            if (p == null) continue;
            Instantiate(bombPrefab, p.position, Quaternion.identity);
        }
    }

    // ================== FACING HELPERS ==================

    // Hướng chuẩn khi đứng đất (Idle / Attack)
    private void FaceTowardsGround(Vector3 target)
    {
        if (!flipWithScale) return;

        float dir = (target.x >= transform.position.x) ? 1f : -1f;
        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * dir;
        transform.localScale = s;
    }

    // Hướng khi đang bay (có thể đảo ngược nếu anim bay bị vẽ ngược)
    private void FaceTowardsFlying(Vector3 target)
    {
        if (!flipWithScale) return;

        float dir = (target.x >= transform.position.x) ? 1f : -1f;

        if (invertFlyingFacing)
            dir *= -1f;

        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * dir;
        transform.localScale = s;
    }

        // Dùng khi đang bay: quay mặt theo hướng dirX ( >0 = sang phải, <0 = sang trái )
    private void FaceFlyingByDir(float dirX)
    {
        if (!flipWithScale) return;
        if (Mathf.Abs(dirX) < 0.0001f) return;

        float dir = dirX > 0f ? 1f : -1f;

        if (invertFlyingFacing)
            dir *= -1f;

        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * dir;
        transform.localScale = s;
    }


    // ================== ANIMATION EVENTS – VFX ==================

    // Gọi từ Animation Clip Attack (phun lửa)
    public void AE_Attack1_SpawnFire()
    {
        if (fireVfxPrefab == null || fireVfxPoint == null)
            return;

        GameObject fx = Instantiate(fireVfxPrefab, fireVfxPoint.position, fireVfxPoint.rotation);

        // lật theo hướng rồng
        if (flipWithScale && transform.localScale.x < 0f)
        {
            Vector3 s = fx.transform.localScale;
            s.x *= -1f;
            fx.transform.localScale = s;
        }

        if (fireVfxLife > 0f)
            Destroy(fx, fireVfxLife);
    }

    // Gọi từ Animation Clip AttackDragon 2actack
    public void AE_Attack2_SpawnSlash()
    {
        if (slashVfxPrefab == null || slashVfxPoint == null)
            return;

        // dùng rotation gốc của prefab (EarthShatter 1 có Y = -90)
        Quaternion rot = slashVfxPrefab.transform.rotation;
        GameObject fx = Instantiate(slashVfxPrefab, slashVfxPoint.position, rot);

        // Nếu quay trái thì lật VFX lại để đất chạy chiều ngược
        if (flipWithScale && transform.localScale.x < 0f)
        {
            Vector3 s = fx.transform.localScale;
            s.x *= -1f;
            fx.transform.localScale = s;
        }

        if (slashVfxLife > 0f)
            Destroy(fx, slashVfxLife);
    }

    // ================== GIZMOS ==================
    private void OnDrawGizmosSelected()
    {
        // Vẽ vòng detect
        Gizmos.color = new Color(1f, 0.6f, 0f, 0.8f);
        Gizmos.DrawWireSphere(transform.position, detectRadius);

        if (showFlyGizmos && flyPointLeft != null && flyPointRight != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(flyPointLeft.position, flyPointRight.position);
            Gizmos.DrawWireSphere(flyPointLeft.position, 0.2f);
            Gizmos.DrawWireSphere(flyPointRight.position, 0.2f);
        }
    }
}
