using UnityEngine;
using System.Collections;

public class MiniGame1Spawner : MonoBehaviour
{
    [Header("Mini Game 1 (Gun Spawner)")]
    public GameObject gunPrefab;
    public Transform[] spawnPoints;
    public float miniGame1Duration = 5f;

    private GameObject[] spawnedGuns;

    [Header("Mini Game 2 (Lava Rising)")]
    public GameObject lavaPrefab;
    public Transform lavaSpawnPoint;
    public Transform lavaTargetPoint;
    public float riseSpeed = 2f;
    public float sinkSpeed = 2f;
    public float stayTimeAtTop = 2f;

    [Header("Mini Game 3 (Spike Drop)")]
    public GameObject spikePrefab;
    public Transform spawnLeft;   // điểm trái
    public Transform spawnRight;  // điểm phải
    public float spikeDropInterval = 0.5f; // thời gian mỗi lần spawn một cây gai
    public int spikeWaves = 3; // số lần trái → phải → trái

    private void OnEnable()
    {
        StartCoroutine(StartMiniGame1());
    }

    // ============================================================
    // MINI GAME 1
    // ============================================================
    IEnumerator StartMiniGame1()
    {
        Debug.Log("MINI GAME 1 START");

        spawnedGuns = new GameObject[spawnPoints.Length];

        // Spawn súng
        for (int i = 0; i < spawnPoints.Length; i++)
        {
            spawnedGuns[i] = Instantiate(
                gunPrefab,
                spawnPoints[i].position,
                spawnPoints[i].rotation
            );
        }

        yield return new WaitForSeconds(miniGame1Duration);

        Debug.Log("MINI GAME 1 DONE → CLEANING UP...");

        // Xóa súng
        for (int i = 0; i < spawnedGuns.Length; i++)
        {
            if (spawnedGuns[i] != null)
                Destroy(spawnedGuns[i]);
        }

        StartCoroutine(StartMiniGame2());
    }

    // ============================================================
    // MINI GAME 2 — LAVA RISING
    // ============================================================
    IEnumerator StartMiniGame2()
    {
        Debug.Log("MINI GAME 2 START (Spawn + Lava Rising)");

        GameObject lava = Instantiate(lavaPrefab, lavaSpawnPoint.position, Quaternion.identity);

        // LAVA UP
        while (Vector3.Distance(lava.transform.position, lavaTargetPoint.position) > 0.05f)
        {
            lava.transform.position = Vector3.MoveTowards(
                lava.transform.position,
                lavaTargetPoint.position,
                riseSpeed * Time.deltaTime
            );
            yield return null;
        }

        yield return new WaitForSeconds(stayTimeAtTop);

        // LAVA DOWN
        while (Vector3.Distance(lava.transform.position, lavaSpawnPoint.position) > 0.05f)
        {
            lava.transform.position = Vector3.MoveTowards(
                lava.transform.position,
                lavaSpawnPoint.position,
                sinkSpeed * Time.deltaTime
            );
            yield return null;
        }

        Debug.Log("MINI GAME 2 COMPLETE!");
        Destroy(lava);

        // Bắt đầu mini game 3 sau lava
        StartCoroutine(StartMiniGame3());
    }

    // ============================================================
    // MINI GAME 3 — SPIKE FALL PATTERN
    // ============================================================
    IEnumerator StartMiniGame3()
    {
        Debug.Log("MINI GAME 3 START (Spike Falling)");

        for (int wave = 0; wave < spikeWaves; wave++)
        {
            // Trái → Phải
            float x1 = spawnLeft.position.x;
            float x2 = spawnRight.position.x;

            for (float x = x1; x <= x2; x += 1f)
            {
                Vector3 pos = new Vector3(x, spawnLeft.position.y, 0);
                Instantiate(spikePrefab, pos, Quaternion.identity);
                yield return new WaitForSeconds(spikeDropInterval);
            }

            // Phải → Trái
            for (float x = x2; x >= x1; x -= 1f)
            {
                Vector3 pos = new Vector3(x, spawnRight.position.y, 0);
                Instantiate(spikePrefab, pos, Quaternion.identity);
                yield return new WaitForSeconds(spikeDropInterval);
            }
        }

        Debug.Log("MINI GAME 3 COMPLETE!");
    }
}
