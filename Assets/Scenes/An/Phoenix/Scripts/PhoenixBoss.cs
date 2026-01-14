using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class PhoenixBoss : MonoBehaviour
{
    [Header("Target / Detect")]
    public Transform player;              // Tham chiếu tới Player (nếu null sẽ tự tìm theo tag "Player")
    public float detectRange = 10f;       // Khoảng phát hiện để chuyển tâm bay lượn bám theo Player
    float baseScaleX = 1f;                // Lưu scale X gốc để flip mặt cho đúng

    [Header("Idle hover")]
    public float hoverRadius = 2f;               // Bán kính elip trên trục X (bay vòng vòng)
    public float hoverVerticalAmplitude = 1.2f;  // Biên độ nhấp nhô theo trục Y
    public float hoverSpeed = 1.5f;              // Tốc độ quay góc hoverAngle
    public float idleMoveSpeed = 5f;             // Tốc độ di chuyển khi bay lượn

    [Header("Swoop attack (vòng cung)")]
    public float swoopHorizontalDistance = 6f;   // Boss lao ngang bao xa (theo X)
    public float swoopVerticalDrop = 4f;         // Boss lao xuống thấp bao nhiêu (theo Y)
    public float swoopDuration = 1.2f;           // Thời gian đi hết đường cong Bezier
    public float swoopPreDelay = 0.2f;           // Delay nhỏ trước khi lao (để trùng khớp với animation)
    public float swoopCooldown = 3f;             // Thời gian hồi lại skill Swoop

    [Header("Swoop bằng waypoint (tùy chọn)")]
    public bool useSwoopWaypoints = false;   // Bật = dùng 2 điểm bên dưới, Tắt = xài kiểu cũ
    public Transform swoopStartPoint;        // Điểm bắt đầu lao
    public Transform swoopEndPoint;          // Điểm kết thúc lao

    [Header("Skill 1 - Lốc xoáy")]
    public Transform tornadoSpawn;               // Điểm spawn lốc xoáy
    public GameObject tornadoPrefab;             // Prefab lốc xoáy
    public float tornadoDelay = 0.4f;            // Delay từ lúc vung cánh → spawn tornado
    public float tornadoHoverTime = 0.8f;        // Thời gian đứng yên sau khi spawn lốc
    public float tornadoCooldown = 6f;           // Thời gian hồi lại skill tornado

    [Header("Skill 2 - Bay ngang thả bom lửa")]
    public Transform bombSpawn;                  // Điểm thả bom (thường gắn dưới bụng chim)
    public GameObject bombPrefab;                // Prefab bom lửa
    public float bombRunWidth = 12f;             // Độ rộng đường bay ngang quanh đầu Player
    public float bombHeightAbovePlayer = 4f;     // Độ cao so với đầu Player
    public float bombRunSpeed = 8f;              // Tốc độ bay ngang
    public float bombDropInterval = 0.4f;        // Khoảng thời gian giữa 2 quả bom
    public float bombCooldown = 6f;              // Thời gian hồi skill BombRun

    [Header("Debug")]
    public bool debugLogs = false;               // Bật lên nếu muốn log debug

    Animator anim;
    Rigidbody2D rb;
    Vector2 homePos;
    float hoverAngle;
    bool isPerformingAction;
    bool facingRight = true;

    float lastSwoopTime;
    float lastTornadoTime;
    float lastBombTime;

    // TRIGGER phải trùng tên parameter trong Animator
    static readonly int TrigAttack = Animator.StringToHash("AttackTrig");
    static readonly int TrigSkill1 = Animator.StringToHash("Skill1Trig");
    static readonly int TrigSkill2 = Animator.StringToHash("Skill2Trig");

    // cho Behavior Designer đọc
    public bool IsPerformingAction => isPerformingAction;

    void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        // lưu lại độ lớn scale X gốc (có thể âm hoặc dương)
        baseScaleX = transform.localScale.x;
        if (Mathf.Abs(baseScaleX) < 0.0001f)
            baseScaleX = 1f; // tránh trường hợp scale = 0
    }

    void Start()
    {
        // nếu chưa set player thì tự tìm theo tag
        if (!player)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p) player = p.transform;
        }

        homePos = transform.position;
    }

    void FixedUpdate()
    {
        // Khi không đang dùng skill thì chỉ bay lượn
        if (!isPerformingAction)
            IdleHover();
    }

    // =============== BAY LƯỢN IDLE ===============

    void IdleHover()
    {
        hoverAngle += hoverSpeed * Time.fixedDeltaTime;

        // elip quanh tâm
        Vector2 offset = new Vector2(
            Mathf.Cos(hoverAngle) * hoverRadius,
            Mathf.Sin(hoverAngle) * hoverVerticalAmplitude
        );

        // tâm: bình thường quanh homePos, nếu player gần thì tâm X = player.x
        Vector2 center = homePos;
        if (player && Vector2.Distance(player.position, homePos) < detectRange)
            center = new Vector2(player.position.x, homePos.y);

        Vector2 target = center + offset;
        Vector2 dir = target - rb.position;

        if (dir.sqrMagnitude > 0.0001f)
        {
            Vector2 vel = dir.normalized * idleMoveSpeed;
            rb.MovePosition(rb.position + vel * Time.fixedDeltaTime);

            if (vel.x != 0)
                SetFacing(vel.x > 0);
        }
    }

    void SetFacing(bool faceRight)
{
    facingRight = faceRight;

    // Đảm bảo phoenix luôn đứng thẳng, không bị nghiêng / úp đầu
    transform.rotation = Quaternion.identity;

    var s = transform.localScale;
    float absX = Mathf.Abs(s.x);

    // Sprite gốc của em đang nhìn TRÁI khi scale.x > 0
    // => Muốn nhìn PHẢI thì cho scale.x âm
    if (faceRight)
    {
        // nhìn về PHẢI
        s.x = -absX;
    }
    else
    {
        // nhìn về TRÁI
        s.x = absX;
    }

    transform.localScale = s;
}


    /// <summary>
    /// Trả về hướng từ boss tới player trên trục X:
    ///  1  = player ở bên phải hoặc trùng X
    /// -1  = player ở bên trái
    /// </summary>
    int GetPlayerDir()
    {
        if (!player)
        {
            // không có player thì dùng hướng đang có
            return facingRight ? 1 : -1;
        }

        return (player.position.x >= transform.position.x) ? 1 : -1;
    }

    // cho node điều kiện trong BT nếu sau này muốn xài
    public bool IsPlayerInDetectRange()
    {
        if (!player) return false;
        return Vector2.Distance(player.position, transform.position) <= detectRange;
    }

    // =============== SKILL 1: SWOOP ===============

    public bool CanSwoop()
    {
        return Time.time >= lastSwoopTime + swoopCooldown;
    }

    public void StartSwoopAttack()
    {
        if (isPerformingAction || !player || !CanSwoop()) return;

        lastSwoopTime = Time.time;
        StartCoroutine(CoSwoopAttack());
    }

    IEnumerator CoSwoopAttack()
    {
        isPerformingAction = true;

        Vector2 p0; // điểm bắt đầu đường cong
        Vector2 p2; // điểm kết thúc đường cong

        // ================== CHẾ ĐỘ 1: DÙNG 2 WAYPOINT ==================
        if (useSwoopWaypoints && swoopStartPoint != null && swoopEndPoint != null)
        {
            // 1) Bay tới điểm start (swoopStartPoint)
            Vector2 start = swoopStartPoint.position;
            while (Vector2.Distance(rb.position, start) > 0.05f)
            {
                Vector2 dir = start - rb.position;
                Vector2 vel = dir.normalized * idleMoveSpeed;
                rb.MovePosition(rb.position + vel * Time.fixedDeltaTime);

                if (vel.x != 0)
                    SetFacing(vel.x > 0);

                yield return new WaitForFixedUpdate();
            }

            // Đặt p0, p2 từ 2 waypoint
            p0 = start;
            p2 = swoopEndPoint.position;
        }
        // ================== CHẾ ĐỘ 2: KIỂU CŨ – BÁM THEO PLAYER ==================
        else
        {
            // 1) Bay lên trên đầu player 1 đoạn (như code cũ của bạn)
            Vector2 above = new Vector2(player.position.x, player.position.y + swoopVerticalDrop);
            while (Vector2.Distance(rb.position, above) > 0.05f)
            {
                Vector2 dir = above - rb.position;
                Vector2 vel = dir.normalized * idleMoveSpeed;
                rb.MovePosition(rb.position + vel * Time.fixedDeltaTime);

                if (vel.x != 0)
                    SetFacing(vel.x > 0);

                yield return new WaitForFixedUpdate();
            }

            p0 = above;

            // Xác định điểm kết thúc p2 dựa vào hướng player (code cũ)
            float dirX = Mathf.Sign(player.position.x - above.x);
            if (dirX == 0) dirX = facingRight ? 1 : -1;

            p2 = above + new Vector2(dirX * swoopHorizontalDistance, -swoopVerticalDrop);
        }

        // ===== ĐỢI TELEGRAPH + PLAY ANIM TẤN CÔNG =====
        yield return new WaitForSeconds(swoopPreDelay);
        anim.SetTrigger(TrigAttack);

        // Quay mặt theo hướng from p0 -> p2
        float faceDirX = Mathf.Sign(p2.x - p0.x);
        if (faceDirX == 0)
            faceDirX = facingRight ? 1 : -1;
        SetFacing(faceDirX > 0);

        // ===== TÍNH ĐIỂM P1 ĐỂ TẠO CUNG CONG GIỮA P0 VÀ P2 =====
        Vector2 mid = (p0 + p2) / 2f;
        // swoopVerticalDrop quyết định độ cong – kéo control point xuống dưới
        Vector2 p1 = mid + Vector2.down * swoopVerticalDrop;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.fixedDeltaTime / swoopDuration;
            t = Mathf.Clamp01(t);

            // Công thức Bezier bậc 2
            Vector2 pos =
                Mathf.Pow(1 - t, 2) * p0 +
                2 * (1 - t) * t * p1 +
                Mathf.Pow(t, 2) * p2;

            rb.MovePosition(pos);
            yield return new WaitForFixedUpdate();
        }

        yield return new WaitForSeconds(0.2f);
        isPerformingAction = false;
    }

    // =============== SKILL 2: LỐC XOÁY ===============

    public bool CanTornado()
    {
        return Time.time >= lastTornadoTime + tornadoCooldown;
    }

    public void StartTornadoSkill()
    {
        if (isPerformingAction || !CanTornado()) return;

        lastTornadoTime = Time.time;
        StartCoroutine(CoTornadoSkill());
    }

    IEnumerator CoTornadoSkill()
    {
        isPerformingAction = true;

        // Lấy hướng từ boss -> player
        int dir = GetPlayerDir();

        // Quay mặt boss về phía player (Animator cũng flip theo)
        SetFacing(dir > 0);

        // Chơi anim Skill1
        anim.SetTrigger(TrigSkill1);

        // Đợi animation vung cánh
        yield return new WaitForSeconds(tornadoDelay);

        // Spawn lốc tại điểm spawn
        if (tornadoPrefab && tornadoSpawn)
{
    GameObject obj = Instantiate(tornadoPrefab, tornadoSpawn.position, Quaternion.identity);

    // Lấy script cả trên root lẫn trong con
    PhoenixTornado tornado = obj.GetComponentInChildren<PhoenixTornado>();
    if (tornado != null)
    {
        tornado.Initialize(dir);   // 1 = qua phải, -1 = qua trái
    }
}


        // Boss đứng yên 1 chút sau khi tạo lốc
        yield return new WaitForSeconds(tornadoHoverTime);

        isPerformingAction = false;
    }

    // =============== SKILL 3: BAY NGANG THẢ BOM ===============

    public bool CanBombRun()
    {
        return Time.time >= lastBombTime + bombCooldown;
    }

    public void StartBombRun()
    {
        if (isPerformingAction || !player || !CanBombRun()) return;

        lastBombTime = Time.time;
        StartCoroutine(CoBombRun());
    }

    IEnumerator CoBombRun()
    {
        isPerformingAction = true;

        float half = bombRunWidth * 0.5f;
        Vector2 left = new Vector2(player.position.x - half, player.position.y + bombHeightAbovePlayer);
        Vector2 right = new Vector2(player.position.x + half, player.position.y + bombHeightAbovePlayer);

        // chọn điểm xuất phát gần boss hơn
        float dLeft = Vector2.Distance(rb.position, left);
        float dRight = Vector2.Distance(rb.position, right);
        Vector2 start = dLeft < dRight ? left : right;
        Vector2 end = (start == left) ? right : left;

        // bay đến start
        while (Vector2.Distance(rb.position, start) > 0.05f)
        {
            Vector2 dir = start - rb.position;
            Vector2 vel = dir.normalized * bombRunSpeed;
            rb.MovePosition(rb.position + vel * Time.fixedDeltaTime);
            if (vel.x != 0) SetFacing(vel.x > 0);
            yield return new WaitForFixedUpdate();
        }

        SetFacing(end.x > start.x);
        anim.SetTrigger(TrigSkill2);

        float distance = Vector2.Distance(start, end);
        float duration = distance / bombRunSpeed;
        float t = 0f;
        float dropTimer = 0f;

        while (t < duration)
        {
            t += Time.fixedDeltaTime;
            dropTimer += Time.fixedDeltaTime;

            Vector2 pos = Vector2.Lerp(start, end, t / duration);
            rb.MovePosition(pos);

            if (dropTimer >= bombDropInterval)
            {
                dropTimer = 0f;
                if (bombPrefab && bombSpawn)
                    Instantiate(bombPrefab, bombSpawn.position, Quaternion.identity);
            }

            yield return new WaitForFixedUpdate();
        }

        yield return new WaitForSeconds(0.2f);
        isPerformingAction = false;
    }
}
