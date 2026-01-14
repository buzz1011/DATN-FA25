using UnityEngine;

[CreateAssetMenu(menuName = "Enemy/AttackData")]
public class EnemyAttackSO : ScriptableObject
{
    [System.Serializable]
    public class AttackPattern
    {
        [Header("Ranges")]
        public float detectionRange = 5f;    // vòng vàng (đuổi)
        public float attackRange = 4f;     // vòng đỏ (tấn công)

        [Header("Timings / Speeds")]
        public float attackDuration = 0.45f;  // thời lượng 1 nhịp đánh
        public float speed = 4f;             // tốc độ khi tấn công/áp sát
        public float approachSpeed = 7f;     // tốc độ đuổi ở BeeFly (<=0 thì dùng speed)

        [Header("Animator")]
        public string animationTrigger = "BeeAngry"; // tên clip tấn công
    }

    public AttackPattern attack = new AttackPattern();
}
