using UnityEngine;
using System.Collections;

public class BlinkingPlatforms : MonoBehaviour
{
    [Header("Group A (xuất hiện trước)")]
    public GameObject[] groupA;

    [Header("Group B (xuất hiện sau)")]
    public GameObject[] groupB;

    [Header("Timing")]
    public float switchInterval = 1.5f;   // thời gian giữa 2 lần đổi
    public float fadeSpeed = 6f;          // tốc độ fade (cao = nhanh)

    void Start()
    {
        StartCoroutine(FadeRoutine());
    }

    IEnumerator FadeRoutine()
    {
        bool mode = false;

        while (true)
        {
            mode = !mode;

            // Fade group A to mode, group B to !mode
            StartCoroutine(FadeGroup(groupA, mode));
            StartCoroutine(FadeGroup(groupB, !mode));

            yield return new WaitForSeconds(switchInterval);
        }
    }

    IEnumerator FadeGroup(GameObject[] group, bool show)
    {
        foreach (var obj in group)
        {
            if (obj == null) continue;

            var sr = obj.GetComponent<SpriteRenderer>();
            var col = obj.GetComponent<Collider2D>();

            if (sr == null) continue;

            float target = show ? 1f : 0f;
            float alpha = sr.color.a;

            // Fade alpha
            while (Mathf.Abs(alpha - target) > 0.01f)
            {
                alpha = Mathf.MoveTowards(alpha, target, Time.deltaTime * fadeSpeed);
                sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, alpha);
                yield return null;
            }

            sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, target);

            // Bật collider khi hiện / Tắt collider khi ẩn
            if (col) col.enabled = show;
        }
    }
}
