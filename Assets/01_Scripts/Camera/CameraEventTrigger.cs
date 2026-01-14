using UnityEngine;
using Unity.Cinemachine;
using System.Collections;

public class CameraEventTrigger : MonoBehaviour
{
    [Header("Cameras")]
    public CinemachineCamera playerCam;
    public CinemachineCamera eventCam;

    [Header("Gate Timing")]
    public float gateAnimTime = 5f;

    private bool triggered = false;

    public void PlayCutscene()   // <<=== Gọi hàm này khi nhấn E
    {
        if (triggered) return;
        triggered = true;
        StartCoroutine(CutsceneRoutine());
    }

    IEnumerator CutsceneRoutine()
    {
        // ↳ Bật Event camera
        eventCam.Priority = 50;
        playerCam.Priority = 10;

        Debug.Log("📷 Camera switched to EventCam");

        // ↳ Chờ animation sập cầu
        yield return new WaitForSeconds(gateAnimTime);

        // ↳ Trả camera về Player
        eventCam.Priority = 10;
        playerCam.Priority = 50;

        Debug.Log("📷 Camera switched back to PlayerCam");
    }
}
