using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthBar : MonoBehaviour
{
    public Slider slider;
    public Gradient gradient;
    public Image fill; // phần màu bên trong thanh máu

    public void SetMaxHealth(int health)
    {
        slider.maxValue = health;
        slider.value = health;

        if (fill != null)
            fill.color = gradient.Evaluate(1f); // đầy máu → xanh lá
    }

    public void SetHealth(int health)
    {
        slider.value = health;

        if (fill != null)
            fill.color = gradient.Evaluate(slider.normalizedValue);
    }
}
