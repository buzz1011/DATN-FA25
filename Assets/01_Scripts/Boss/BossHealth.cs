using UnityEngine;
using System.Collections;
using Unity.Cinemachine;

public class BossHealth : MonoBehaviour
{
    [Header("Boss Health Settings")]
    public int maxHealth = 300;
    public int currentHealth;

    [Header("VFX khi bị trúng đòn")]
    public GameObject hitEffectPrefab;
    public Transform hitEffectSpawnPoint;

    private bool isDead = false;
    private Animator anim;
    private Rigidbody2D rb;

    [Header("Door & Camera Cutscene")]
    public Animator doorAnimator;
    public CinemachineCamera playerCam;
    public float camStayDuration = 2f;

    [Header("Camera After Boss Death")]
    public CinemachineCamera nextEventCam;
    public float delayBeforeCamSwitch = 3f;
    public float nextCamStayDuration = 3f;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
        anim = GetComponent<Animator>();
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;
        currentHealth -= damage;

        if (hitEffectPrefab != null)
        {
            Vector3 pos = hitEffectSpawnPoint ? hitEffectSpawnPoint.position : transform.position;
            Destroy(Instantiate(hitEffectPrefab, pos, Quaternion.identity), 1.5f);
        }

        if (currentHealth <= 0)
            Die();
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        // 🎬 Kích hoạt animation ngay lập tức
        anim.SetTrigger("Die");
        rb.simulated = false;

        // 🔥 Kích hoạt hiệu ứng MegaMan sau 1 frame để animator kịp update
        StartCoroutine(DeathEffectsRoutine());

        // 📌 Camera cutscene + mở cửa vẫn giữ nguyên
        StartCoroutine(GateCutsceneRoutine());

        // 🗑 Huỷ boss sau vài giây (ảo ảnh boss vẫn còn anim)
        Destroy(gameObject, 5f);
    }

    IEnumerator DeathEffectsRoutine()
    {
        // Cho animator chạy 1 frame trước freeze
        yield return null;

        // 1️⃣ Freeze-frame mạnh
        HitStop.Instance.Freeze(0.12f);

        // 2️⃣ Slow-motion cinematic
        SlowMotionManager.Instance.Slow(0.18f, 0.38f);
    }


    public void DisableBossComponents()
    {
        if (anim != null)
            anim.enabled = false;

        foreach (var c in GetComponentsInChildren<Collider2D>())
            c.enabled = false;

        MonoBehaviour[] comps = GetComponents<MonoBehaviour>();
        foreach (var comp in comps)
        {
            if (comp != this) comp.enabled = false;
        }
    }


    private IEnumerator GateCutsceneRoutine()
    {
        // 1) Đợi hiệu ứng megaman & anim chết diễn ra
        yield return new WaitForSeconds(delayBeforeCamSwitch);

        // 2) Chuyển sang camera event
        if (nextEventCam != null)
        {
            nextEventCam.Priority = 50;
            playerCam.Priority = 10;
        }

        // 3) Mở cửa
        if (doorAnimator != null)
            doorAnimator.SetBool("Open", true);

        // 4) Giữ camera event
        yield return new WaitForSeconds(nextCamStayDuration);

        // 5) Trả camera về Player
        if (nextEventCam != null)
        {
            nextEventCam.Priority = 10;
            playerCam.Priority = 50;
        }

        // 🔄 Đảm bảo camera follow player đúng nếu bị reset follow
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            if (playerCam.Follow == null) playerCam.Follow = player.transform;
            if (playerCam.LookAt == null) playerCam.LookAt = player.transform;
        }
    }
}
