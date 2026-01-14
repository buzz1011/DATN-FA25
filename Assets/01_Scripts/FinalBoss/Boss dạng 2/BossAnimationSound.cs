using UnityEngine;

public class BossAnimationSound : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource audioSource;   // AudioSource của boss
    public AudioClip attackSound;
    public AudioClip attackSound1;
    public AudioClip attackSound2;// Âm thanh đập tay / đánh
    public AudioClip jumpSound;       // Âm thanh nhảy (nếu cần)
    public AudioClip landSound;       // Âm thanh chạm đất

    void Awake()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    // =========================
    // GỌI TỪ ANIMATION EVENT
    // =========================
    public void PlayAttackSound()
    {
        PlayOneShot(attackSound);
    }
    public void PlayAttackSound1()
    {
        PlayOneShot(attackSound1);
    }
    public void PlayAttackSound2()
    {
        PlayOneShot(attackSound2);
    }

    public void PlayJumpSound()
    {
        PlayOneShot(jumpSound);
    }

    public void PlayLandSound()
    {
        PlayOneShot(landSound);
    }

    void PlayOneShot(AudioClip clip)
    {
        if (clip == null || audioSource == null) return;

        audioSource.PlayOneShot(clip);
    }
}
