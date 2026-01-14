using UnityEngine;

public class LoLungObject : MonoBehaviour
{
    [Header("Cấu hình Lơ Lửng")]
    public float floatSpeed = 2f;       // tốc độ đung đưa
    public float floatHeight = 0.2f;    // biên độ lên xuống
    public float floatSide = 0.1f;      // biên độ trái phải (nếu muốn)

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        float y = Mathf.Sin(Time.time * floatSpeed) * floatHeight;
        float x = Mathf.Cos(Time.time * floatSpeed * 0.7f) * floatSide;

        transform.position = new Vector3(
            startPos.x + x,
            startPos.y + y,
            startPos.z
        );
        //  Hiển thị quest khi vào gameplay
        // if (QuestManager.Instance != null)
        // AudioManager.Instance.PlayMusic("GameTheme2");
        //     QuestManager.Instance.SetQuest("New quest!", "Thu thập mảnh chia khoá thứ nhất.");

    }
}
