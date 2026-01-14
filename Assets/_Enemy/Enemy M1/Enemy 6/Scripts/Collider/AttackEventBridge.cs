using UnityEngine;

public class AttackEventBridge : MonoBehaviour
{
    public HitboxController hitbox;

    public void EnableHitbox() => hitbox.EnableHitbox();
    public void DisableHitbox() => hitbox.DisableHitbox();
}
