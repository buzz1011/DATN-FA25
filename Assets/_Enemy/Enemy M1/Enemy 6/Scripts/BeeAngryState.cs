using UnityEngine;

public class BeeAngryState : EnemyState
{
    private static readonly int HashIdle  = Animator.StringToHash("BeeIdle");

    private float followRange, attackRange, moveSpeed;
    private int   hashAttack;
    private float startTime;

    // Thoát sớm một chút để không “đứng khung” ở frame cuối
    private const float earlyExitNormalized = 0.92f;  // 92% clip
    private const float minActiveTime       = 0.05f;  // tránh đọc normalizedTime quá sớm
    private const float blendOutTime        = 0.06f;  // crossfade mượt
    private const float stopDistance        = 0.10f;  // không dí sát quá

    public BeeAngryState(EnemyController enemy, StateMachine sm) : base(enemy, sm) { }

    public override void Enter()
    {
        // Lấy data
        if (enemy.attackManager != null)
        {
            followRange = enemy.attackManager.DetectionRange;
            attackRange = enemy.attackManager.AttackRange;
            moveSpeed   = enemy.attackManager.Speed;
            hashAttack  = Animator.StringToHash(enemy.attackManager.AnimAttack);
        }
        else
        {
            var a = enemy.attackSO.attack;
            followRange = a.detectionRange;
            attackRange = a.attackRange;
            moveSpeed   = a.speed;
            hashAttack  = Animator.StringToHash(string.IsNullOrEmpty(a.animationTrigger) ? "BeeAngry" : a.animationTrigger);
        }

        // Play đòn tấn công có crossfade để vào state mượt
        enemy.animator.CrossFade(hashAttack, 0.05f, 0, 0f);

        if (enemy.player) enemy.FaceTo(enemy.player.position);
        startTime = Time.time;
    }

    public override void LogicUpdate()
    {
        if (enemy.player == null)
        {
            SmoothBackToIdle();
            return;
        }

        Vector2 target = enemy.player.position;
        float dist = Vector2.Distance(enemy.transform.position, target);

        // Ra hẳn khỏi vòng vàng => về Idle ngay
        if (dist > followRange)
        {
            SmoothBackToIdle();
            return;
        }

        enemy.FaceTo(target);

        // Trong lúc đánh vẫn “đè” nhẹ để không bị đứng hình
        if (dist > stopDistance)
            enemy.MoveTowards(target, moveSpeed);

        // Sau khi clip gần hết thì crossfade về Idle (không chờ đúng 100% để tránh “đơ 1 nhịp”)
        if (Time.time - startTime >= minActiveTime && IsAttackClipPast(earlyExitNormalized))
        {
            EndAttackAndReturn();
        }
    }

    private bool IsAttackClipPast(float t)
    {
        var info = enemy.animator.GetCurrentAnimatorStateInfo(0);
        // Chỉ khi đang phát đúng clip tấn công mới xét normalizedTime
        return info.shortNameHash == hashAttack && info.normalizedTime >= t;
    }

    private void SmoothBackToIdle()
    {
        // Crossfade mượt, set cooldown, rồi về Idle (Idle sẽ tự áp sát nếu còn trong vòng vàng)
        enemy.animator.CrossFade(HashIdle, blendOutTime, 0);
        enemy.nextAttackAllowedTime = Time.time + enemy.attackCooldown;
        stateMachine.ChangeState(new BeeIdleState(enemy, stateMachine));
    }

    private void EndAttackAndReturn()
    {
        // Kết thúc đòn đánh theo clip thực tế (không dùng timer),
        // crossfade về Idle để không bị “đứng khung” 1 frame.
        SmoothBackToIdle();
    }
}
