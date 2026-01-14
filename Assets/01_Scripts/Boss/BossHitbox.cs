using FirstGearGames.SmoothCameraShaker;
using UnityEngine;

public class BossHitbox : MonoBehaviour
{
    public int damage = 1;
    public bool enableShake = false;  
    public ShakeData shakeData;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        var hp = other.GetComponent<PlayerHealth>();
        if (hp) hp.TakeDamage(damage);

        // ✅ Chỉ rung khi enableShake = true
        if (enableShake && shakeData != null)
            CameraShakerHandler.Shake(shakeData);
    }
}
