using UnityEngine;

public class SlashEffect : MonoBehaviour
{
    public float lifetime = 0.3f;

    void Start()
    {
        Destroy(gameObject, lifetime); // tự hủy sau lifetime
    }
}
