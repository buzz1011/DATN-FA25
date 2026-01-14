using UnityEngine;

public class LamppostManager : MonoBehaviour
{
    public static LamppostManager Instance;

    public bool hasLightStone = false; // Đã có đá chưa

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void PickUpStone()
    {
        hasLightStone = true;
        Debug.Log("Lamppost: Đã nhặt Đá Ánh Sáng!");
    }

    public bool TryUseStone()
    {
        if (hasLightStone)
        {
            hasLightStone = false; // Dùng xong mất luôn
            return true;
        }
        return false;
    }
}