using UnityEngine;
using System.Collections;

public class GunShoot : MonoBehaviour
{
    [Header("Detection")]
    public float detectRange = 8f;
    public float rotateSpeed = 5f;
    public float spriteAngleOffset = -90f;

    [Header("Shooting")]
    public GameObject bulletPrefab;    
    public Transform firePoint;        
    public float fireRate = 0.5f;      // Bắn mỗi 0.5s

    private Transform player;
    private bool canShoot = true;

    void Start()
    {
        // Tìm player
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        if (player == null) return;

        float dist = Vector2.Distance(transform.position, player.position);

        if (dist <= detectRange)
        {
            RotateToPlayer();

            if (canShoot)
                StartCoroutine(ShootRoutine());
        }
    }

    void RotateToPlayer()
    {
        Vector3 dir = player.position - transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        angle += spriteAngleOffset;

        Quaternion targetRot = Quaternion.Euler(0, 0, angle);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRot,
            Time.deltaTime * rotateSpeed
        );
    }

    IEnumerator ShootRoutine()
    {
        canShoot = false;

        // Tạo đạn
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        yield return new WaitForSeconds(fireRate);

        canShoot = true;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1, 0, 0, 0.25f);
        Gizmos.DrawSphere(transform.position, detectRange);
    }
}
