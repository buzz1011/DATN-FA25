using UnityEngine;
using FirstGearGames.SmoothCameraShaker;

public class BossCameraShakeTrigger : MonoBehaviour
{
    public ShakeData bossSlamShake;

    // Gọi từ Animation Event
    public void ShakeGround()
    {
        if (bossSlamShake != null)
            CameraShakerHandler.Shake(bossSlamShake);
    }
}
