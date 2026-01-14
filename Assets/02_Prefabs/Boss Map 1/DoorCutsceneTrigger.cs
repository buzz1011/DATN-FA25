using UnityEngine;
using System.Collections;
using Unity.Cinemachine;

public class DoorCutsceneTrigger : MonoBehaviour
{
    [Header("Cameras")]
    public CinemachineCamera playerCam;
    public CinemachineCamera gateCam;

    [Header("Gate Animator")]
    public Animator gateAnimator;
    public string openTrigger = "Open";

    [Header("Timing")]
    [Min(0f)] public float startDelay = 0f;          // Delay trước khi bắt đầu cutscene (trước khi đổi cam)
    [Min(0f)] public float openAnimDelay = 0f;       // Delay sau khi đổi cam rồi mới trigger anim mở cửa
    [Min(0f)] public float cameraStayTime = 3f;      // Thời gian giữ camera gate

    private bool played = false;
    private Coroutine routine;

    public void PlayDoorCutscene()
    {
        if (played) return;
        played = true;

        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(CutsceneRoutine());
    }

    IEnumerator CutsceneRoutine()
    {
        // 0️⃣ Đợi trước khi bắt đầu (đợi boss animation chết, v.v.)
        if (startDelay > 0f)
            yield return new WaitForSeconds(startDelay);

        // 1️⃣ Chuyển camera sang Gate/Event cam
        if (gateCam != null) gateCam.Priority = 30;
        if (playerCam != null) playerCam.Priority = 10;

        // 2️⃣ Đợi thêm rồi mới mở cửa (nếu muốn)
        if (openAnimDelay > 0f)
            yield return new WaitForSeconds(openAnimDelay);

        // 3️⃣ Gọi animation mở cửa
        if (gateAnimator != null)
            gateAnimator.SetTrigger(openTrigger);

        // 4️⃣ Đợi xem cutscene xong
        if (cameraStayTime > 0f)
            yield return new WaitForSeconds(cameraStayTime);

        // 5️⃣ Trả camera về player
        if (playerCam != null) playerCam.Priority = 30;
        if (gateCam != null) gateCam.Priority = 10;

        routine = null;
    }
}
