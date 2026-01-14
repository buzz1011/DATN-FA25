using UnityEngine;

public class HintTrigger : MonoBehaviour
{
    [Header("Nội dung hint")]
    [TextArea(2, 5)]
    public string message = "Hãy khám phá map...";
    public float displayTime = 3f;

    private bool triggered = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Khi Player (đã gán Tag "Player") chạm vào vùng trigger
        if (!triggered && collision.CompareTag("Player"))
        {
            triggered = true;

            // Gọi HintManager để hiển thị text
            if (HintManager.Instance != null)
            {
                HintManager.Instance.ShowHint(message, displayTime);
            }
        }
    }
}
