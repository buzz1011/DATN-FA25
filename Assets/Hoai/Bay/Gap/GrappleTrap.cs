using UnityEngine;
using System.Collections;

public class GrappleTrap : MonoBehaviour
{
    public enum State { Rotate, Shoot, Retract, HoldingPlayer }

    [Header("Cấu hình Chế độ")]
    [Tooltip("Tích: Ngắm Player khi vào tầm. Bỏ tích: Bắn liên tục theo nhịp.")]
    public bool useAutoAim = true; 

    [Header("Cấu hình Cơ Bản")]
    public Transform clawTransform; 
    public LineRenderer lineRenderer; 
    
    [Header("Cấu hình Điểm Gắn (MỚI)")]
    [Tooltip("Tạo một GameObject con nằm ở miệng ngàm rồi kéo vào đây")]
    public Transform holdPoint; // <-- THAY THẾ CHO OFFSET

    [Header("Cấu hình Di Chuyển")]
    public float rotateSpeed = 50f;   
    public float maxAngle = 60f;      
    public float shootSpeed = 5.0f;  
    public float maxDistance = 15.0f; 

    [Header("Cấu hình Tự Động Ngắm")]
    public float detectRadius = 20.0f; 
    public float aimSpeed = 2.0f;      

    [Header("Cấu hình Bắn Liên Tục")]
    public float autoShootInterval = 2.0f; 

    [Header("Thời gian")]
    public float waitBeforeNextShot = 1.0f; 
    public float dropDelay = 0.5f;          

    // Biến nội bộ
    private State currentState = State.Rotate;
    private float currentAngle = 0f;
    private float rotateDirection = 1f;
    private Transform caughtPlayer; 
    private Transform playerTarget; 
    private float shootTimer = 0f; 

    void Start()
    {
        if (lineRenderer != null) lineRenderer.positionCount = 2;
        
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) playerTarget = p.transform;

        // Kiểm tra an toàn
        if (holdPoint == null)
        {
            Debug.LogError("CHƯA GÁN HOLD POINT! Hãy tạo một object con ở miệng ngàm và kéo vào script.");
        }
    }

    void Update()
    {

        if (playerTarget == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) playerTarget = p.transform;
        }
        
        if (lineRenderer != null)
        {
            lineRenderer.SetPosition(0, transform.position);
            lineRenderer.SetPosition(1, clawTransform.position);
        }

        switch (currentState)
        {
            case State.Rotate:
                if (useAutoAim)
                {
                    if (IsPlayerInRange()) AimAtPlayer();
                    else IdleRotation();
                }
                else
                {
                    IdleRotation();
                    shootTimer += Time.deltaTime;
                    if (shootTimer >= autoShootInterval)
                    {
                        StartCoroutine(ShootRoutine());
                        shootTimer = 0f;
                    }
                }
                break;
                
            case State.HoldingPlayer:
                // --- LOGIC MỚI: Dính chặt vào điểm HoldPoint ---
                if (caughtPlayer != null && holdPoint != null)
                {
                    caughtPlayer.position = holdPoint.position;
                    // Reset rotation của player cho thẳng (tùy chọn)
                    caughtPlayer.rotation = Quaternion.identity; 
                }
                break;
        }
    }

    bool IsPlayerInRange()
    {
        if (playerTarget == null) return false;
        return Vector3.Distance(transform.position, playerTarget.position) <= detectRadius;
    }

    void IdleRotation()
    {
        currentAngle += rotateSpeed * rotateDirection * Time.deltaTime;
        if (Mathf.Abs(currentAngle) > maxAngle)
        {
            rotateDirection *= -1;
            currentAngle = Mathf.Clamp(currentAngle, -maxAngle, maxAngle);
        }
        transform.rotation = Quaternion.Euler(0, 0, currentAngle);
    }

    void AimAtPlayer()
    {
        if (playerTarget == null) return;

        Vector3 dirToPlayer = playerTarget.position - transform.position;
        float targetAngle = Mathf.Atan2(dirToPlayer.y, dirToPlayer.x) * Mathf.Rad2Deg + 90f;
        targetAngle = Mathf.Clamp(targetAngle, -maxAngle, maxAngle);

        float smoothAngle = Mathf.MoveTowardsAngle(transform.eulerAngles.z, targetAngle, rotateSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Euler(0, 0, smoothAngle);

        currentAngle = targetAngle; 

        if (Mathf.Abs(Mathf.DeltaAngle(transform.eulerAngles.z, targetAngle)) < 5f)
        {
            if (Random.value < 0.05f) StartCoroutine(ShootRoutine());
        }
    }

    IEnumerator ShootRoutine()
    {
        currentState = State.Shoot;
        
        Vector3 direction = -transform.up; 
        Vector3 targetPos = transform.position + direction * maxDistance;

        while (Vector3.Distance(clawTransform.position, targetPos) > 0.1f && currentState == State.Shoot)
        {
            clawTransform.position = Vector3.MoveTowards(clawTransform.position, targetPos, shootSpeed * Time.deltaTime);
            yield return null;
        }

        if (currentState == State.Shoot)
        {
            StartCoroutine(RetractRoutine());
        }
    }

    public void OnClawHitPlayer(Transform player)
    {
        if (currentState == State.Shoot)
        {
            currentState = State.HoldingPlayer;
            caughtPlayer = player;
            
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if(rb) 
            {
                rb.linearVelocity = Vector2.zero;
                rb.simulated = false; 
            }

            StartCoroutine(RetractRoutine());
        }
    }

    public void OnClawHitGround()
    {
        if (currentState == State.Shoot)
        {
            StartCoroutine(RetractRoutine());
        }
    }

    IEnumerator RetractRoutine()
    {
        currentState = State.Retract; 

        while (Vector3.Distance(clawTransform.position, transform.position) > 0.1f)
        {
            clawTransform.position = Vector3.MoveTowards(clawTransform.position, transform.position, shootSpeed * Time.deltaTime);
            
            // Cập nhật vị trí Player dính vào HoldPoint
            if (caughtPlayer != null) 
            {
                currentState = State.HoldingPlayer;
                if (holdPoint != null) caughtPlayer.position = holdPoint.position;
            }

            yield return null;
        }

        clawTransform.position = transform.position;

        if (caughtPlayer != null)
        {
            yield return new WaitForSeconds(dropDelay);

            Rigidbody2D rb = caughtPlayer.GetComponent<Rigidbody2D>();
            if(rb) 
            {
                rb.simulated = true; 
                rb.linearVelocity = Vector2.zero; 
            }
            
            caughtPlayer = null;
        }

        yield return new WaitForSeconds(waitBeforeNextShot);
        currentState = State.Rotate;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        if (useAutoAim) Gizmos.DrawWireSphere(transform.position, detectRadius);
        
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, transform.position - transform.up * maxDistance);
    }
}