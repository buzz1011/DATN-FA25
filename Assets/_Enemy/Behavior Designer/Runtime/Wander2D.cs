using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

[TaskCategory("Custom/Movement2D")]
public class Wander2D : Action
{
    public SharedFloat radius = 4f;
    public SharedFloat speed = 2f;
    public SharedFloat changeDirInterval = 1.2f;

    Vector2 center, dir;
    float t;

    public override void OnStart()
    {
        center = transform.position;
        PickDir(); t = 0f;
    }

    void PickDir()
    {
        float a = Random.Range(0f, Mathf.PI * 2f);
        dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
    }

    public override TaskStatus OnUpdate()
    {
        t += Time.deltaTime;
        if (t >= changeDirInterval.Value) { PickDir(); t = 0f; }

        Vector2 pos = transform.position;
        Vector2 next = pos + dir * speed.Value * Time.deltaTime;

        if (Vector2.Distance(center, next) > radius.Value)
            dir = (center - next).normalized;

        transform.position = next;
        return TaskStatus.Running;
    }
}
