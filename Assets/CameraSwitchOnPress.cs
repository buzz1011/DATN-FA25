using UnityEngine;
using Unity.Cinemachine;
using System.Collections;
using FirstGearGames.SmoothCameraShaker; // <-- thêm

public class CameraSwitchOnPress : MonoBehaviour
{
    [Header("Camera Setting")]
    public CinemachineCamera playerCam;
    public CinemachineCamera eventCam;
    public float stayDuration = 5f;

    [Header("Input")]
    public KeyCode interactKey = KeyCode.E;

    [Header("Shake (Smooth Camera Shaker)")]
    public ShakeData shakeData; // <-- kéo file ShakeData vào đây

    private bool onEvent = false;

    void OnTriggerStay2D(Collider2D col)
    {
        if (!col.CompareTag("Player")) return;

        if (Input.GetKeyDown(interactKey) && !onEvent)
        {
            StartCoroutine(SwitchCamera());
        }
    }

    IEnumerator SwitchCamera()
    {
        onEvent = true;

        // Bật camera event
        eventCam.Priority = 100;
        playerCam.Priority = 0;

        // Rung 1 cái ngay sau khi chuyển cam
        if (shakeData != null)
            CameraShakerHandler.Shake(shakeData);

        yield return new WaitForSeconds(stayDuration);

        // Trả lại camera người chơi
        eventCam.Priority = 0;
        playerCam.Priority = 100;

        onEvent = false;
    }
}
