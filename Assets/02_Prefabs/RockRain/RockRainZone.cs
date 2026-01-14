using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class RockRainZone : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject rockPrefab;

    [Header("Spawn timing")]
    public float spawnInterval = 0.35f;
    public Vector2 intervalRandom = new Vector2(0f, 0.2f);

    [Header("Spawn area (bounds)")]
    public BoxCollider2D zone;
    public float spawnYExtra = 1.5f;
    public float xPadding = 0.1f;

    [Header("Limits")]
    public int maxAlive = 20;

    [Header("Start behavior")]
    public bool startOnEnable = false;   // vào scene có rơi luôn không?
    public float startDelay = 0f;        // delay khi StartRain

    private int aliveCount = 0;
    private bool running = false;
    private Coroutine loop;

    private void Reset()
    {
        zone = GetComponent<BoxCollider2D>();
        // KHÔNG cần IsTrigger nữa
    }

    private void Awake()
    {
        if (zone == null) zone = GetComponent<BoxCollider2D>();
    }

    private void OnEnable()
    {
        if (startOnEnable) StartRain();
    }

    private void OnDisable()
    {
        StopRain();
    }

    // ======= API để cutscene gọi =======
    public void StartRain()
    {
        if (running) return;
        running = true;

        if (startDelay > 0f)
            loop = StartCoroutine(DelayedStart());
        else
            loop = StartCoroutine(SpawnLoop());
    }

    public void StopRain()
    {
        running = false;
        if (loop != null) StopCoroutine(loop);
        loop = null;
    }

    private IEnumerator DelayedStart()
    {
        yield return new WaitForSeconds(startDelay);
        if (running) loop = StartCoroutine(SpawnLoop());
    }

    private IEnumerator SpawnLoop()
    {
        while (running)
        {
            if (rockPrefab != null && aliveCount < maxAlive)
                SpawnOne();

            float wait = spawnInterval + Random.Range(intervalRandom.x, intervalRandom.y);
            if (wait < 0.02f) wait = 0.02f;
            yield return new WaitForSeconds(wait);
        }
    }

    private void SpawnOne()
    {
        Bounds b = zone.bounds;

        float xMin = b.min.x + xPadding;
        float xMax = b.max.x - xPadding;
        float x = Random.Range(xMin, xMax);
        float y = b.max.y + spawnYExtra;

        GameObject rock = Instantiate(rockPrefab, new Vector3(x, y, 0f), Quaternion.identity);
        aliveCount++;

        var tracker = rock.GetComponent<RockAliveTracker>();
        if (tracker == null) tracker = rock.AddComponent<RockAliveTracker>();
        tracker.Init(this);
    }

    public void NotifyRockDestroyed()
    {
        aliveCount = Mathf.Max(0, aliveCount - 1);
    }
}

public class RockAliveTracker : MonoBehaviour
{
    private RockRainZone owner;
    public void Init(RockRainZone o) => owner = o;
    private void OnDestroy()
    {
        if (owner != null) owner.NotifyRockDestroyed();
    }
}
