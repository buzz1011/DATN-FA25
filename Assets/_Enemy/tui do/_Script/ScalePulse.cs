using UnityEngine;

public class ScalePulse : MonoBehaviour
{
    private Vector3 originalScale;

    [Header("Cài đặt Hiệu ứng")]
    [Tooltip("Tốc độ phóng to/thu nhỏ (ví dụ: 2.0)")]
    [SerializeField] private float speed = 2f;

    [Tooltip("Kích thước nhỏ nhất (tính theo tỷ lệ, 1.0 là kích thước gốc)")]
    [SerializeField] private float minScale = 0.8f;

    [Tooltip("Kích thước lớn nhất (tính theo tỷ lệ, 1.0 là kích thước gốc)")]
    [SerializeField] private float maxScale = 1.2f;

    void Start()
    {
        originalScale = transform.localScale;
    }

    void Update()
    {

        float sineWave = Mathf.Sin(Time.time * speed);
        float interpolationFactor = (sineWave + 1f) / 2f;
        float targetScaleFactor = Mathf.Lerp(minScale, maxScale, interpolationFactor);
        transform.localScale = originalScale * targetScaleFactor;
    }
}