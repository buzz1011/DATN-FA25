using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

/// <summary>
/// Base class dùng chung cho mọi Action của PhoenixBoss trong Behavior Designer.
/// </summary>
[TaskCategory("Boss/Phoenix")]
public abstract class PhoenixActionBase : Action
{
    // Dùng Tooltip của Behavior Designer, không phải Unity
    [BehaviorDesigner.Runtime.Tasks.Tooltip("Player sẽ lấy từ Global Variable 'Player'.")]
    public SharedGameObject playerObject;

    protected PhoenixBoss boss;

    public override void OnAwake()
    {
        // Lấy script PhoenixBoss trên cùng GameObject
        boss = GetComponent<PhoenixBoss>();
        if (boss == null)
        {
            Debug.LogError("[PhoenixActionBase] Không tìm thấy PhoenixBoss trên " + gameObject.name);
        }
    }

    /// <summary>
    /// Trả về Transform của Player nếu có.
    /// </summary>
    protected Transform PlayerTransform
    {
        get
        {
            if (playerObject == null || playerObject.Value == null)
                return null;

            return playerObject.Value.transform;
        }
    }
}
