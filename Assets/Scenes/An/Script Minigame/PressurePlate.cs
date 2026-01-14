using UnityEngine;
using System.Collections;
using Unity.Cinemachine;

[RequireComponent(typeof(Collider2D))]
public class PressurePlate : MonoBehaviour
{
    [Header("Link")]
    public Pillar3_ByPlate targetPillar;

    [Header("Detect")]
    public string pushableTag = "Pushable";
    public Animator animator; // optional: triggers "Press" / "Release"

    int _insideCount = 0;
    bool _pressed = false;

    [Header("Camera Cutscene")]
    public CinemachineCamera playerCam;   // Camera gameplay
    public CinemachineCamera eventCam;    // Camera event
    public float camStayDuration = 3f;    // Thời gian giữ camera event

    public bool IsPressed()
    {
        return _pressed;
    }

    void Awake()
    {
        var col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(pushableTag)) return;
        _insideCount++;
        SetPressed(true);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag(pushableTag)) return;
        _insideCount = Mathf.Max(0, _insideCount - 1);
        if (_insideCount == 0) SetPressed(false);
    }

    void SetPressed(bool pressed)
    {
        if (_pressed == pressed) return;
        _pressed = pressed;

        // Animation nút nhấn / nhả
        if (animator)
            animator.SetTrigger(_pressed ? "Press" : "Release");

        // Thông báo cho trụ
        if (targetPillar)
            targetPillar.SetHeld(_pressed);

        // ⭐ Nếu được nhấn → chuyển camera cutscene
        if (pressed)
            StartCoroutine(SwitchCameraRoutine());
    }

    IEnumerator SwitchCameraRoutine()
    {
        // Bật camera event
        if (eventCam != null) eventCam.Priority = 50;
        if (playerCam != null) playerCam.Priority = 10;

        // Giữ camera event một khoảng thời gian
        yield return new WaitForSeconds(camStayDuration);

        // Trả camera lại gameplay
        if (eventCam != null) eventCam.Priority = 10;
        if (playerCam != null) playerCam.Priority = 50;
    }
}
