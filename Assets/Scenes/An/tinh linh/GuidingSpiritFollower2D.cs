using UnityEngine;

/// <summary>
/// ======================= TINH LINH DẪN WAYPOINT + ĐỢI 2m + QUAY VỀ 4m + HOLD KHI PLAYER IDLE + NO GUIDE ZONE =======================
/// 
/// ✅ Hành vi chính:
/// - Dẫn đường bằng Waypoints (Route_Main/WP_00, WP_01...).
/// - Player tới gần waypoint (playerReachRadius) -> qua waypoint tiếp theo (có allowSkip).
///
/// ✅ Giữ khoảng cách:
/// - Nếu tinh linh cách player > waitDistance (2m) -> tinh linh đứng đợi (không bay tiếp point).
/// - Nếu tinh linh cách player > returnDistance (4m) -> tinh linh bay về player + hiện TB sai đường.
/// - Khi quay về gần <= returnDoneDistance -> tắt TB và hoạt động lại bình thường.
///
/// ✅ Player không di chuyển:
/// - Nếu holdWhenPlayerIdle = true và player đứng yên >= idleHoldDelay -> tinh linh đứng gần player (không dẫn point).
///
/// ✅ VÙNG ĐẶC BIỆT (Hang boss, cutscene...):
/// - Nếu noGuideZone = true -> tinh linh CHỈ follow player, KHÔNG dẫn point (bỏ qua waypoint).
///   (Biến này sẽ được bật/tắt bởi script SpiritNoGuideZone2D)
///
/// ✅ Debug Gizmos:
/// - Vẽ vòng: waitDistance (xanh), returnDistance (đỏ), returnDoneDistance (vàng), playerReachRadius (cyan).
///
/// NOTE:
/// - KHÔNG sửa Movement.
/// - Bạn cần tạo Route_Main và các con waypoint WP_00... hoặc kéo routeRoot.
/// =======================================================================================================================
/// </summary>
[DisallowMultipleComponent]
public class GuidingSpirit_PointLeashWaitReturn2D : MonoBehaviour
{
    // ======================= A) PLAYER (AUTO FIND) =======================
    [Header("A) Player (Auto Find)")]
    public Transform player;
    public string playerTag = "Player";

    [Tooltip("NOTE: Nếu không kéo Rigidbody2D thì script vẫn chạy (dùng delta position để detect move).")]
    public Rigidbody2D playerRb;

    [Tooltip("NOTE: Ngưỡng vận tốc để coi là player đang di chuyển (rb).")]
    public float moveVelThreshold = 0.05f;

    [Tooltip("NOTE: Nếu không có rb thì dùng dịch chuyển mỗi frame để detect move.")]
    public float moveDeltaThreshold = 0.0015f;

    // ======================= B) ROUTE / WAYPOINTS =======================
    [Header("B) Route / Waypoints")]
    [Tooltip("NOTE: Kéo Route_Main (cha chứa WP_00, WP_01...) vào đây. Nếu trống sẽ auto Find theo tên Route_Main.")]
    public Transform routeRoot;

    [Tooltip("NOTE: TRUE = tự lấy waypoint theo thứ tự con trong routeRoot.")]
    public bool autoBuildFromRouteRoot = true;

    [Tooltip("NOTE: Player tới gần waypoint này (m) -> coi như đạt -> qua waypoint tiếp.")]
    public float playerReachRadius = 2.2f;

    [Tooltip("NOTE: TRUE = cho phép skip: player tới gần waypoint phía sau vẫn nhận.")]
    public bool allowSkip = true;

    [Tooltip("NOTE: Quét tối đa bao nhiêu waypoint phía trước để nhận skip.")]
    public int skipScanAhead = 12;

    [Tooltip("NOTE: Cooldown sau khi tăng progress (tránh nhảy liên tục).")]
    public float advanceCooldown = 0.15f;

    [Tooltip("NOTE: Tinh linh bay cao hơn waypoint bao nhiêu.")]
    public float pointHeight = 1.0f;

    // ======================= C) ĐỨNG GẦN PLAYER KHI IDLE =======================
    [Header("C) Hold Near Player (khi Player idle)")]
    [Tooltip("NOTE: Bật = player đứng yên -> tinh linh đứng gần player (không dẫn point).")]
    public bool holdWhenPlayerIdle = true;

    [Tooltip("NOTE: Player đứng yên bao lâu mới bắt đầu hold (tránh flicker).")]
    public float idleHoldDelay = 0.15f;

    [Tooltip("NOTE: Offset khi tinh linh đứng gần player (idle).")]
    public Vector2 idleHoldOffset = new Vector2(1.0f, 0.9f);

    // ======================= D) VÙNG ĐẶC BIỆT (NO GUIDE) =======================
    [Header("D) Special Zone (No Guide)")]
    [Tooltip("NOTE: TRUE = đang ở hang boss/vùng đặc biệt -> tinh linh chỉ follow player, KHÔNG dẫn waypoint.")]
    public bool noGuideZone = false;

    [Tooltip("NOTE: Offset khi follow player trong vùng noGuideZone.")]
    public Vector2 noGuideOffset = new Vector2(1.0f, 0.9f);

    // ======================= E) DISTANCES (ĐỢI / QUAY VỀ) =======================
    [Header("E) Distances (đợi / quay về)")]
    [Tooltip("NOTE: Nếu tinh linh cách player > 2m -> đứng đợi, không bay tiếp waypoint.")]
    public float waitDistance = 2f;

    [Tooltip("NOTE: Nếu tinh linh cách player > 4m -> bay về player + bật TB sai đường.")]
    public float returnDistance = 4f;

    [Tooltip("NOTE: Khi quay về gần <= khoảng này -> tắt TB, hoạt động bình thường.")]
    public float returnDoneDistance = 1.8f;

    // ======================= F) SPEED / ACCEL =======================
    [Header("F) Speed (tốc độ bay)")]
    [Tooltip("NOTE: Tốc độ bay khi dẫn waypoint.")]
    public float leadMoveSpeed = 3.5f;

    [Tooltip("NOTE: Tốc độ bay khi hold/follow gần player.")]
    public float holdMoveSpeed = 4.5f;

    [Tooltip("NOTE: Tốc độ bay khi quay về player.")]
    public float returnMoveSpeed = 7f;

    [Tooltip("NOTE: Gia tốc tăng/giảm tốc mượt.")]
    public float accel = 18f;

    [Tooltip("NOTE: Giới hạn tốc độ tối đa (0 = không giới hạn).")]
    public float maxSpeed = 0f;

    // ======================= G) HOVER =======================
    [Header("G) Hover (nhấp nhô nhẹ)")]
    public float hoverAmp = 0.08f;
    public float hoverFreq = 2.2f;

    // ======================= H) RETURN TARGET NEAR PLAYER =======================
    [Header("H) Return target near Player")]
    public float returnFrontDistance = 1.0f;
    public float returnHeight = 0.9f;

    // ======================= I) TB / ICON OPTIONAL =======================
    [Header("I) Popup/Warning (Optional)")]
    public GameObject wrongDirPopup;
    public SpriteRenderer warningRenderer;
    public Transform warningAnchor;
    public Vector2 warningOffset = new Vector2(0f, 1.6f);

    // ======================= J) DEBUG GIZMOS =======================
    [Header("J) Debug Gizmos")]
    public bool drawGizmos = true;

    // ======================= K) 2D Z FIX =======================
    [Header("K) 2D Z Fix")]
    public float fixedZ = 0f;

    // ======================= RUNTIME =======================
    private Transform[] _wps;
    private int _idx = 0;
    private float _nextAdvanceTime = 0f;

    private float _curSpeed = 0f;

    private enum Mode { Leading, Waiting, Returning, HoldingNearPlayer }
    private Mode _mode = Mode.Leading;

    private Vector3 _waitHoldPos;

    private Vector3 _lastPlayerPos;
    private float _idleTimer = 0f;

    void Awake()
    {
        AutoBind();
        BuildWaypointsIfNeeded();

        _lastPlayerPos = player ? player.position : Vector3.zero;

        SetPopup(false);
        SetWarning(false);
    }

    void OnEnable()
    {
        AutoBind();
        BuildWaypointsIfNeeded();

        _idx = 0;
        _nextAdvanceTime = 0f;
        _mode = Mode.Leading;
        _curSpeed = 0f;

        _lastPlayerPos = player ? player.position : Vector3.zero;
        _idleTimer = 0f;

        SetPopup(false);
        SetWarning(false);
    }

    // ======================= AUTO FIND =======================
    void AutoBind()
    {
        if (!player)
        {
            var go = GameObject.FindGameObjectWithTag(playerTag);
            if (go) player = go.transform;
        }

        if (player && !playerRb)
            playerRb = player.GetComponent<Rigidbody2D>();

        if (!routeRoot)
        {
            var rr = GameObject.Find("Route_Main");
            if (rr) routeRoot = rr.transform;
        }

        if (!warningAnchor) warningAnchor = player;
    }

    // ======================= BUILD WAYPOINT LIST =======================
    void BuildWaypointsIfNeeded()
    {
        if (!autoBuildFromRouteRoot) return;
        if (!routeRoot) { _wps = null; return; }

        int n = routeRoot.childCount;
        if (n <= 0) { _wps = null; return; }

        _wps = new Transform[n];
        for (int i = 0; i < n; i++)
            _wps[i] = routeRoot.GetChild(i);
    }

    void LateUpdate()
    {
        if (!player)
        {
            AutoBind();
            if (!player) return;
        }

        UpdateWarningWorldPosition();

        // NOTE: Player moving?
        bool playerMoving = IsPlayerMoving();

        // NOTE: idle timer
        if (!playerMoving) _idleTimer += Time.deltaTime;
        else _idleTimer = 0f;

        // NOTE: nếu có waypoint -> update progress để "tới gần là qua"
        if (_wps != null && _wps.Length > 0)
            UpdateProgressByPlayerPosition();

        // ======================= (0) NO GUIDE ZONE ưu tiên cao nhất =======================
        // NOTE: Trong hang boss/vùng đặc biệt -> tinh linh CHỈ follow player, KHÔNG dẫn point
        if (noGuideZone)
        {
            SetPopup(false);
            SetWarning(false);

            Vector3 followTarget = GetFollowTargetNearPlayer(noGuideOffset);
            MoveTo(followTarget, holdMoveSpeed);

            _lastPlayerPos = player.position;
            return;
        }

        // NOTE: khoảng cách player <-> spirit
        float distPS = Vector2.Distance(player.position, transform.position);

        // ======================= (1) RETURN nếu quá xa > returnDistance =======================
        if (distPS > returnDistance)
        {
            if (_mode != Mode.Returning)
            {
                _mode = Mode.Returning;
                _curSpeed = 0f;

                SetPopup(true);
                SetWarning(true);
            }
        }
        else if (_mode == Mode.Returning)
        {
            if (distPS <= returnDoneDistance)
            {
                _mode = Mode.Leading;
                _curSpeed = 0f;

                SetPopup(false);
                SetWarning(false);
            }
        }
        else
        {
            // ======================= (2) HOLD nếu player idle =======================
            bool shouldHoldIdle = holdWhenPlayerIdle && (_idleTimer >= idleHoldDelay);

            if (shouldHoldIdle)
            {
                _mode = Mode.HoldingNearPlayer;
            }
            else
            {
                // ======================= (3) WAIT nếu spirit > waitDistance =======================
                if (distPS > waitDistance)
                {
                    if (_mode != Mode.Waiting)
                    {
                        _mode = Mode.Waiting;
                        _curSpeed = 0f;
                        _waitHoldPos = transform.position;
                    }
                }
                else
                {
                    _mode = Mode.Leading;
                }
            }
        }

        // ======================= (4) HÀNH VI THEO MODE =======================
        if (_mode == Mode.Returning)
        {
            Vector3 retTarget = GetReturnTargetNearPlayer();
            MoveTo(retTarget, returnMoveSpeed);
            _lastPlayerPos = player.position;
            return;
        }

        if (_mode == Mode.HoldingNearPlayer)
        {
            // NOTE: đứng gần player (idle) -> không dẫn point
            Vector3 holdTarget = GetFollowTargetNearPlayer(idleHoldOffset);
            MoveTo(holdTarget, holdMoveSpeed);

            SetPopup(false);
            SetWarning(false);

            _lastPlayerPos = player.position;
            return;
        }

        if (_mode == Mode.Waiting)
        {
            // NOTE: đứng đợi tại chỗ + hover nhẹ
            float hover = Mathf.Sin(Time.time * (Mathf.PI * 2f) * hoverFreq) * hoverAmp;
            transform.position = new Vector3(_waitHoldPos.x, _waitHoldPos.y + hover, fixedZ);
            _lastPlayerPos = player.position;
            return;
        }

        // ======================= (LEADING) BAY TỚI WAYPOINT =======================
        if (_wps == null || _wps.Length == 0)
        {
            // NOTE: không có waypoint -> đứng gần player
            MoveTo(GetFollowTargetNearPlayer(idleHoldOffset), holdMoveSpeed);
            _lastPlayerPos = player.position;
            return;
        }

        Transform wp = GetPoint(_idx);
        if (!wp)
        {
            _lastPlayerPos = player.position;
            return;
        }

        float h = Mathf.Sin(Time.time * (Mathf.PI * 2f) * hoverFreq) * hoverAmp;
        Vector3 wpTarget = new Vector3(wp.position.x, wp.position.y + pointHeight + h, fixedZ);

        MoveTo(wpTarget, leadMoveSpeed);

        _lastPlayerPos = player.position;
    }

    // ======================= PLAYER MOVING CHECK =======================
    bool IsPlayerMoving()
    {
        if (playerRb)
        {
#if UNITY_6000_0_OR_NEWER
            return Mathf.Abs(playerRb.linearVelocity.x) > moveVelThreshold || Mathf.Abs(playerRb.linearVelocity.y) > moveVelThreshold;
#else
            return Mathf.Abs(playerRb.velocity.x) > moveVelThreshold || Mathf.Abs(playerRb.velocity.y) > moveVelThreshold;
#endif
        }

        float d = (player.position - _lastPlayerPos).sqrMagnitude;
        return d > (moveDeltaThreshold * moveDeltaThreshold);
    }

    // ======================= WAYPOINT PROGRESS =======================
    void UpdateProgressByPlayerPosition()
    {
        if (Time.time < _nextAdvanceTime) return;

        int cur = Mathf.Clamp(_idx, 0, _wps.Length - 1);

        if (allowSkip)
        {
            int end = Mathf.Min(_wps.Length - 1, cur + Mathf.Max(0, skipScanAhead));
            int bestHit = -1;

            for (int i = cur; i <= end; i++)
            {
                if (!_wps[i]) continue;
                float d = Vector2.Distance(player.position, _wps[i].position);
                if (d <= playerReachRadius) bestHit = i; // NOTE: lấy waypoint xa nhất player chạm được
            }

            if (bestHit >= 0)
            {
                _idx = Mathf.Min(bestHit + 1, _wps.Length - 1);
                _nextAdvanceTime = Time.time + advanceCooldown;
                return;
            }
        }

        Transform wp = GetPoint(cur);
        if (!wp) return;

        float distToCur = Vector2.Distance(player.position, wp.position);
        if (distToCur <= Mathf.Max(0.01f, playerReachRadius))
        {
            _idx = Mathf.Min(_idx + 1, _wps.Length - 1);
            _nextAdvanceTime = Time.time + advanceCooldown;
        }
    }

    Transform GetPoint(int i)
    {
        if (_wps == null || _wps.Length == 0) return null;
        i = Mathf.Clamp(i, 0, _wps.Length - 1);
        return _wps[i];
    }

    // ======================= TARGETS =======================
    Vector3 GetFollowTargetNearPlayer(Vector2 offset)
    {
        // NOTE: theo hướng mặt (dấu scale.x)
        int dir = (player.localScale.x >= 0f) ? 1 : -1;

        float h = Mathf.Sin(Time.time * (Mathf.PI * 2f) * hoverFreq) * hoverAmp;
        Vector3 p = player.position;

        return new Vector3(
            p.x + dir * Mathf.Abs(offset.x),
            p.y + offset.y + h,
            fixedZ
        );
    }

    Vector3 GetReturnTargetNearPlayer()
    {
        int dir = (player.localScale.x >= 0f) ? 1 : -1;

        float h = Mathf.Sin(Time.time * (Mathf.PI * 2f) * hoverFreq) * hoverAmp;
        Vector3 p = player.position;

        return new Vector3(
            p.x + dir * returnFrontDistance,
            p.y + returnHeight + h,
            fixedZ
        );
    }

    // ======================= MOVE (ACCEL SMOOTH) =======================
    void MoveTo(Vector3 target, float targetSpeed)
    {
        _curSpeed = Mathf.MoveTowards(_curSpeed, targetSpeed, Mathf.Max(0.01f, accel) * Time.deltaTime);
        float spd = (maxSpeed > 0f) ? Mathf.Min(_curSpeed, maxSpeed) : _curSpeed;

        float step = Mathf.Max(0.01f, spd) * Time.deltaTime;
        Vector3 next = Vector3.MoveTowards(transform.position, target, step);
        transform.position = new Vector3(next.x, next.y, fixedZ);
    }

    // ======================= POPUP / WARNING =======================
    void SetPopup(bool on)
    {
        if (wrongDirPopup) wrongDirPopup.SetActive(on);
    }

    void SetWarning(bool on)
    {
        if (warningRenderer) warningRenderer.enabled = on;
    }

    void UpdateWarningWorldPosition()
    {
        if (!warningRenderer) return;
        if (!warningAnchor) warningAnchor = player;
        if (!warningAnchor) return;

        Vector3 a = warningAnchor.position;
        warningRenderer.transform.position = new Vector3(
            a.x + warningOffset.x,
            a.y + warningOffset.y,
            warningRenderer.transform.position.z
        );

        // NOTE: giữ icon không flip theo scale âm
        Vector3 s = warningRenderer.transform.localScale;
        s.x = Mathf.Abs(s.x);
        warningRenderer.transform.localScale = s;
        warningRenderer.transform.rotation = Quaternion.identity;
    }

    // ======================= GIZMOS =======================
    void OnDrawGizmosSelected()
    {
        if (!drawGizmos) return;

        if (player)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(player.position, waitDistance);

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(player.position, returnDistance);

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(player.position, returnDoneDistance);
        }

        if (routeRoot && routeRoot.childCount > 0)
        {
            int idx = Mathf.Clamp(_idx, 0, routeRoot.childCount - 1);
            Transform wp = routeRoot.GetChild(idx);
            if (wp)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawWireSphere(wp.position, playerReachRadius);

                if (player)
                {
                    Gizmos.color = Color.white;
                    Gizmos.DrawLine(player.position, wp.position);
                }
            }
        }
    }
}
