using UnityEngine;
using UnityEngine.UI;

public class BossHpPrefabs : MonoBehaviour
{
    [Header("UI Components")]
    public Slider slider;           // Kéo cái Slider trên màn hình vào đây
    public GameObject uiContainer;  // Kéo cái cha của Slider vào đây (để tắt bật cả khung)

    [Header("Target References")]
    public EnemyHealth bossHealth;  // Kéo con Boss vào đây
    public Transform player;        // Tự tìm hoặc kéo Player vào

    [Header("Settings")]
    public float showRange = 30f;   // Phạm vi hiển thị (30m)

    void Start()
    {
        

        if (bossHealth != null && slider != null)
        {
            slider.maxValue = bossHealth.GetHpEnemy();
            slider.value = bossHealth.GetHpEnemy();
        }
        else
        {
            Debug.LogError("Thiếu Slider hoặc Script EnemyHealth!");
        }

        // Mặc định ẩn lúc đầu
        if (uiContainer != null) uiContainer.SetActive(false);
    }

    void Update()
    {

        // 1. Tự tìm Player nếu chưa kéo vào
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }
        // Nếu Boss chết (bị Destroy) hoặc không có tham chiếu -> Tắt UI và thoát
        if (bossHealth == null)
        {
            if (uiContainer != null) uiContainer.SetActive(false);
            return;
        }

        if (player == null || slider == null) return;

        // 1. Tính khoảng cách
        float dist = Vector2.Distance(player.position, bossHealth.transform.position);
        float currentHp = bossHealth.GetHpEnemy();

        // 2. Điều kiện hiển thị: (Trong tầm 30m) VÀ (Máu > 0)
        bool shouldShow = (dist <= showRange) && (currentHp > 0);

        // 3. Bật / Tắt UI
        if (uiContainer != null && uiContainer.activeSelf != shouldShow)
        {
            uiContainer.SetActive(shouldShow);
        }

        // 4. Cập nhật thanh máu (chỉ khi đang hiện)
        if (shouldShow)
        {
            slider.value = currentHp;
        }
        
        // Không cần fixFlip nữa vì đây là UI màn hình, nó luôn cố định
    }
}
