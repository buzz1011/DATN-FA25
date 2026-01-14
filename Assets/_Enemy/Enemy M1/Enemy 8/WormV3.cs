using UnityEngine;
using System.Collections.Generic; // Rất quan trọng: Cần để dùng List<>

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(AudioSource))]
public class WormV3 : MonoBehaviour // Đổi tên class thành V3
{
    [Header("Cài đặt Di chuyển")]
    public float moveSpeed = 2f;

    // --- THAY ĐỔI 1: Thay 'peakHeight' bằng 'moveDistance' ---
    [Tooltip("Khoảng cách con rết sẽ trồi ra (trục X). Dương = Phải, Âm = Trái.")]
    public float moveDistance = 4f;
    // public float peakHeight = 4f; // <-- Đã thay thế
    // --- Kết thúc thay đổi ---

    public float smoothTime = 0.15f;

    [Header("Cài đặt Thời gian")]
    public float peekWaitTime = 1.0f;
    public float hideWaitTime = 3.0f;

    [Tooltip("Mức độ ngẫu nhiên cho thời gian chờ. 0 = không, 0.5 = 50%...")]
    [Range(0f, 1f)]
    public float timeRandomness = 0.5f;

    [Header("Cài đặt Hiệu ứng (VFX & SFX)")]
    public GameObject emergeVFX;
    public GameObject hideVFX;
    public Transform emergeEffectSpawnPoint;
    public Transform dustEffectSpawnPoint;

    [Header("Cài đặt Pool")]
    public int poolSize = 5;
    private List<GameObject> emergeVFXPool;
    private List<GameObject> dustVFXPool;

    [Tooltip("Âm thanh")]
    public AudioClip emergeSFX;
    public AudioClip hideSFX;
    public AudioClip peekingLoopSFX;

    private Vector2 hiddenPosition;
    private Vector2 peakPosition;
    private enum State { HIDING, EMERGING, PEEKING, RETREATING }
    private State currentState;
    private float waitTimer;
    private Animator anim;
    private Vector2 smoothVelocity;
    private AudioSource audioSource;

    void Start()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0;

        hiddenPosition = transform.position;

        // --- THAY ĐỔI 2: Tính toán vị trí trồi ra theo trục X ---
        // Vị trí trồi ra = vị trí ẩn + khoảng cách di chuyển theo trục X
        peakPosition = new Vector2(hiddenPosition.x + moveDistance, hiddenPosition.y);
        // --- Kết thúc thay đổi ---

        anim = GetComponentInChildren<Animator>();
        if (anim == null)
            Debug.LogError("Không tìm thấy Animator trên Centipede!", this.gameObject);

        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;

        if (emergeEffectSpawnPoint == null) emergeEffectSpawnPoint = this.transform;
        if (dustEffectSpawnPoint == null) dustEffectSpawnPoint = this.transform;

        InitializeVFXPools();

        currentState = State.HIDING;
        waitTimer = Random.Range(0.1f, hideWaitTime); // Bắt đầu ngẫu nhiên
    }

    void InitializeVFXPools()
    {
        emergeVFXPool = new List<GameObject>();
        dustVFXPool = new List<GameObject>();

        if (emergeVFX != null)
        {
            for (int i = 0; i < poolSize; i++)
            {
                GameObject obj = Instantiate(emergeVFX, Vector3.zero, Quaternion.identity);
                obj.SetActive(false);
                emergeVFXPool.Add(obj);
            }
        }
        if (hideVFX != null)
        {
            for (int i = 0; i < poolSize; i++)
            {
                GameObject obj = Instantiate(hideVFX, Vector3.zero, Quaternion.identity);
                obj.SetActive(false);
                dustVFXPool.Add(obj);
            }
        }
    }


    void Update()
    {
        // Toàn bộ State Machine này không cần thay đổi
        // vì Vector2.SmoothDamp tự động xử lý di chuyển ngang
        switch (currentState)
        {
            case State.HIDING:
                if (anim != null) anim.speed = 0;
                waitTimer -= Time.deltaTime;
                if (waitTimer <= 0)
                {
                    currentState = State.EMERGING;
                    smoothVelocity = Vector2.zero;
                    PlayEffectFromPool(emergeVFXPool, emergeEffectSpawnPoint.position);
                    PlaySound(emergeSFX);
                }
                break;

            case State.EMERGING:
                if (anim != null) anim.speed = 1;
                transform.position = Vector2.SmoothDamp(transform.position, peakPosition, ref smoothVelocity, smoothTime, moveSpeed);

                if (Vector2.Distance(transform.position, peakPosition) < 0.05f)
                {
                    transform.position = peakPosition;
                    currentState = State.PEEKING;
                    waitTimer = peekWaitTime * Random.Range(1f - timeRandomness, 1f + timeRandomness);

                    if (peekingLoopSFX != null)
                    {
                        audioSource.clip = peekingLoopSFX;
                        audioSource.loop = true;
                        audioSource.Play();
                    }
                }
                break;

            case State.PEEKING:
                if (anim != null) anim.speed = 0.3f;
                waitTimer -= Time.deltaTime;
                if (waitTimer <= 0)
                {
                    currentState = State.RETREATING;
                    smoothVelocity = Vector2.zero;
                    if (audioSource.isPlaying && audioSource.loop) audioSource.Stop();
                    PlaySound(hideSFX);
                    PlayEffectFromPool(dustVFXPool, dustEffectSpawnPoint.position);
                }
                break;

            case State.RETREATING:
                if (anim != null) anim.speed = 1;
                transform.position = Vector2.SmoothDamp(transform.position, hiddenPosition, ref smoothVelocity, smoothTime, moveSpeed);

                if (Vector2.Distance(transform.position, hiddenPosition) < 0.05f)
                {
                    transform.position = hiddenPosition;
                    currentState = State.HIDING;
                    waitTimer = hideWaitTime * Random.Range(1f - timeRandomness, 1f + timeRandomness);
                }
                break;
        }
    }

    private void PlayEffectFromPool(List<GameObject> pool, Vector2 position)
    {
        if (pool == null || pool.Count == 0) return;
        foreach (GameObject vfx in pool)
        {
            if (!vfx.activeInHierarchy)
            {
                vfx.transform.position = position;
                vfx.transform.rotation = Quaternion.identity;
                vfx.SetActive(true);
                return;
            }
        }
        Debug.LogWarning("Không tìm thấy VFX rảnh rỗi trong pool! Pool có thể quá nhỏ.");
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    // --- THAY ĐỔI 3: Cập nhật Gizmos ---
    void OnDrawGizmosSelected()
    {
        // Vẽ các điểm spawn hiệu ứng (màu xanh/vàng)
        if (emergeEffectSpawnPoint != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(emergeEffectSpawnPoint.position, 0.1f);
        }
        if (dustEffectSpawnPoint != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(dustEffectSpawnPoint.position, 0.1f);
        }

        // Vẽ đường di chuyển của con rết (màu đỏ)
        Gizmos.color = Color.red;

        Vector2 startPos = (Application.isPlaying) ? hiddenPosition : (Vector2)transform.position;
        // Tính toán điểm cuối dựa trên moveDistance (giống như trong Start())
        Vector2 endPos = new Vector2(startPos.x + moveDistance, startPos.y);

        Gizmos.DrawLine(startPos, endPos);
        Gizmos.DrawWireSphere(startPos, 0.25f);
        Gizmos.DrawWireSphere(endPos, 0.25f);
    }
}

