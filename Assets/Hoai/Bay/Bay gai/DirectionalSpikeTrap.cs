using UnityEngine;
using System.Collections;

public class DirectionalSpikeTrap : MonoBehaviour
{
    public enum StabDirection { Up, Down, Left, Right }
    public enum TrapMode { Continuous, Proximity }

    [Header("--- Cài đặt Hình ảnh (Kéo 4 object con vào đây) ---")]
    [SerializeField] private Transform spikeUp;
    [SerializeField] private Transform spikeDown;
    [SerializeField] private Transform spikeLeft;
    [SerializeField] private Transform spikeRight;

    [Header("--- Cài đặt Chung ---")]
    [Tooltip("Chọn hướng đâm (Code sẽ tự bật gai tương ứng)")]
    public StabDirection direction = StabDirection.Up;
    
    [Tooltip("Chế độ: Liên tục hoặc Khi lại gần")]
    public TrapMode trapMode = TrapMode.Continuous;

    [Header("--- Cài đặt Đâm/Rút ---")]
    public float stabDistance = 1.5f;
    public float stabSpeed = 10f;
    public float retractSpeed = 5f;
    
    [Header("--- Cài đặt Thời gian ---")]
    public float stayExtendedTime = 0.5f;
    public float waitBetweenStabs = 1.0f;
    public float proximityDelay = 2.0f; // 2s như bạn yêu cầu

    [Tooltip("Thời gian chờ ngẫu nhiên lúc bắt đầu (0 - 1s)")]
    [Range(0f, 1f)] public float maxRandomStartDelay = 1.0f; // <-- MỚI THÊM

    // Biến nội bộ
    private Transform currentActiveSpike; // Cái gai đang được chọn
    private Vector3 initialLocalPos;
    private Vector3 targetLocalPos;
    private Coroutine stabRoutine;
    private bool isProximityActivated = false;

    // Hàm này chạy ngay khi bạn chỉnh sửa trong Inspector (Editor)
    private void OnValidate()
    {
        UpdateSpikeVisuals();
    }

    // Chuyển Start thành IEnumerator để dùng yield return (chờ đợi)
    IEnumerator Start()
    {
        // 1. Chọn gai và ẩn các gai thừa
        UpdateSpikeVisuals();

        if (currentActiveSpike == null)
        {
            Debug.LogError("Chưa kéo object gai vào script! Hãy kiểm tra Inspector.");
            yield break; // Dừng luôn nếu lỗi
        }

        // 2. Thiết lập vị trí
        initialLocalPos = currentActiveSpike.localPosition; // Nên là 0,0,0
        CalculateTargetPosition();

        // 3. Chạy logic
        if (trapMode == TrapMode.Continuous)
        {
            // --- LOGIC MỚI: CHỜ NGẪU NHIÊN TRƯỚC KHI BẮT ĐẦU ---
            float randomWait = Random.Range(0f, maxRandomStartDelay);
            yield return new WaitForSeconds(randomWait);
            // ----------------------------------------------------

            stabRoutine = StartCoroutine(StabCycleRoutine());
        }
    }

    // Hàm chọn đúng gai theo hướng và ẩn mấy cái kia
    void UpdateSpikeVisuals()
    {
        // Tắt hết trước
        if (spikeUp) spikeUp.gameObject.SetActive(false);
        if (spikeDown) spikeDown.gameObject.SetActive(false);
        if (spikeLeft) spikeLeft.gameObject.SetActive(false);
        if (spikeRight) spikeRight.gameObject.SetActive(false);

        // Bật cái cần thiết dựa trên Direction
        switch (direction)
        {
            case StabDirection.Up:
                if (spikeUp) { spikeUp.gameObject.SetActive(true); currentActiveSpike = spikeUp; }
                break;
            case StabDirection.Down:
                if (spikeDown) { spikeDown.gameObject.SetActive(true); currentActiveSpike = spikeDown; }
                break;
            case StabDirection.Left:
                if (spikeLeft) { spikeLeft.gameObject.SetActive(true); currentActiveSpike = spikeLeft; }
                break;
            case StabDirection.Right:
                if (spikeRight) { spikeRight.gameObject.SetActive(true); currentActiveSpike = spikeRight; }
                break;
        }
    }

    void CalculateTargetPosition()
    {
        Vector3 dirVector = Vector3.zero;
        switch (direction)
        {
            case StabDirection.Up:    dirVector = Vector3.up; break;
            case StabDirection.Down:  dirVector = Vector3.down; break;
            case StabDirection.Left:  dirVector = Vector3.left; break;
            case StabDirection.Right: dirVector = Vector3.right; break;
        }
        targetLocalPos = initialLocalPos + (dirVector * stabDistance);
    }

    IEnumerator StabCycleRoutine()
    {
        while (true)
        {
            // Đâm ra
            while (Vector3.Distance(currentActiveSpike.localPosition, targetLocalPos) > 0.01f)
            {
                currentActiveSpike.localPosition = Vector3.MoveTowards(currentActiveSpike.localPosition, targetLocalPos, stabSpeed * Time.deltaTime);
                yield return null;
            }
            currentActiveSpike.localPosition = targetLocalPos;

            // Chờ ở đỉnh
            yield return new WaitForSeconds(stayExtendedTime);

            // Rút về
            while (Vector3.Distance(currentActiveSpike.localPosition, initialLocalPos) > 0.01f)
            {
                currentActiveSpike.localPosition = Vector3.MoveTowards(currentActiveSpike.localPosition, initialLocalPos, retractSpeed * Time.deltaTime);
                yield return null;
            }
            currentActiveSpike.localPosition = initialLocalPos;

            // Chờ hiệp sau
            yield return new WaitForSeconds(waitBetweenStabs);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (trapMode == TrapMode.Proximity && !isProximityActivated)
        {
            if (other.CompareTag("Player"))
            {
                StartCoroutine(ActivateProximityTrap());
            }
        }
    }

    IEnumerator ActivateProximityTrap()
    {
        isProximityActivated = true;
        Debug.Log("Phát hiện Player! Đếm ngược " + proximityDelay + "s...");
        
        // Chờ 2s (hoặc tùy chỉnh)
        yield return new WaitForSeconds(proximityDelay);

        if (stabRoutine == null)
        {
            stabRoutine = StartCoroutine(StabCycleRoutine());
        }
    }
}