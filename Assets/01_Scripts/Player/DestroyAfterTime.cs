using UnityEngine;

public class DestroyAfterTime : MonoBehaviour
{
    // Thời gian tồn tại của object (tính bằng giây)
    // Bạn có thể thay đổi giá trị này trong Inspector cho mỗi prefab
    public float lifetime = 0.5f;

    // Hàm Start được gọi một lần khi object được tạo ra
    void Start()
    {
        // Lệnh này sẽ hủy Game Object chứa script này 
        // sau một khoảng thời gian bằng giá trị của 'lifetime'
        Destroy(gameObject, lifetime);
    }
}