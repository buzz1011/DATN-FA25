using UnityEngine;
using UnityEngine.UI;

public class FinalBossHealthBarUI : MonoBehaviour
{
    [Header("UI")]
    public Slider slider;
    public GameObject rootUI; // panel/parent chứa UI (nếu null dùng slider.gameObject)

    [Header("Sources")]
    public MonoBehaviour bossHealthSource; // kéo HealthBossFinal (implement IHealth)
    public Transform player;              // kéo Player
    public PlayerHealth playerHealth;     // kéo PlayerHealth

    [Header("Show Rules")]
    public float showDistance = 12f;      // khoảng cách để hiện UI
    public bool hideWhenBossDead = true;

    [Header("Smooth")]
    public float smoothSpeed = 6f;

    private IHealth bossHealth;

    private void Start()
    {
        if (slider == null)
        {
            Debug.LogError("❌ FinalBossHealthBarUI: Chưa gán Slider!");
            enabled = false;
            return;
        }

        if (rootUI == null) rootUI = slider.gameObject;

        bossHealth = bossHealthSource as IHealth;
        if (bossHealth == null)
        {
            Debug.LogError("❌ FinalBossHealthBarUI: bossHealthSource không implement IHealth!");
            enabled = false;
            return;
        }

        slider.maxValue = bossHealth.MaxHealth;
        slider.value = bossHealth.CurrentHealth;

        // Ẩn từ đầu
        if (rootUI != null) rootUI.SetActive(false);
    }

    private void Update()
    {
        if (bossHealth == null || slider == null) return;

        UpdateVisibility();

        if (rootUI != null && !rootUI.activeSelf) return;

        slider.maxValue = bossHealth.MaxHealth;
        float targetValue = bossHealth.CurrentHealth;
        slider.value = Mathf.Lerp(slider.value, targetValue, Time.deltaTime * smoothSpeed);
    }

    private void UpdateVisibility()
    {
        bool playerAlive = (playerHealth == null) ? true : !playerHealth.isDead;

        bool bossAlive = true;
        if (hideWhenBossDead)
            bossAlive = bossHealth.CurrentHealth > 0;

        bool inRange = true;
        if (player != null && bossHealthSource != null)
        {
            float d = Vector2.Distance(player.position, bossHealthSource.transform.position);
            inRange = d <= showDistance;
        }

        bool shouldShow = playerAlive && bossAlive && inRange;

        if (rootUI != null && rootUI.activeSelf != shouldShow)
            rootUI.SetActive(shouldShow);
    }
}
