using UnityEngine;

public class BeeIdleState : EnemyState
{
    private static readonly int HashIdle = Animator.StringToHash("BeeIdle");

    // cache thông số
    private float detectRange;
    private float attackRange;
    private float approachSpeed;

    // arrive + chống nháy
    private const float slowDownRadiusFactor = 0.75f;  // chậm dần khi còn cách vòng đỏ ~75% attackRange
    private const float minSpeedNearTarget   = 0.25f;  // tốc độ tối thiểu khi sát vòng đỏ
    private const float accelTime            = 0.30f;  // thời gian tăng tốc mượt
    private const float attackEnterHold      = 0.12f;  // giữ trong vòng đỏ bấy nhiêu giây mới vào Angry
    private const float attackEnterBuffer    = 0.05f;  // vào “sâu” hơn vòng đỏ chút để khỏi nháy

    private float slowDownRadius;
    private float currentSpeed;
    private float timeInRed;

    public BeeIdleState(EnemyController enemy, StateMachine sm) : base(enemy, sm) { }

    public override void Enter()
    {
        enemy.animator.Play(HashIdle);

        // đọc dữ liệu từ AttackManager (nếu có) hoặc SO
        if (enemy.attackManager != null)
        {
            detectRange   = enemy.attackManager.DetectionRange;
            attackRange   = enemy.attackManager.AttackRange;
            approachSpeed = enemy.attackManager.ApproachSpeed;
        }
        else
        {
            var a = enemy.attackSO.attack;
            detectRange   = a.detectionRange;
            attackRange   = a.attackRange;
            approachSpeed = a.approachSpeed > 0f ? a.approachSpeed : a.speed;
        }

        slowDownRadius = Mathf.Max(0.2f, attackRange * slowDownRadiusFactor);
        currentSpeed   = 0f;
        timeInRed      = 0f;
    }

    public override void LogicUpdate()
    {
        if (enemy.player == null) return;

        Vector2 pos    = enemy.transform.position;
        Vector2 target = enemy.player.position;
        float dist     = Vector2.Distance(pos, target);

        if (dist > detectRange)
        {
            // ngoài vòng vàng: đứng lơ lửng
            return;
        }

        // trong vòng vàng: tiến lại (đập cánh, không đổi anim)
        enemy.FaceTo(target);

        // arrive: gần vòng đỏ thì chậm dần
        float targetSpeed;
        if (dist <= attackRange + slowDownRadius)
        {
            float t = Mathf.InverseLerp(attackRange + 0.001f,
                                        attackRange + slowDownRadius,
                                        Mathf.Max(dist, attackRange + 0.001f));
            targetSpeed = Mathf.Lerp(minSpeedNearTarget, approachSpeed, t);
        }
        else
        {
            targetSpeed = approachSpeed;
        }

        // accel mượt
        float accel = approachSpeed / Mathf.Max(0.05f, accelTime);
        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, accel * Time.deltaTime);

        enemy.MoveTowards(target, currentSpeed);

        // kiểm tra vào vòng đỏ “sâu” + giữ đủ lâu + qua cooldown mới vào Angry
        if (dist <= (attackRange - attackEnterBuffer))
        {
            timeInRed += Time.deltaTime;
            if (timeInRed >= attackEnterHold && Time.time >= enemy.nextAttackAllowedTime)
            {
                stateMachine.ChangeState(new BeeAngryState(enemy, stateMachine));
            }
        }
        else
        {
            timeInRed = 0f;
        }
    }
}
