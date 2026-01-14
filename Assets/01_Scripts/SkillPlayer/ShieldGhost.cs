using UnityEngine;

public class ShieldGhost : MonoBehaviour
{
    private SpriteRenderer sr;
    public float activeTime = 0.5f; // Thời gian tồn tại
    public float alphaSet = 0.8f;   // Độ mờ ban đầu (0.8 là khá rõ)
    
    private float timeActivated;
    private Color color;

    public void Init(Sprite sprite, Color ghostColor)
    {
        sr = GetComponent<SpriteRenderer>();
        
        // Copy hình ảnh từ khiên gốc
        sr.sprite = sprite;
        
        // Cài đặt màu
        color = ghostColor;
        color.a = alphaSet;
        sr.color = color;

        timeActivated = Time.time;
    }

    void Update()
    {
        // Tính toán độ mờ giảm dần theo thời gian (Fade out)
        float alpha = alphaSet * (1f - (Time.time - timeActivated) / activeTime);
        
        if (alpha <= 0f)
        {
            Destroy(gameObject); // Mờ hết thì hủy
        }
        else
        {
            // Cập nhật màu mới với độ alpha giảm dần
            color.a = alpha;
            sr.color = color;
        }
    }
}