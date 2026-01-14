using UnityEngine;

public class QuestPillar : MonoBehaviour
{
    [Header("Animator")]
    [Tooltip("Animator của trụ")]
    public Animator animator;

    [Tooltip("Tên Trigger để phát anim mở (vd: Open / Activate / Raise)")]
    public string triggerOpenName = "Open";

    [Tooltip("Chỉ cho phép mở một lần duy nhất?")]
    public bool openOnlyOnce = true;

    bool isOpen;

    [Header("Đường đi / Vật cản")]
    [Tooltip("Các object sẽ TẮT khi trụ mở (tường chặn đường, collider chặn...)")]
    public GameObject[] objectsToDisableWhenOpen;

    [Tooltip("Các object sẽ BẬT khi trụ mở (cầu, bậc thang, platform...)")]
    public GameObject[] objectsToEnableWhenOpen;

    [Header("Âm thanh (optional)")]
    public AudioSource sfx;
    public AudioClip openSfx;

    public void ActivatePillar()
    {
        if (openOnlyOnce && isOpen) return;
        isOpen = true;

        // Play anim mở
        if (animator != null && !string.IsNullOrEmpty(triggerOpenName))
        {
            animator.SetTrigger(triggerOpenName);
        }

        // Tắt vật cản
        if (objectsToDisableWhenOpen != null)
        {
            foreach (var go in objectsToDisableWhenOpen)
            {
                if (go != null) go.SetActive(false);
            }
        }

        // Bật đường mới
        if (objectsToEnableWhenOpen != null)
        {
            foreach (var go in objectsToEnableWhenOpen)
            {
                if (go != null) go.SetActive(true);
            }
        }

        // SFX
        if (sfx != null && openSfx != null)
        {
            sfx.PlayOneShot(openSfx);
        }
    }
}
