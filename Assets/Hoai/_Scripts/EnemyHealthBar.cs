using UnityEngine;
using UnityEngine.UI; 

public class EnemyHealthBar : MonoBehaviour
{
    [Header("Components")]
    public Slider slider;          
    public EnemyHealth healthScript; 

    [Header("Settings")]
    public bool fixFlip = true;     

    void Start()
    {
        if (healthScript == null)
        {
            healthScript = GetComponentInParent<EnemyHealth>();
        }

        if (healthScript != null && slider != null)
        {
            slider.maxValue = healthScript.GetHpEnemy();
            slider.value = healthScript.GetHpEnemy();
        }
        else
        {
            Debug.LogError("Thiếu Slider hoặc Script EnemyHealth!");
        }
    }

    void Update()
    {
        if (healthScript != null && slider != null)
        {
            // Gọi hàm GetCurrentHealth bên kia để lấy số máu hiện tại
            float currentHp = healthScript.GetHpEnemy();
            
            // Gán vào thanh trượt
            slider.value = currentHp;
        }

        if (fixFlip)
        {
            if (transform.parent != null && transform.parent.localScale.x < 0)
            {
                transform.localScale = new Vector3(-1, 1, 1);
            }
            else
            {
                transform.localScale = new Vector3(1, 1, 1);
            }
        }
    }
}