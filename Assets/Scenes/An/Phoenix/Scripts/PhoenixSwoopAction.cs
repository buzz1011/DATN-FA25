using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

/// <summary>
/// Action: Phoenix bay vòng cung xuống tấn công (Swoop).
/// Gọi hàm StartSwoopAttack() của PhoenixBoss,
/// và trả Running cho tới khi boss.IsPerformingAction = false.
/// </summary>
[TaskCategory("Boss/Phoenix")]
public class PhoenixSwoopAction : PhoenixActionBase
{
    private bool started;

    public override void OnStart()
    {
        started = false;

        if (boss == null)
            return;

        // Nếu playerObject rỗng nhưng trong boss đã có player, sync lại
        if (PlayerTransform == null && boss.player != null)
        {
            playerObject.Value = boss.player.gameObject;
        }

        // Nếu đang cooldown hoặc đang làm hành động khác thì FAIL
        if (!boss.CanSwoop() || boss.IsPerformingAction)
            return;

        // Bắt đầu skill
        boss.StartSwoopAttack();
        started = true;
    }

    public override TaskStatus OnUpdate()
    {
        if (boss == null)
            return TaskStatus.Failure;

        // Không start được skill (do cooldown hoặc thiếu player)
        if (!started)
            return TaskStatus.Failure;

        // Trong khi coroutine Swoop đang chạy
        if (boss.IsPerformingAction)
            return TaskStatus.Running;

        // Hết skill
        return TaskStatus.Success;
    }

    public override void OnEnd()
    {
        started = false;
    }
}
