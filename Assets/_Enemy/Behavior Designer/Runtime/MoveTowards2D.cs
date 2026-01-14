using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

[TaskCategory("Custom/Movement2D")]
public class MoveTowards2D : Action
{
    public SharedGameObject target;
    public SharedFloat speed = 5f;
    public SharedFloat stopDistance = 0.3f;

    Transform self;

    public override void OnStart() { self = transform; }

    public override TaskStatus OnUpdate()
    {
        if (target == null || target.Value == null) return TaskStatus.Failure;
        Vector2 pos = self.position;
        Vector2 dst = target.Value.transform.position;
        float dist = Vector2.Distance(pos, dst);
        if (dist <= stopDistance.Value) return TaskStatus.Success;

        Vector2 dir = (dst - pos).normalized;
        self.position = pos + dir * speed.Value * Time.deltaTime;
        return TaskStatus.Running;
    }
}
