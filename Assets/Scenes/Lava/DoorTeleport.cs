using UnityEngine;

public class DoorTeleport : MonoBehaviour
{
    [Header("Điểm dịch chuyển")]
    public Transform teleportTarget; // Vị trí mà player sẽ dịch chuyển tới

    void OnTriggerEnter2D(Collider2D other)
    {
        // Kiểm tra xem object chạm phải có tag là "Player"
        if (other.CompareTag("Player"))
        {
            // Dịch chuyển player
            other.transform.position = teleportTarget.position;
        }
    }
}
