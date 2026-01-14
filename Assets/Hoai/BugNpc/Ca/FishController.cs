using UnityEngine;
using Unity.Cinemachine;
using System.Collections;

public class FishController : MonoBehaviour
{
    [Header("Mục tiêu")]
    public Transform playerTarget;
    public CinemachineCamera fishCamera; 
    
    [Header("Cấu hình Bay Thông Minh")]
    public float smoothTime = 0.3f; 
    public float hoverAmplitude = 0.5f; 
    public float hoverFrequency = 2.0f; 
    public Vector2 followOffset = new Vector2(1.5f, 2.0f); 
    public LayerMask obstacleLayer; 

    [Header("Trạng thái 2: Flappy Bird")]
    public float forwardSpeed = 3.0f; 
    public float jumpForce = 8.0f;    
    public float flappyGravity = 3.5f; 
    
    [Header("Kết nối Camera Sequence")]
    public CinemachineCamera stoneGateCamera; 
    public PillarClearer pillarClearer; 
    public StoneGateController stoneGateController; 
    
    [Header("VFX")]
    public GameObject explodeVFX; 
    public GameObject deathVFX;   
    public GameObject respawnVFX; 

    [Header("Cấu hình Cutscene")]
    public Transform miniGameStartPoint; 
    [TextArea] public string[] introDialogues;
    [TextArea] public string[] goodbyeDialogues; 

    // Biến nội bộ
    private bool isFlappyMode = false;
    private bool isRespawning = false; 
    private bool isLeaving = false; 
    private bool isCutscene = false; 
    
    private Rigidbody2D rb;
    private Vector3 respawnPosition; 
    private Vector3 currentVelocity; 
    private float lastPlayerFaceDir = 1f; 
    private Vector3 initialScale;
    private RigidbodyConstraints2D originalPlayerConstraints;

    private SpriteRenderer[] allFishRenderers;
    private Color[] originalFishColors;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0; 
        initialScale = transform.localScale;

        if (playerTarget == null) 
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) playerTarget = p.transform;
        }

        allFishRenderers = GetComponentsInChildren<SpriteRenderer>();
        if (allFishRenderers.Length > 0)
        {
            originalFishColors = new Color[allFishRenderers.Length];
            for (int i = 0; i < allFishRenderers.Length; i++)
            {
                originalFishColors[i] = allFishRenderers[i].color;
            }
        }
    }

    void Update()
    {
        if (playerTarget == null) 
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) playerTarget = p.transform;
        }
        
        if (!isRespawning && !isLeaving) transform.rotation = Quaternion.identity;

        if (isRespawning || isLeaving || isCutscene) return;

        if (!isFlappyMode)
        {
            SmartFreeFlyFollow();
        }
        else
        {
            HandleFlappyMovement();
        }
    }

    void SmartFreeFlyFollow()
    {
        if (playerTarget == null) return;

        Rigidbody2D playerRb = playerTarget.GetComponent<Rigidbody2D>();
        float playerVelocityX = (playerRb != null) ? playerRb.linearVelocity.x : 0f;

        if (Mathf.Abs(playerVelocityX) > 0.1f)
        {
            lastPlayerFaceDir = Mathf.Sign(playerVelocityX);
        }

        Vector3 targetPos = playerTarget.position;

        if (Mathf.Abs(playerVelocityX) > 0.1f)
        {
            targetPos.x -= lastPlayerFaceDir * followOffset.x; 
        }
        else
        {
            targetPos.x += lastPlayerFaceDir * (followOffset.x * 0.8f); 
        }

        targetPos.y += followOffset.y;
        float hoverY = Mathf.Sin(Time.time * hoverFrequency) * hoverAmplitude;
        targetPos.y += hoverY;

        RaycastHit2D hit = Physics2D.Raycast(new Vector2(targetPos.x, playerTarget.position.y + 5f), Vector2.down, 10f, obstacleLayer);
        
        float minHeightFromGround = 1.5f;
        if (hit.collider != null)
        {
            if (targetPos.y < hit.point.y + minHeightFromGround)
            {
                targetPos.y = hit.point.y + minHeightFromGround;
            }
        }

        transform.position = Vector3.SmoothDamp(transform.position, targetPos, ref currentVelocity, smoothTime);

        float moveDir = targetPos.x - transform.position.x;
        if (Mathf.Abs(moveDir) > 0.2f) 
        {
            FlipSprite(moveDir);
        }
    }

    void HandleFlappyMovement()
    {
        rb.linearVelocity = new Vector2(forwardSpeed, rb.linearVelocity.y);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        FlipSprite(rb.linearVelocity.x);
    }

    void FlipSprite(float directionX)
    {
        if (directionX > 0.1f)
            transform.localScale = new Vector3(-Mathf.Abs(initialScale.x), initialScale.y, initialScale.z);
        else if (directionX < -0.1f)
            transform.localScale = new Vector3(Mathf.Abs(initialScale.x), initialScale.y, initialScale.z);
    }

    public void StartFlappyMode()
    {
        StartCoroutine(PrepareMiniGameRoutine());
    }

    IEnumerator PrepareMiniGameRoutine()
    {
        isCutscene = true; 
        LockPlayerCompletely(); 
        rb.linearVelocity = Vector2.zero;
        
        if (fishCamera != null) fishCamera.Priority = 100;

        if (DialogueBoxOnly1.Instance != null && introDialogues.Length > 0)
        {
            DialogueBoxOnly1.Instance.StartDialogue(introDialogues);
            while (DialogueBoxOnly1.Instance.IsDialogueActive)
            {
                yield return null;
            }
            LockPlayerCompletely();
        }
        
        if (miniGameStartPoint != null)
        {
            while (Vector3.Distance(transform.position, miniGameStartPoint.position) > 0.1f)
            {
                transform.position = Vector3.MoveTowards(transform.position, miniGameStartPoint.position, 5f * Time.deltaTime);
                yield return null;
            }
        }

        yield return new WaitForSeconds(0.5f);

        Debug.Log("GO!");
        isCutscene = false; 
        isFlappyMode = true; 
        respawnPosition = transform.position; 
        rb.gravityScale = flappyGravity; 
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isFlappyMode) return;
        if (other.CompareTag("Seal")) StartCoroutine(WinSequence(other.gameObject));
        else if (other.CompareTag("Wall") || other.CompareTag("Ground")) StartCoroutine(DieAndRespawn());
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isFlappyMode && (collision.gameObject.CompareTag("Wall") || collision.gameObject.CompareTag("Ground")))
            StartCoroutine(DieAndRespawn());
    }

    IEnumerator DieAndRespawn()
    {
        isRespawning = true; 
        if (deathVFX != null) Instantiate(deathVFX, transform.position, Quaternion.identity);
        
        SetFishVisual(false); 
        GetComponent<Collider2D>().enabled = false;
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0; 

        yield return new WaitForSeconds(0.5f); 

        transform.position = respawnPosition;
        transform.localScale = initialScale; 
        
        if (respawnVFX != null) Instantiate(respawnVFX, transform.position, Quaternion.identity);
        SetFishVisual(true);
        
        Debug.Log("Sẵn sàng...");
        yield return new WaitForSeconds(1.0f); 
        
        GetComponent<Collider2D>().enabled = true;
        rb.gravityScale = flappyGravity; 
        isRespawning = false; 
    }

    // =========================================================
    //         LOGIC CHIẾN THẮNG & CÁC THAY ĐỔI MỚI
    // =========================================================
    IEnumerator WinSequence(GameObject sealObject)
    {
        isFlappyMode = false; 
        isCutscene = true; 
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0;
        GetComponent<Collider2D>().enabled = false; 

        if (explodeVFX != null) Instantiate(explodeVFX, transform.position, Quaternion.identity);

        // 1. Mờ Cá và Seal
        SpriteRenderer sealSR = sealObject.GetComponent<SpriteRenderer>();
        Color sealStartColor = (sealSR != null) ? sealSR.color : Color.white;
        float fadeDuration = 1.0f;
        float fadeTimer = 0f;

        while (fadeTimer < fadeDuration)
        {
            fadeTimer += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, fadeTimer / fadeDuration);

            if (allFishRenderers != null)
            {
                for (int i = 0; i < allFishRenderers.Length; i++)
                {
                    if (allFishRenderers[i] != null)
                    {
                        Color baseColor = originalFishColors[i];
                        allFishRenderers[i].color = new Color(baseColor.r, baseColor.g, baseColor.b, alpha);
                    }
                }
            }

            if (sealSR != null)
                sealSR.color = new Color(sealStartColor.r, sealStartColor.g, sealStartColor.b, alpha);

            yield return null;
        }

        SetFishVisual(false);
        if (sealSR != null) sealSR.enabled = false;
        Destroy(sealObject); 

        // 2. Camera Sequence
        yield return new WaitForSeconds(1.0f); 

        if (pillarClearer != null) pillarClearer.SinkAllPillars(); 
        if (fishCamera != null) fishCamera.Priority = 0; 
        if (stoneGateCamera != null) stoneGateCamera.Priority = 150; 

        yield return new WaitForSeconds(1.5f); 
        if (stoneGateController != null) stoneGateController.OpenGate(); 
        
        yield return new WaitForSeconds(3.0f); 
        if (stoneGateCamera != null) stoneGateCamera.Priority = 0; 

        // 3. --- CHỜ 4 GIÂY SAU KHI CAM VỀ RỒI MỚI XUẤT HIỆN ---
        yield return new WaitForSeconds(4.0f);

        // Đưa cá về cạnh Player
        if (playerTarget != null)
        {
            transform.position = playerTarget.position + Vector3.up * 1.5f;
        }

        // Hiện VFX Khói (đồng thời)
        if (respawnVFX != null) Instantiate(respawnVFX, transform.position, Quaternion.identity);
        
        // Hiện hình Cá
        if (allFishRenderers != null)
        {
            for (int i = 0; i < allFishRenderers.Length; i++)
            {
                if (allFishRenderers[i] != null)
                {
                    allFishRenderers[i].enabled = true; 
                    allFishRenderers[i].color = originalFishColors[i]; // Reset Alpha = 1
                }
            }
        }
        
        yield return new WaitForSeconds(0.5f); // Chờ xíu cho VFX nổ ra rồi hiện thoại

        // 4. Hiện thoại
        if (DialogueBoxOnly1.Instance != null && goodbyeDialogues.Length > 0)
        {
            DialogueBoxOnly1.Instance.StartDialogue(goodbyeDialogues);

            while (DialogueBoxOnly1.Instance.IsDialogueActive)
            {
                yield return null;
            }
        }

        // 5. Bay đi xa và mờ dần
        yield return StartCoroutine(FlyAwayAndFadeOut());

        UnlockPlayer();
        Debug.Log("Cá đã rời đi!");
        Destroy(gameObject);
    }

    IEnumerator FlyAwayAndFadeOut()
    {
        isLeaving = true;
        // Bay lâu hơn (4s)
        float duration = 4.0f; 
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float progress = timer / duration;

            // Bay nhanh hơn (tốc độ 5)
            transform.Translate(new Vector3(1, 0.5f, 0) * 5f * Time.deltaTime);

            float alpha = Mathf.Lerp(1f, 0f, progress);

            if (allFishRenderers != null)
            {
                for (int i = 0; i < allFishRenderers.Length; i++)
                {
                    if (allFishRenderers[i] != null)
                    {
                        Color baseColor = originalFishColors[i];
                        allFishRenderers[i].color = new Color(baseColor.r, baseColor.g, baseColor.b, alpha);
                    }
                }
            }

            yield return null;
        }
    }

    void SetFishVisual(bool isActive)
    {
        if (allFishRenderers != null)
        {
            foreach (var sr in allFishRenderers)
            {
                if (sr != null) sr.enabled = isActive;
            }
        }
    }

    void LockPlayerCompletely()
    {
        if (playerTarget != null)
        {
            Rigidbody2D prb = playerTarget.GetComponent<Rigidbody2D>();
            if (prb != null)
            {
                prb.linearVelocity = Vector2.zero;
                originalPlayerConstraints = prb.constraints;
                prb.constraints = RigidbodyConstraints2D.FreezeAll;
            }
        }
    }

    void UnlockPlayer()
    {
        if (playerTarget != null)
        {
            Rigidbody2D prb = playerTarget.GetComponent<Rigidbody2D>();
            if (prb != null)
            {
                prb.constraints = RigidbodyConstraints2D.FreezeRotation; 
            }
        }
    }
}