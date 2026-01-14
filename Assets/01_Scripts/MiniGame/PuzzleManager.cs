using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PuzzleManager : MonoBehaviour
{
    [Header("Puzzle Settings")]
    public int[] correctOrder = { 3, 2, 1 };
    private List<PuzzleActivator> inputOrder = new List<PuzzleActivator>();

    [Header("Feedback Settings")]
    public float checkDelay = 1f;          // Thời gian kiểm tra
    public Color checkingColor = Color.yellow;
    public Color failColor = Color.red;
    public Color successColor = Color.green;
    public int flickerCount = 4;           // Số lần nhấp nháy
    public float flickerSpeed = 0.1f;      // Tốc độ nhấp nháy

    [Header("Door Animation & Camera Shake")]
    public Animator doorAnimator;          // 🔹 Animator của cửa
    public string openTrigger = "Open";    // 🔹 Tên trigger animation (vd: "OpenDoor")
    public CameraShake cameraShake;        // 🔹 Rung camera
    public float shakeDuration = 0.4f;
    public float shakeIntensity = 0.2f;

    void Start()
    {
        // Không cần setActive gì vì giờ chỉ có 1 cửa
    }

    public void Activate(PuzzleActivator activator)
    {
        inputOrder.Add(activator);
        Debug.Log("Người chơi chọn: " + activator.id);

        // Khi nhập đủ số cột
        if (inputOrder.Count == correctOrder.Length)
        {
            StartCoroutine(CheckPuzzle());
        }
    }

    private IEnumerator CheckPuzzle()
    {
        // Hiệu ứng "đang kiểm tra" (nhấp nháy vàng)
        for (int i = 0; i < flickerCount; i++)
        {
            foreach (var a in inputOrder)
                a.SetTempColor((i % 2 == 0) ? checkingColor : Color.white);

            yield return new WaitForSeconds(flickerSpeed);
        }

        yield return new WaitForSeconds(0.2f);

        // Kiểm tra kết quả
        bool isCorrect = true;
        for (int i = 0; i < correctOrder.Length; i++)
        {
            if (inputOrder[i].id != correctOrder[i])
            {
                isCorrect = false;
                break;
            }
        }

        if (isCorrect)
        {
            Debug.Log(" Puzzle hoàn thành — mở cửa!");

            foreach (var a in inputOrder)
                a.SetTempColor(successColor);

            // 🔹 Kích hoạt animation mở cửa
            if (doorAnimator != null)
                doorAnimator.SetTrigger(openTrigger);

            // 🔹 Hiệu ứng rung camera
            if (cameraShake != null)
                StartCoroutine(cameraShake.Shake(shakeDuration, shakeIntensity));
        }
        else
        {
            Debug.Log("❌ Sai thứ tự! Reset puzzle...");

            foreach (var a in inputOrder)
                a.SetTempColor(failColor);

            yield return new WaitForSeconds(0.5f);
            ResetPuzzle();
        }
    }

    private void ResetPuzzle()
    {
        foreach (var a in inputOrder)
            a.ResetBulb();

        inputOrder.Clear();
    }
}
