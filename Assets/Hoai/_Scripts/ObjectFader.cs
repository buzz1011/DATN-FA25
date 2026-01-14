using UnityEngine;
using System.Collections;

public class ObjectFader : MonoBehaviour
{
    [Header("Settings")]
    public float fadeDuration = 1.0f; // Thời gian chạy hiệu ứng mờ/rõ
    public float hiddenDelay = 1.0f;  // Thời gian nằm im khi đã ẩn (1s)
    public float minAlpha = 0.0f;     // Độ mờ tối đa
    public float maxAlpha = 1.0f;     // Độ rõ tối đa

    [Header("Random Start")]
    public float minStartDelay = 0f;
    public float maxStartDelay = 1.5f;

    private SpriteRenderer spriteRenderer;
    private CanvasGroup canvasGroup;
    private Material material;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        canvasGroup = GetComponent<CanvasGroup>();
        
        Renderer rend = GetComponent<Renderer>();
        if (rend != null) material = rend.material;

        StartCoroutine(FadeRoutine());
    }

    IEnumerator FadeRoutine()
    {
        // --- THÊM MỚI: Random thời gian chờ ban đầu ---
        // Giúp các object không bị chớp tắt đồng bộ cùng lúc
        float randomDelay = Random.Range(minStartDelay, maxStartDelay);
        yield return new WaitForSeconds(randomDelay);

        while (true) 
        {
            // 1. Mờ dần (Fade Out)
            yield return StartCoroutine(FadeTo(minAlpha));

            // Chờ ở trạng thái ẩn
            yield return new WaitForSeconds(hiddenDelay);

            // 2. Rõ dần (Fade In)
            yield return StartCoroutine(FadeTo(maxAlpha));
            
            // (Nếu muốn khi hiện rõ cũng chờ 1 chút thì thêm wait ở đây)
        }
    }

    IEnumerator FadeTo(float targetAlpha)
    {
        float startAlpha = GetCurrentAlpha();
        float time = 0f;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            float newAlpha = Mathf.Lerp(startAlpha, targetAlpha, time / fadeDuration);
            SetAlpha(newAlpha);
            yield return null; 
        }

        SetAlpha(targetAlpha);
    }

    float GetCurrentAlpha()
    {
        if (spriteRenderer != null) return spriteRenderer.color.a;
        if (canvasGroup != null) return canvasGroup.alpha;
        if (material != null && material.HasProperty("_Color")) return material.color.a;
        return 1f;
    }

    void SetAlpha(float alpha)
    {
        if (spriteRenderer != null)
        {
            Color color = spriteRenderer.color;
            color.a = alpha;
            spriteRenderer.color = color;
        }
        else if (canvasGroup != null)
        {
            canvasGroup.alpha = alpha;
        }
        else if (material != null && material.HasProperty("_Color"))
        {
            Color color = material.color;
            color.a = alpha;
            material.color = color;
        }
    }
}