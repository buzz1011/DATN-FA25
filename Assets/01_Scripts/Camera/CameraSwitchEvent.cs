using UnityEngine;
using Unity.Cinemachine;
using System.Collections;

public class CameraSwitchEvent : MonoBehaviour
{
    [Header("Cameras")]
    public CinemachineCamera playerCam;
    public CinemachineCamera eventCam;

    [Header("Timing")]
    public float eventDuration = 3f;

    private bool triggered = false;

    // 🟢 Hàm này để tránh lỗi khi UI / Animation / script khác gọi Play()
    public void Play()
    {
        if (!triggered)
            StartCoroutine(CameraSequence());
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (triggered) return;
        if (!collision.CompareTag("Player")) return;

        triggered = true;
        StartCoroutine(CameraSequence());
    }

    IEnumerator CameraSequence()
    {
        // Bật cam sự kiện
        eventCam.Priority = 50;
        playerCam.Priority = 10;

        yield return new WaitForSeconds(eventDuration);

        // Trả về cam player
        eventCam.Priority = 10;
        playerCam.Priority = 50;
    }
}
