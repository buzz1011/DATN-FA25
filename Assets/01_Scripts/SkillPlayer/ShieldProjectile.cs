using UnityEngine;

public class ShieldProjectile : MonoBehaviour
{
    [Header("--- MOVEMENT ---")]
    public float speed = 15f;
    public float maxDistance = 8f;
    public float rotateSpeed = 800f;

    [Header("--- GHOST EFFECT ---")]
    public GameObject ghostPrefab; 
    public float ghostDelay = 0.05f; 
    public Color ghostColor = new Color(0f, 1f, 1f, 1f); 

    [Header("--- VFX ---")]
    public GameObject catchVfxPrefab; 

    // BIẾN KẾT NỐI
    [HideInInspector] public Transform player;
    [HideInInspector] public Animator anim;

    private Vector3 startPos;
    private bool returning = false;
    private float ghostTimer;
    private SpriteRenderer sr;
    private Vector2 moveDirection; 

    private Transform targetReturnPoint;
    
    // --- BIẾN QUAN TRỌNG MỚI: Để gọi ngược về Player ---
    private PlayerThrowShield playerScript;

    // --- HÀM KHỞI TẠO ĐÃ ĐƯỢC SỬA ĐỔI (Nhận 5 tham số) ---
    public void Initialize(Transform _player, Animator _anim, Vector2 _direction, Transform _catchPoint, PlayerThrowShield _script)
    {
        player = _player;
        anim = _anim;
        moveDirection = _direction;
        targetReturnPoint = _catchPoint;
        
        // Lưu lại script ném để khi quay về thì báo cáo "Tôi đã về rồi"
        playerScript = _script;

        if (moveDirection.x < 0)
        {
            Vector3 scale = transform.localScale;
            scale.x = -Mathf.Abs(scale.x); 
            transform.localScale = scale;
        }
    }

    void Start()
    {
        startPos = transform.position;
        sr = GetComponent<SpriteRenderer>();
        ghostTimer = 0f;
        if (moveDirection == Vector2.zero) moveDirection = Vector2.right;
    }

    void Update()
    {
        float rotateDir = (moveDirection.x > 0) ? -1 : 1;
        transform.Rotate(0, 0, rotateSpeed * rotateDir * Time.deltaTime);

        HandleMovement();
        HandleGhostSpawn();
    }

    void HandleMovement()
    {
        if (!returning)
        {
            // --- BAY RA ---
            transform.Translate(moveDirection * speed * Time.deltaTime, Space.World);

            if (Vector2.Distance(startPos, transform.position) >= maxDistance)
            {
                returning = true;
            }
        }
        else
        {
            // --- QUAY VỀ ---
            if (player == null) { Destroy(gameObject); return; }

            // Xác định mục tiêu
            Vector3 targetPos = targetReturnPoint != null ? targetReturnPoint.position : player.position;

            // Bay về
            transform.position = Vector2.MoveTowards(transform.position, targetPos, speed * 1.2f * Time.deltaTime);

            // Kiểm tra va chạm (Bắt dính)
            if (Vector2.Distance(targetPos, transform.position) < 0.5f)
            {
                AudioManager.Instance.PlaySFX("ShieldIn");
                CatchShield();
            }
        }
    }
    
    void HandleGhostSpawn()
    {
        if (ghostPrefab == null || sr == null) return;
        ghostTimer -= Time.deltaTime;
        if (ghostTimer <= 0) { SpawnGhost(); ghostTimer = ghostDelay; }
    }

    void SpawnGhost()
    {
        GameObject ghost = Instantiate(ghostPrefab, transform.position, transform.rotation);
        ghost.transform.localScale = transform.localScale;
        ShieldGhost ghostScript = ghost.GetComponent<ShieldGhost>();
        if (ghostScript != null) ghostScript.Init(sr.sprite, ghostColor);
    }

    void CatchShield()
    {
        // --- GỌI NGƯỢC VỀ PLAYER ĐỂ BẮT ĐẦU COOLDOWN ---
        if (playerScript != null)
        {
            playerScript.OnShieldReturned();
        }
        // -------------------------------------------------------

        if (anim != null) anim.SetBool("isHaveShield", true);
        if (catchVfxPrefab != null) Instantiate(catchVfxPrefab, transform.position, Quaternion.identity);
        
        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ground") && !returning) returning = true;
    }
}