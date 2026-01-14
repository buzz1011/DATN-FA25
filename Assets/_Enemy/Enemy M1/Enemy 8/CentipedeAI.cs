using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class CentipedeAI : MonoBehaviour
{
    [Header("Cài đặt Di chuyển")]
    [Tooltip("Tốc độ di chuyển TỐI ĐA lên/xuống")]
    public float moveSpeed = 2f;
    [Tooltip("Độ cao con rết sẽ trồi lên (tính từ điểm bắt đầu)")]
    public float peakHeight = 4f;

    [Tooltip("Thời gian làm mượt di chuyển (càng nhỏ càng nhanh)")]
    public float smoothTime = 0.15f; 

    [Header("Cài đặt Thời gian")]
    [Tooltip("Thời gian đứng yên trên đỉnh (giây)")]
    public float peekWaitTime = 1.0f;
    [Tooltip("Thời gian chờ dưới đất (giây)")]
    public float hideWaitTime = 3.0f;
    private Vector2 hiddenPosition; 
    private Vector2 peakPosition;   

    // State machine
    private enum State
    {
        HIDING,     
        EMERGING,   
        PEEKING,    
        RETREATING  
    }
    private State currentState;
    private float waitTimer; 
    private Animator anim;
    private Vector2 smoothVelocity;

    void Start()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.isKinematic = true;
        rb.gravityScale = 0;

        hiddenPosition = transform.position;
        peakPosition = new Vector2(hiddenPosition.x, hiddenPosition.y + peakHeight);

        anim = GetComponentInChildren<Animator>();
        if (anim == null)
        {
            Debug.LogError("Không tìm thấy Animator trên Centipede!", this.gameObject);
        }
        
        currentState = State.HIDING;
        waitTimer = hideWaitTime;
    }

    void Update()
    {
        // Quản lý trạng thái
        switch (currentState)
        {
            // --- 1. ĐANG ẨN (Chờ 3s) ---
            case State.HIDING:
                // Khi ẩn dưới đất, tốc độ vẫn là 0
                if (anim != null) anim.speed = 0;

                waitTimer -= Time.deltaTime;
                if (waitTimer <= 0)
                {
                    currentState = State.EMERGING;
                    smoothVelocity = Vector2.zero; 
                }
                break;

            // --- 2. ĐANG TRỒI LÊN ---
            case State.EMERGING:
                // Khi di chuyển, tốc độ là 1
                if (anim != null) anim.speed = 1;

                transform.position = Vector2.SmoothDamp(
                    transform.position,     
                    peakPosition,           
                    ref smoothVelocity,     
                    smoothTime,             
                    moveSpeed               
                );

                if (Vector2.Distance(transform.position, peakPosition) < 0.05f)
                {
                    transform.position = peakPosition; 
                    currentState = State.PEEKING;
                    waitTimer = peekWaitTime; 
                }
                break;

            // --- 3. ĐANG CHỜ TRÊN ĐỈNH (1s) ---
            case State.PEEKING:
                // CẬP NHẬT: Đặt tốc độ là 0.3f theo yêu cầu của bạn
                if (anim != null) anim.speed = 0.3f;

                waitTimer -= Time.deltaTime;
                if (waitTimer <= 0)
                {
                    currentState = State.RETREATING;
                    smoothVelocity = Vector2.zero; 
                }
                break;

            // --- 4. ĐANG THỤT XUỐNG ---
            case State.RETREATING:
                // Khi di chuyển, tốc độ là 1
                if (anim != null) anim.speed = 1;
                
                transform.position = Vector2.SmoothDamp(
                    transform.position,     
                    hiddenPosition,         
                    ref smoothVelocity,     
                    smoothTime,             
                    moveSpeed               
                );

                if (Vector2.Distance(transform.position, hiddenPosition) < 0.05f)
                {
                    transform.position = hiddenPosition; 
                    currentState = State.HIDING;
                    waitTimer = hideWaitTime; 
                }
                break;
        }
    }
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector2 startPos = (Application.isPlaying) ? hiddenPosition : (Vector2)transform.position;
        Vector2 endPos = new Vector2(startPos.x, startPos.y + peakHeight);
        
        Gizmos.DrawLine(startPos, endPos);
        Gizmos.DrawWireSphere(endPos, 0.25f); 
    }
}