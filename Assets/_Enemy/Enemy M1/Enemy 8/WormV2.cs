using UnityEngine;

using System.Collections.Generic; // Rất quan trọng: Cần để dùng List<>



[RequireComponent(typeof(Rigidbody2D))]

[RequireComponent(typeof(AudioSource))]

public class WormV2 : MonoBehaviour

{

    [Header("Cài đặt Di chuyển")]

    public float moveSpeed = 2f;

    public float peakHeight = 4f;

    public float smoothTime = 0.15f;



    [Header("Cài đặt Thời gian")]

    public float peekWaitTime = 1.0f;

    public float hideWaitTime = 3.0f;



    // --- THAY ĐỔI 1: Thêm biến ngẫu nhiên ---

    [Tooltip("Mức độ ngẫu nhiên cho thời gian chờ. 0 = không, 0.5 = 50%...")]

    [Range(0f, 1f)]

    public float timeRandomness = 0.5f;

    // --- Kết thúc thay đổi ---



    [Header("Cài đặt Hiệu ứng (VFX & SFX)")]

    [Tooltip("Prefab hiệu ứng 'phá đá' khi trồi lên")]

    public GameObject emergeVFX;

    [Tooltip("Prefab hiệu ứng 'bụi' khi chui xuống")]

    public GameObject hideVFX;

    [Tooltip("Điểm (GameObject trống) mà hiệu ứng 'phá đá' xuất hiện")]

    public Transform emergeEffectSpawnPoint;

    [Tooltip("Điểm (GameObject trống) mà hiệu ứng 'bụi' xuất hiện")]

    public Transform dustEffectSpawnPoint;



    [Header("Cài đặt Pool")]

    [Tooltip("Số lượng hiệu ứng tạo sẵn cho mỗi loại")]

    public int poolSize = 5;

    private List<GameObject> emergeVFXPool;

    private List<GameObject> dustVFXPool;



    [Tooltip("Âm thanh khi trồi lên (phá đá)")]

    public AudioClip emergeSFX;

    [Tooltip("Âm thanh khi chui xuống")]

    public AudioClip hideSFX;

    [Tooltip("Âm thanh chờ/rít khi ở trên đỉnh (loop)")]

    public AudioClip peekingLoopSFX;



    // (Các biến private khác giữ nguyên)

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

        peakPosition = new Vector2(hiddenPosition.x, hiddenPosition.y + peakHeight);



        anim = GetComponentInChildren<Animator>();

        if (anim == null)

            Debug.LogError("Không tìm thấy Animator trên Centipede!", this.gameObject);



        audioSource = GetComponent<AudioSource>();

        audioSource.playOnAwake = false;



        if (emergeEffectSpawnPoint == null)

            emergeEffectSpawnPoint = this.transform;

        if (dustEffectSpawnPoint == null)

            dustEffectSpawnPoint = this.transform;



        InitializeVFXPools();



        currentState = State.HIDING;



        // --- THAY ĐỔI 2: Ngẫu nhiên hóa thời gian chờ ĐẦU TIÊN ---

        // Thay vì: waitTimer = hideWaitTime;

        // Đặt thời gian chờ lần đầu là một số ngẫu nhiên từ 0.1s đến hideWaitTime

        // Điều này đảm bảo chúng trồi lên ở các thời điểm hoàn toàn khác nhau.

        waitTimer = Random.Range(0.1f, hideWaitTime);

        // --- Kết thúc thay đổi ---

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



                    // --- THAY ĐỔI 3: Ngẫu nhiên hóa thời gian chờ ở ĐỈNH ---

                    // Thay vì: waitTimer = peekWaitTime;

                    waitTimer = peekWaitTime * Random.Range(1f - timeRandomness, 1f + timeRandomness);

                    // --- Kết thúc thay đổi ---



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



                    if (audioSource.isPlaying && audioSource.loop)

                        audioSource.Stop();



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



                    // --- THAY ĐỔI 4: Ngẫu nhiên hóa thời gian chờ ở DƯỚI ---

                    // Thay vì: waitTimer = hideWaitTime;

                    waitTimer = hideWaitTime * Random.Range(1f - timeRandomness, 1f + timeRandomness);

                    // --- Kết thúc thay đổi ---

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



    void OnDrawGizmosSelected()

    {

        Gizmos.color = Color.cyan;

        Vector2 peakPos = Application.isPlaying ? peakPosition : new Vector2(transform.position.x, transform.position.y + peakHeight);

        Gizmos.DrawLine(transform.position, peakPos);

        Gizmos.DrawWireSphere(peakPos, 0.1f);

    }

}