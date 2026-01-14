using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class QuestKeyPickup : MonoBehaviour
{
    [Header("Pillar sẽ được kích hoạt khi nhặt chìa")]
    public QuestPillar pillarToActivate;

    [Header("FX khi nhặt (optional)")]
    public GameObject pickupVfx;
    public AudioSource sfx;
    public AudioClip pickupSfx;

    void Reset()
    {
        var col = GetComponent<Collider2D>();
        col.isTrigger = true; // chìa khóa là trigger
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        // Kích hoạt trụ
        if (pillarToActivate != null)
        {
            pillarToActivate.ActivatePillar();
        }

        // FX
        if (pickupVfx != null)
        {
            Instantiate(pickupVfx, transform.position, Quaternion.identity);
        }

        // SFX
        if (sfx != null && pickupSfx != null)
        {
            sfx.PlayOneShot(pickupSfx);
        }

        // Xóa chìa sau khi nhặt
        Destroy(gameObject);
    }
}
