using UnityEngine;

[RequireComponent(typeof(Animator))]
[DisallowMultipleComponent]
public class EnemyController : MonoBehaviour
{
    [Header("References")]
    public EnemyAttackSO attackSO;
    [HideInInspector] public Animator animator;
    [HideInInspector] public Transform player;
    [HideInInspector] public AttackManager attackManager;

    [Header("Visual / Facing")]
    [Tooltip("Kéo child chứa Sprite/Animator vào đây để chỉ flip phần hình, tránh lật collider. Nếu để trống sẽ flip root.")]
    public Transform visual;
    [Tooltip("Sprite gốc nhìn sang phải? Nếu sprite gốc nhìn trái thì bỏ tick.")]
    public bool spriteFacesRight = true;
    private Vector3 visualBaseScale = Vector3.one;

    private StateMachine stateMachine;

    [Header("Tuning")]
    public float attackCooldown = 0.05f;                 // nghỉ giữa 2 lần Angry
    [HideInInspector] public float nextAttackAllowedTime; // thời điểm cho phép Angry tiếp theo


    private void Awake()
    {
        animator = GetComponent<Animator>();
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p) player = p.transform;

        attackManager = GetComponent<AttackManager>(); // optional
        if (visual == null) visual = transform;        // fallback: flip root
        visualBaseScale = visual.localScale;

        stateMachine = new StateMachine();
    }

    private void Start()
    {
        stateMachine.Initialize(new BeeIdleState(this, stateMachine));
    }

    private void Update()
    {
        if (player == null)
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p) player = p.transform;
        }
        stateMachine.CurrentState?.LogicUpdate();
    }

    public bool IsPlayerInRange(float range)
    {
        if (player == null) return false;
        return Vector2.Distance(transform.position, player.position) <= range;
    }

    public void MoveTowards(Vector2 target, float speed)
    {
        transform.position = Vector2.MoveTowards(transform.position, target, speed * Time.deltaTime);
    }

    public void FaceTo(Vector2 target)
    {
        float dx = target.x - transform.position.x;
        if (Mathf.Abs(dx) < 0.0001f) return;

        bool wantRight = dx > 0f;
        var s = visualBaseScale;
        float sign = (spriteFacesRight ? 1f : -1f) * (wantRight ? 1f : -1f);
        s.x = Mathf.Abs(s.x) * sign;
        visual.localScale = s;
    }

    private void OnDrawGizmosSelected()
    {
        if (attackSO == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackSO.attack.detectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackSO.attack.attackRange);
    }
}
