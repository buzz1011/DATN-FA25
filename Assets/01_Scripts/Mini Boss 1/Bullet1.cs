using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Stats")]
    public float damage = 10f;
    public float lifeTime = 5f;

    [Header("Effect")]
    public GameObject hitEffect; // Particle nổ khói

    [Header("Sound")]
    public AudioClip hitSound;
    public float volume = 1f;

    private void Start()
    {
        // Tự hủy sau 5 giây để tránh rác scene
        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // ---- 1. Va chạm Player ----
        if (collision.CompareTag("Player"))
        {
            PlayerHealth player = collision.GetComponent<PlayerHealth>();
            if (player != null)
            {
                player.TakeDamage(damage);
            }

            SpawnEffect();
            PlayHitSound(); // 👈 CHỈ THÊM DÒNG NÀY
            Destroy(gameObject);
        }

        // ---- 2. Va chạm mặt đất hoặc tường ----
        if (collision.CompareTag("Ground"))
        {
            SpawnEffect();
            PlayHitSound(); // 👈 CHỈ THÊM DÒNG NÀY
            Destroy(gameObject);
        }
    }

    // Tạo particle nổ khói, sau đó tự hủy
    void SpawnEffect()
    {
        if (hitEffect != null)
        {
            GameObject fx = Instantiate(hitEffect, transform.position, Quaternion.identity);
            Destroy(fx, 2f); // hủy khói sau 2 giây
        }
    }

    // =========================
    // SOUND (KHÔNG ẢNH HƯỞNG LOGIC)
    // =========================
    void PlayHitSound()
    {
        if (hitSound == null) return;

        GameObject soundObj = new GameObject("HitSound");
        soundObj.transform.position = transform.position;

        AudioSource audio = soundObj.AddComponent<AudioSource>();
        audio.clip = hitSound;
        audio.volume = volume;
        audio.spatialBlend = 1f; // 3D sound
        audio.Play();

        Destroy(soundObj, hitSound.length);
    }
}
