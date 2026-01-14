using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class Movement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float runSpeed = 8f;
    public float jumpForce = 12f;
    public int extraJumps = 1;

    [Header("Idle 2 Settings")]
    public float timeToIdle2 = 5f;
    private float idleTimer = 0f;

    [Header("Wall Jump Settings")]
    public Transform wallCheck;
    public float wallCheckDistance = 0.3f;
    public float wallSlideSpeed = 1.5f;
    public float wallJumpForce = 12f;
    public Vector2 wallJumpDirection = new Vector2(1f, 1.2f);
    public float wallJumpDuration = 0.2f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("Spawn Facing")]
    public bool faceRightOnSpawn = true;

    [Header("VFX Prefabs")]
    public GameObject jumpVFX;
    public GameObject landingVFX;
    public GameObject wallJumpVFX;

    [Header("VFX Points")]
    public Transform groundVFXPoint; // Cho Jump và Land
    public Transform wallVFXPoint;   // Cho Wall Jump

    [Header("External Effects")]
    [Range(0f, 1f)]
    public float externalSpeedMultiplier = 1f;
    [Range(0f, 1f)]
    public float externalJumpMultiplier = 1f;

    // =========================
    // ✅ AUDIO
    // =========================
    [Header("Audio - OneShot SFX Names (AudioManager.sfxSounds)")]
    public string sfxJump = "Jump";
    public string sfxLand = "Land";
    public string sfxWallJump = "WallJump";
    public string sfxAttack1 = "Attack1";
    public string sfxAttack2 = "Attack2";

    [Header("Audio - Loop SFX Names (AudioManager.sfxSounds)")]
    public string loopFootstepWalk = "Footstep_Walk_Loop";
    public string loopFootstepRun  = "Footstep_Run_Loop";
    public string loopWallSlide    = "WallSlide_Loop";

    private string currentLoopName = null;

    private Rigidbody2D rb;
    private Animator anim;

    private float moveInput;
    private bool isFacingRight = true;
    private bool isRunning;

    private bool isGrounded, wasGrounded;
    private bool isTouchingWall;
    private bool isWallSliding;
    private bool isWallJumping;

    private bool isKnockedBack = false;

    // ==== LOCK BY NPC ====
    private bool controlsLocked = false;
    private Vector3 lockedPosition;

    private int jumpCount;

    public bool IsGrounded => isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        wallJumpDirection.Normalize();

        // Xác định hướng ban đầu dựa vào scale hiện tại
        if (transform.localScale.x > 0)
            isFacingRight = true;
        else
            isFacingRight = false;

        externalSpeedMultiplier = 1f;
        externalJumpMultiplier = 1f;
    }

    void Update()
    {
        // Nếu đang bị NPC khoá → không đọc input, giữ nguyên vị trí
        if (controlsLocked)
        {
            transform.position = lockedPosition;
            moveInput = 0f;
            isRunning = false;

            // ✅ AUDIO: thả phím/khóa là tắt loop ngay
            StopCurrentLoop();
            return;
        }

        if (isKnockedBack)
        {
            StopCurrentLoop();
            return;
        }

        moveInput = Input.GetAxisRaw("Horizontal");
        isRunning = Input.GetKey(KeyCode.LeftShift);

        if (moveInput == 0 && isGrounded)
            idleTimer += Time.deltaTime;
        else
            idleTimer = 0f;

        if (Input.anyKeyDown) idleTimer = 0f;

        if (moveInput > 0 && !isFacingRight) Flip();
        else if (moveInput < 0 && isFacingRight) Flip();

        wasGrounded = isGrounded;

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        isTouchingWall = Physics2D.Raycast(
            wallCheck.position,
            Vector2.right * transform.localScale.x,
            wallCheckDistance,
            groundLayer
        );

        if (isGrounded)
        {
            jumpCount = extraJumps;
        }

        WallSlide();

        if (Input.GetButtonDown("Jump"))
        {
            if (TryGetComponent<PlayerDash>(out var dash) && dash.IsDashing()) return;

            if (isGrounded)
            {
                Jump();
            }
            else if (jumpCount > 0 && !isTouchingWall)
            {
                Jump();
                jumpCount--;
            }
            else if (isWallSliding)
            {
                StartCoroutine(WallJump());
            }
        }

        if (Input.GetKeyDown(KeyCode.J))
        {
            anim.SetTrigger("Attack1");
            PlaySFXSafe(sfxAttack1);
        }
        if (Input.GetKeyDown(KeyCode.K))
        {
            anim.SetTrigger("Attack2");
            PlaySFXSafe(sfxAttack2);
        }

        UpdateAnimator();

        // ✅ AUDIO LOOP: bước chân + trượt tường (giữ -> kêu, thả -> tắt ngay)
        HandleLoopMovementAudio();
    }

    void FixedUpdate()
    {
        // Khóa luôn trong FixedUpdate
        if (controlsLocked)
        {
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = Vector2.zero;
#else
            rb.velocity = Vector2.zero;
#endif
            return;
        }

        if (isKnockedBack) return;

        if (TryGetComponent<PlayerDash>(out var dash) && dash.IsDashing())
            return;

        if (isWallJumping) return;

        float baseSpeed = isRunning ? runSpeed : moveSpeed;
        float currentSpeed = baseSpeed * externalSpeedMultiplier;

#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = new Vector2(moveInput * currentSpeed, rb.linearVelocity.y);
#else
        rb.velocity = new Vector2(moveInput * currentSpeed, rb.velocity.y);
#endif
    }

    public void StopMoveForKnockback(float duration)
    {
        StartCoroutine(KnockbackRoutine(duration));
    }

    IEnumerator KnockbackRoutine(float duration)
    {
        isKnockedBack = true;
        moveInput = 0f;

        // ✅ AUDIO: knockback là tắt loop ngay
        StopCurrentLoop();

        yield return new WaitForSeconds(duration);
        isKnockedBack = false;
    }

    void Jump()
    {
        float effectiveJumpForce = jumpForce * externalJumpMultiplier;

#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, effectiveJumpForce);
#else
        rb.velocity = new Vector2(rb.velocity.x, effectiveJumpForce);
#endif
        anim.SetBool("isJumping", true);
        idleTimer = 0;

        // ✅ AUDIO: Jump (oneshot)
        PlaySFXSafe(sfxJump);

        if (isGrounded)
        {
            // Jump: KHÔNG đảo ngược hướng (false)
            SpawnVFX(jumpVFX, groundVFXPoint != null ? groundVFXPoint.position : transform.position, false);
        }
    }

    void WallSlide()
    {
        bool slidingNow = isTouchingWall && !isGrounded && moveInput != 0;

        if (slidingNow)
        {
            isWallSliding = true;
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                Mathf.Clamp(rb.linearVelocity.y, -wallSlideSpeed, float.MaxValue)
            );
#else
            rb.velocity = new Vector2(
                rb.velocity.x,
                Mathf.Clamp(rb.velocity.y, -wallSlideSpeed, float.MaxValue)
            );
#endif
            jumpCount = extraJumps;
        }
        else
        {
            isWallSliding = false;
        }

        anim.SetBool("isWallSliding", isWallSliding);
    }

    IEnumerator WallJump()
    {
        isWallJumping = true;

        float effectiveWallJumpForce = wallJumpForce * externalJumpMultiplier;

#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = new Vector2(
            wallJumpDirection.x * -Mathf.Sign(transform.localScale.x) * effectiveWallJumpForce,
            wallJumpDirection.y * effectiveWallJumpForce
        );
#else
        rb.velocity = new Vector2(
            wallJumpDirection.x * -Mathf.Sign(transform.localScale.x) * effectiveWallJumpForce,
            wallJumpDirection.y * effectiveWallJumpForce
        );
#endif

        // ✅ AUDIO: Wall Jump (oneshot)
        PlaySFXSafe(sfxWallJump);

        // ✅ AUDIO: đang walljump thì tắt loop trượt/bước chân ngay
        StopCurrentLoop();

        // Wall Jump: ĐẢO NGƯỢC hướng (true)
        Vector3 spawnPos = wallVFXPoint != null ? wallVFXPoint.position : wallCheck.position;
        SpawnVFX(wallJumpVFX, spawnPos, true);

        yield return new WaitForSeconds(wallJumpDuration);
        isWallJumping = false;
    }

    void Flip()
    {
        isFacingRight = !isFacingRight;
        transform.localScale = new Vector3(
            -transform.localScale.x,
            transform.localScale.y,
            transform.localScale.z
        );

        if (TryGetComponent<PlayerAttack>(out var atk))
            atk.SetFacingDirection(isFacingRight);
    }

    void UpdateAnimator()
    {
        anim.SetBool("isGrounded", isGrounded);

        bool isWalking = moveInput != 0 && !isRunning && isGrounded && !isKnockedBack;
        bool isRunningAnim = moveInput != 0 && isRunning && isGrounded && !isKnockedBack;

        anim.SetBool("isWalking", isWalking);
        anim.SetBool("isRunning", isRunningAnim);
        anim.SetBool("isJumping", !isGrounded && !isWallSliding);

        bool shouldIdle2 = idleTimer >= timeToIdle2;
        anim.SetBool("isIdle2", shouldIdle2);

        if (!wasGrounded && isGrounded)
        {
            anim.SetBool("isJumping", false);
            anim.SetTrigger("Land");

            // ✅ AUDIO: Land (oneshot)
            PlaySFXSafe(sfxLand);

            // Landing: KHÔNG đảo ngược hướng (false)
            SpawnVFX(landingVFX, groundVFXPoint != null ? groundVFXPoint.position : groundCheck.position, false);
        }
    }

    // --- HÀM VFX ---
    // reverseDirection: Nếu true thì sẽ lật ngược lại so với hướng Player
    void SpawnVFX(GameObject prefab, Vector3 position, bool reverseDirection)
    {
        if (prefab != null)
        {
            GameObject vfx = Instantiate(prefab, position, Quaternion.identity);

            Vector3 vfxScale = vfx.transform.localScale;

            // 1. Lấy hướng Player (isFacingRight)
            float facingMultipler = isFacingRight ? -1 : 1;

            // 2. Nếu cần đảo ngược (cho Wall Jump), nhân thêm -1
            if (reverseDirection) facingMultipler *= -1;

            // 3. Áp dụng scale
            vfxScale.x = Mathf.Abs(vfxScale.x) * facingMultipler;

            vfx.transform.localScale = vfxScale;

            Destroy(vfx, 1f);
        }
    }

    public void SetExternalSpeedMultiplier(float value)
    {
        externalSpeedMultiplier = Mathf.Clamp01(value);
    }

    public void SetExternalJumpMultiplier(float value)
    {
        externalJumpMultiplier = Mathf.Clamp01(value);
    }

    public void ResetExternalMultipliers()
    {
        externalSpeedMultiplier = 1f;
        externalJumpMultiplier = 1f;
    }

    // ✅ Hàm để NPC gọi khoá / mở Player
    public void SetControlsLocked(bool locked)
    {
        controlsLocked = locked;

        if (locked)
        {
            // Lưu lại vị trí hiện tại để giữ nguyên
            lockedPosition = transform.position;

#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = Vector2.zero;
#else
            rb.velocity = Vector2.zero;
#endif

            // ✅ AUDIO: khóa là tắt loop ngay
            StopCurrentLoop();
        }
    }

    // =========================
    // ✅ AUDIO HELPERS
    // =========================
    void PlaySFXSafe(string sfxName)
    {
        if (string.IsNullOrEmpty(sfxName)) return;
        if (AudioManager.Instance == null) return;
        AudioManager.Instance.PlaySFX(sfxName);
    }

    void PlayLoopSafe(string loopName)
    {
        if (string.IsNullOrEmpty(loopName)) return;
        if (AudioManager.Instance == null) return;
        AudioManager.Instance.PlayLoopSFX(loopName);
    }

    void StopCurrentLoop()
    {
        if (currentLoopName == null) return;
        if (AudioManager.Instance == null) return;

        AudioManager.Instance.StopLoopSFX();
        currentLoopName = null;
    }

    void SetLoop(string loopNameOrNull)
    {
        // Không đổi nếu đang đúng loop
        if (currentLoopName == loopNameOrNull) return;

        // Stop loop cũ
        if (currentLoopName != null)
        {
            StopCurrentLoop();
        }

        // Play loop mới
        if (!string.IsNullOrEmpty(loopNameOrNull))
        {
            PlayLoopSafe(loopNameOrNull);
            currentLoopName = loopNameOrNull;
        }
    }

    void HandleLoopMovementAudio()
    {
        // Các trường hợp phải tắt ngay
        if (controlsLocked || isKnockedBack)
        {
            SetLoop(null);
            return;
        }

        if (TryGetComponent<PlayerDash>(out var dash) && dash.IsDashing())
        {
            SetLoop(null);
            return;
        }

        if (isWallJumping)
        {
            SetLoop(null);
            return;
        }

        // Ưu tiên wall slide loop
        if (isWallSliding)
        {
            SetLoop(loopWallSlide);
            return;
        }

        // Bước chân loop: chỉ khi grounded và đang bấm di chuyển
        if (isGrounded && moveInput != 0f)
        {
            SetLoop(isRunning ? loopFootstepRun : loopFootstepWalk);
            return;
        }

        // Thả phím / đứng yên / trên không -> tắt ngay
        SetLoop(null);
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }

        if (wallCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(
                wallCheck.position,
                wallCheck.position + Vector3.right * transform.localScale.x * wallCheckDistance
            );
        }
    }
}
