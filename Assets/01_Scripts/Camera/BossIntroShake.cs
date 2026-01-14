using UnityEngine;
using FirstGearGames.SmoothCameraShaker;

public class BossIntroShake : StateMachineBehaviour
{
    [Header("Shake Preset")]
    public ShakeData shakeData;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (shakeData != null)
        {
            // Chỉ rung 1 lần khi vào intro animation
            CameraShakerHandler.Shake(shakeData);
        }
    }
}
