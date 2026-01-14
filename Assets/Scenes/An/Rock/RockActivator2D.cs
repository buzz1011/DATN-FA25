using UnityEngine;

public class RockActivator2D : MonoBehaviour
{
    [Header("Refs")]
    public RollingRock2D rock;          // Kéo viên đá vào đây
    public string playerTag = "Player"; // Tag của Player

    [Header("Options")]
    public bool destroyTriggerAfterUse = true;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag)) return;
        if (rock == null) return;

        rock.Release();  // Gọi đúng hàm Release() trong RollingRock2D

        if (destroyTriggerAfterUse)
        {
            Destroy(gameObject);
        }
    }
}
