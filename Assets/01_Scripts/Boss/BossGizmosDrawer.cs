#if UNITY_EDITOR
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(BossBehavior))]
public class BossGizmosDrawer : MonoBehaviour
{
    private BossBehavior boss;
    private BossDetection detection;

    [Header("Offset Tùy Chỉnh Vị Trí (tùy chọn)")]
    public Vector2 detectOffset = Vector2.zero;
    public Vector2 rocketOffset = Vector2.zero;

    private void OnDrawGizmos()
    {
        if (boss == null)
            boss = GetComponent<BossBehavior>();
        if (detection == null)
            detection = GetComponent<BossDetection>();
        if (boss == null) return;

        Vector3 pos = transform.position;

        // 🔴 Detect Range (kích hoạt chiến đấu)
        if (detection != null)
        {
            Gizmos.color = new Color(1f, 0f, 0f, 0.35f);
            Gizmos.DrawWireSphere(pos + (Vector3)detectOffset, detection.detectRange);
        }

        // 🟣 Rocket Skill Range (vùng random rơi đá)
        if (boss.rocketRange > 0)
        {
            Gizmos.color = new Color(0.7f, 0f, 1f, 0.25f);
            Gizmos.DrawWireSphere(pos + (Vector3)rocketOffset, boss.rocketRange);
        }

        // ⚪ Tâm Boss
        Gizmos.color = Color.white;
        Gizmos.DrawSphere(pos, 0.05f);
    }
}
#endif
