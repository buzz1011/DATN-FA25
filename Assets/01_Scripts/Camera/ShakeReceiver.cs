using UnityEngine;

public class ShakeReceiver : MonoBehaviour
{
    public void Shake()
    {
        if (CameraShake1.instance != null)
            CameraShake1.instance.Shake(0.5f, 0.15f);
        else
            Debug.LogWarning("Không tìm thấy CameraShake Instance!");
    }
}
