using UnityEngine;

public class CameraTriggerCaller : MonoBehaviour
{
    public CameraSwitchEvent camEvent;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        camEvent.Play();
        Destroy(gameObject); // tránh gọi lại + không bị chạy nhiều lần
    }
}
