using UnityEngine;

public class BugPartItem : MonoBehaviour
{
    [Header("Loại bộ phận")]
    // 0: Đầu, 1: Tay, 2: Chân
    public int partIndex = 0; 

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (BugQuestManager.Instance != null)
            {
                BugQuestManager.Instance.CollectPart(partIndex);
                Destroy(gameObject); // Biến mất sau khi nhặt
            }
        }
    }
}