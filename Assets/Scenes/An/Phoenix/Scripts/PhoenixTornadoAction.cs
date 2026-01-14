using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

/// <summary>
/// Action: Phoenix dùng skill lốc xoáy.
/// - Gọi boss.StartTornadoSkill()
/// - Trong khi đang thực hiện skill: trả về Running
/// - Khi skill xong: trả về Success
/// - Nếu không cast được (cooldown / thiếu player): Failure
/// </summary>
[TaskCategory("Boss/Phoenix")]
public class PhoenixTornadoAction : PhoenixActionBase
{
    private bool started;

    public override void OnStart()
    {
        started = false;

        if (boss == null)
            return;

        // Nếu Shared playerObject đang rỗng nhưng boss.player có,
        // thì sync qua cho chắc.
        if (PlayerTransform == null && boss.player != null)
        {
            playerObject.Value = boss.player.gameObject;
        }

        // Nếu đang cooldown hoặc đang cast skill khác → không dùng skill này
        if (!boss.CanTornado() || boss.IsPerformingAction)
            return;

        // Bắt đầu skill lốc xoáy
        boss.StartTornadoSkill();
        started = true;
    }

    public override TaskStatus OnUpdate()
    {
        if (boss == null)
            return TaskStatus.Failure;

        // Không start được (do cooldown, thiếu player, v.v.)
        if (!started)
            return TaskStatus.Failure;

        // Trong lúc coroutine CoTornadoSkill đang chạy
        if (boss.IsPerformingAction)
            return TaskStatus.Running;

        // Skill đã kết thúc
        return TaskStatus.Success;
    }

    public override void OnEnd()
    {
        started = false;
    }
}
