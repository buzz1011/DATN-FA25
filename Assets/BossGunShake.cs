using UnityEngine;
using FirstGearGames.SmoothCameraShaker;

public class BossGunShake : StateMachineBehaviour
{
    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // Không rung nếu Boss đang ở Intro Cutscene
        BossBehavior behavior = animator.GetComponent<BossBehavior>();
        if (behavior != null && behavior.enabled == false)
            return;

        // Chỉ rung nếu thật sự trong combat
        BossMovement move = animator.GetComponent<BossMovement>();
        if (move != null && move.enabled)
        {
            move.TriggerShake();
        }
    }
}
