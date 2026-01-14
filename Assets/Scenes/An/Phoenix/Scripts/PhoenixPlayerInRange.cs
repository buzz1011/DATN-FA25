using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

/// <summary>
/// Conditional: trả SUCCESS nếu Player ở trong bán kính range, ngược lại FAILURE.
/// Dùng để thay cho Within Distance của Movement Pack.
/// </summary>
[TaskCategory("Boss/Phoenix")]
public class PhoenixPlayerInRange : Conditional
{
    // Tham chiếu Player (sẽ gán = Global.Player trong Behavior Designer)
    public SharedGameObject playerObject;

    // Bán kính phát hiện
    public float range = 10f;

    public override TaskStatus OnUpdate()
    {
        if (playerObject == null || playerObject.Value == null)
        {
            // Không có Player → coi như không thấy
            return TaskStatus.Failure;
        }

        // Lấy vị trí boss và player (2D nên chỉ dùng X,Y)
        Vector2 selfPos = transform.position;
        Vector2 playerPos = playerObject.Value.transform.position;

        float dist = Vector2.Distance(selfPos, playerPos);

        // Trong tầm → SUCCESS, ngoài tầm → FAILURE
        return dist <= range ? TaskStatus.Success : TaskStatus.Failure;
    }
}
