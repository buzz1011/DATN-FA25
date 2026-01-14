using UnityEngine;

public class PoisonMushroom : MonoBehaviour
{
    [Header("Khói độc")]
    public PoisonCloudArea cloud;   // tham chiếu tới child PoisonCloud
    public float interval = 2f;     // 2s phun 1 lần

    [Header("Sen kẽ")]
    [Tooltip("Độ trễ cho LẦN PHUN ĐẦU TIÊN (giây). Sau đó cứ interval lặp lại.")]
    public float firstShotDelay = 0f;

    float _timer;
    bool _firstShotDone = false;

    void Start()
    {
        // lần đầu dùng firstShotDelay, nếu = 0 thì phun ngay
        _timer = firstShotDelay;
    }

    void Update()
    {
        _timer -= Time.deltaTime;

        if (_timer <= 0f)
        {
            if (cloud != null)
            {
                cloud.Activate();   // gọi khói phun lên
            }

            // Sau lần đầu, các lần sau dùng đúng interval
            _firstShotDone = true;
            _timer = interval;
        }
    }
}
