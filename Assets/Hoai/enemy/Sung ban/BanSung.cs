using UnityEngine;
using System.Collections;

public class BanSung : MonoBehaviour
{
    [Header("Fire Settings")]
    public GameObject flamePrefab;
    public Transform firePoint;

    [Header("Trap Settings")]
    public float detectRange = 8f;
    public float rotateSpeed = 5f;
    public float flameDuration = 1.5f;
    public float zMoveDuration = 4f;
    public float interval = 3f;
    public float angleThreshold = 5f;

    private Transform player;
    private float spriteAngleOffset = -90f;
    private bool isFiring = false;

    void Start()
    {

        StartCoroutine(WaitForPlayer());
    }

    IEnumerator WaitForPlayer()
    {
        // Chờ cho đến khi Player được bật lại sau cutscene
        while (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null && p.activeInHierarchy)
            {
                player = p.transform;
                break;
            }
            yield return null;
        }

        // Khi tìm thấy player → start trap
        StartCoroutine(FlameRoutine());
    }

    void Update()
    {
        if (player == null || isFiring) return;

        float dist = Vector2.Distance(transform.position, player.position);
        if (dist <= detectRange)
        {
            RotateToPlayer();
        }
    }

    void RotateToPlayer()
    {
        Vector3 dir = player.position - transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        angle += spriteAngleOffset;

        Quaternion targetRot = Quaternion.AngleAxis(angle, Vector3.forward);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * rotateSpeed);
    }

    IEnumerator FlameRoutine()
    {
        while (true)
        {
            if (player == null)
            {
                yield return null;
                continue;
            }

            float dist = Vector2.Distance(transform.position, player.position);

            if (dist > detectRange)
            {
                yield return null;
                continue;
            }

            // Chờ xoay đúng hướng
            Quaternion targetRot = Quaternion.Euler(0, 0,
                Mathf.Atan2(player.position.y - transform.position.y,
                player.position.x - transform.position.x) * Mathf.Rad2Deg + spriteAngleOffset);

            while (Quaternion.Angle(transform.rotation, targetRot) > angleThreshold)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * rotateSpeed);
                yield return null;
            }

            // BẮN
            isFiring = true;

            GameObject flame = Instantiate(flamePrefab, firePoint.position, firePoint.rotation);

            FlameStreamZMover zMover = flame.GetComponent<FlameStreamZMover>();

            // chờ flameDuration
            yield return new WaitForSeconds(flameDuration);

            if (zMover != null)
            {
                zMover.StartMove(zMoveDuration);
                yield return new WaitForSeconds(zMoveDuration);
            }

            // ❌ BỎ HOÀN TOÀN Destroy(flame)
            // flame sẽ tồn tại mãi

            isFiring = false;

            yield return new WaitForSeconds(interval);
        }
    }


    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1, 0, 0, 0.25f);
        Gizmos.DrawSphere(transform.position, detectRange);
    }
}
