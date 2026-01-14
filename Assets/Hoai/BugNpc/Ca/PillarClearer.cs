using UnityEngine;
using System.Collections;

public class PillarClearer : MonoBehaviour
{
    [Header("Cấu hình")]
    public float sinkSpeed = 3.0f;    // Tốc độ chìm
    public float sinkDistance = 15.0f; // Chìm xuống bao sâu?
    public string targetTag = "Wall"; // Tag của các trụ đá cần chìm

    public void SinkAllPillars()
    {
        StartCoroutine(SinkRoutine());
    }

    IEnumerator SinkRoutine()
    {
        // 1. Tìm tất cả các trụ đá trong game bằng Tag
        GameObject[] pillars = GameObject.FindGameObjectsWithTag(targetTag);

        Debug.Log($"Đang làm chìm {pillars.Length} trụ đá để mở đường...");

        // 2. Di chuyển chúng xuống từ từ
        float distanceMoved = 0f;
        while (distanceMoved < sinkDistance)
        {
            float step = sinkSpeed * Time.deltaTime;
            distanceMoved += step;

            foreach (var p in pillars)
            {
                if (p != null)
                {
                    p.transform.Translate(Vector3.down * step);
                }
            }
            yield return null;
        }

        // 3. (Tùy chọn) Tắt luôn các trụ cho nhẹ game sau khi chìm xong
        foreach (var p in pillars)
        {
            if (p != null) p.SetActive(false);
        }
        //  Hiển thị quest khi vào gameplay
        if (QuestManager.Instance != null)
            QuestManager.Instance.SetQuest("New quest!", "Lấy mảnh chìa khoá.");
    }
}