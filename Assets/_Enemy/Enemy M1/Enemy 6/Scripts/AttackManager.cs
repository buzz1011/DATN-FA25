using UnityEngine;

[DisallowMultipleComponent]
public class AttackManager : MonoBehaviour
{
    [SerializeField] private EnemyAttackSO attackSO;
    private static readonly EnemyAttackSO.AttackPattern Fallback = new EnemyAttackSO.AttackPattern();

    public EnemyAttackSO.AttackPattern Data => attackSO != null ? attackSO.attack : Fallback;

    public float DetectionRange => Data.detectionRange;
    public float AttackRange    => Data.attackRange;
    public float AttackDuration => Data.attackDuration;
    public float Speed          => Data.speed;
    public float ApproachSpeed => Mathf.Max(0.6f,
    (Data.approachSpeed > 0f ? Data.approachSpeed : Data.speed));
    public string AnimAttack    => string.IsNullOrEmpty(Data.animationTrigger) ? "BeeAngry" : Data.animationTrigger;

    private void Reset()
    {
        var ec = GetComponent<EnemyController>();
        if (ec && attackSO == null) attackSO = ec.attackSO;
    }

    
}
