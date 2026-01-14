using UnityEngine;
using FirstGearGames.SmoothCameraShaker;

public class RockImpact : MonoBehaviour
{
    public ShakeData impactShake; // kéo ShakeData vào

    private bool hasShaken = false;

    private void OnCollisionEnter2D(Collision2D col)
    {
        // Rơi xuống đất
        if (!hasShaken && col.collider.CompareTag("Ground"))
        {
            hasShaken = true;

            if (impactShake != null)
                CameraShakerHandler.Shake(impactShake);
        }
    }
}
