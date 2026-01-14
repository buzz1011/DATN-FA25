using UnityEngine;
using System.Collections;

public class SwingingMovement : MonoBehaviour
{
    [Header("Chọn Chế Độ")]
    [Tooltip("Nếu TÍCH: Chỉ lên xuống. Nếu BỎ TÍCH: Chỉ lắc.")]
    public bool useVerticalMove = false; 

    [Header("Cấu hình Dao Động (Lắc)")]
    public float speed = 2.0f;        
    public float maxAngle = 45.0f;    
    public float timeOffset = 0f;

    [Header("Cấu hình Lên Xuống")]
    public float verticalDistance = 1.5f; 
    public float verticalSpeed = 1.0f;    

    [Header("Cấu hình Ngẫu Nhiên")]
    [Tooltip("Thời gian lệch pha tối đa (giây). 0.7s nghĩa là lệch từ 0-0.7s")]
    public float randomStartDelay = 0.7f; // <-- MỚI

    [Header("Cấu hình Va Chạm")]
    public float slowMotionFactor = 0.1f; 

    // Biến nội bộ
    private float currentTimer = 0f;
    private float speedMultiplier = 1.0f; 
    private Coroutine slowRoutine;
    private Vector3 startPosition; 
    private Quaternion startRotation; 

    void Start()
    {
        startPosition = transform.position;
        startRotation = transform.rotation;

        // --- MỚI: TẠO SỰ KHÁC BIỆT NGAY TỪ ĐẦU ---
        // Cộng thêm một khoảng thời gian ngẫu nhiên từ 0 đến 0.7s vào bộ đếm
        // Điều này làm cho bẫy "bắt đầu" ở một vị trí khác nhau trong chu kỳ dao động
        currentTimer += Random.Range(0f, randomStartDelay);
    }

    void Update()
    {
        // Cộng thời gian (tính cả slow motion)
        currentTimer += Time.deltaTime * speedMultiplier;

        if (useVerticalMove)
        {
            // --- CHẾ ĐỘ 1: CHỈ LÊN XUỐNG ---
            
            // 1. Tính toán vị trí Y
            // (currentTimer đã được cộng lệch pha nên mỗi bẫy sẽ ở độ cao khác nhau lúc đầu)
            float yOffset = Mathf.Sin((currentTimer + timeOffset) * verticalSpeed) * verticalDistance;
            transform.position = startPosition + new Vector3(0, yOffset, 0);

            // 2. Khóa góc xoay
            transform.rotation = startRotation;
        }
        else
        {
            // --- CHẾ ĐỘ 2: CHỈ LẮC QUA LẠI ---

            // 1. Tính toán góc xoay Z
            float angle = maxAngle * Mathf.Sin((currentTimer + timeOffset) * speed);
            transform.rotation = Quaternion.Euler(0f, 0f, angle);

            // 2. Khóa vị trí
            transform.position = startPosition;
        }
    }

    public void ApplyHitSlow(float duration)
    {
        if (slowRoutine != null) StopCoroutine(slowRoutine);
        slowRoutine = StartCoroutine(SlowDownRoutine(duration));
    }

    IEnumerator SlowDownRoutine(float duration)
    {
        speedMultiplier = slowMotionFactor; 
        yield return new WaitForSeconds(duration); 
        speedMultiplier = 1.0f; 
        slowRoutine = null;
    }
}