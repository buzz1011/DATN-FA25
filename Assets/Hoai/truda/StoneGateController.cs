using UnityEngine;
using System.Collections;

public class StoneGateController : MonoBehaviour
{
    [Header("Cấu hình Khối Đá")]
    // Kéo 4 viên hàng trên vào đây theo thứ tự Trái -> Phải
    public Transform[] topRowBlocks; 
    // Kéo 4 viên hàng dưới vào đây theo thứ tự Trái -> Phải
    public Transform[] bottomRowBlocks;

    [Header("Thông số chuyển động")]
    public float moveDistance = 2.0f; // Khoảng cách di chuyển lên/xuống
    public float moveSpeed = 2.0f;    // Tốc độ di chuyển
    public float delayBetweenColumns = 0.3f; // Thời gian chờ giữa các cột mở

    [Header("Hiệu ứng")]
    public GameObject dustEffectPrefab; // Prefab hiệu ứng bụi (Particle System)
    public float shakeDuration = 0.2f;
    public float shakeMagnitude = 0.1f;

    private bool isOpening = false;

    // Hàm này sẽ được gọi từ trụ đá
    public void OpenGate()
    {
        if (isOpening) return;
        StartCoroutine(OpenSequenceRoutine());
    }

    private IEnumerator OpenSequenceRoutine()
    {
        isOpening = true;

        // Duyệt qua từng cột (giả sử có 4 cột)
        for (int i = 0; i < topRowBlocks.Length; i++)
        {
            // 1. Rung camera nhẹ mỗi lần 1 cột mở
            // if (CameraShakeTruDa.Instance != null)
            //     CameraShakeTruDa.Instance.Shake(shakeDuration, shakeMagnitude);

            AudioManager.Instance.PlaySFX("Boom");

            // 2. Tạo hiệu ứng bụi tại vị trí cột đó (nếu có prefab)
            if (dustEffectPrefab != null)
            {
                // Tạo bụi ở giữa 2 viên đá trên và dưới
                Vector3 spawnPos = (topRowBlocks[i].position + bottomRowBlocks[i].position) / 2;
                Instantiate(dustEffectPrefab, spawnPos, Quaternion.identity);
            }

            // 3. Bắt đầu di chuyển viên trên và viên dưới CÙNG LÚC
            StartCoroutine(MoveBlock(topRowBlocks[i], Vector3.up));
            StartCoroutine(MoveBlock(bottomRowBlocks[i], Vector3.down));

            // 4. Chờ một chút rồi mới mở cột tiếp theo (tạo hiệu ứng lượn sóng trái qua phải)
            yield return new WaitForSeconds(delayBetweenColumns);
        }
    }

    // Coroutine di chuyển mượt mà từng viên đá
    private IEnumerator MoveBlock(Transform block, Vector3 direction)
    {
        Vector3 startPos = block.position;
        Vector3 targetPos = startPos + (direction * moveDistance);
        float t = 0;

        while (t < 1)
        {
            t += Time.deltaTime * moveSpeed;
            block.position = Vector3.Lerp(startPos, targetPos, t);
            yield return null;
        }
        block.position = targetPos; // Chốt vị trí cuối cho chính xác
    }
}