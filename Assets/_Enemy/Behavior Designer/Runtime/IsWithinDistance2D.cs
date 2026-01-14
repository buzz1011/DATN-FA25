using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

[TaskCategory("Custom/Conditionals2D")]
public class IsWithinDistance2D : Conditional
{
    public SharedGameObject target;
    public SharedFloat range = 2f;

    public override TaskStatus OnUpdate()
    {
        if (target == null || target.Value == null) return TaskStatus.Failure;
        float d = Vector2.Distance(transform.position, target.Value.transform.position);
        return d <= range.Value ? TaskStatus.Success : TaskStatus.Failure;
    }
}
