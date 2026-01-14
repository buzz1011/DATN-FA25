using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class HeavyGravityZone2D : MonoBehaviour
{
    [Header("General")]
    public string playerTag = "Player";

    [Header("Physics Debuff")]
    [Tooltip("Nhân trọng lực (2 = gấp đôi).")]
    public float gravityMultiplier = 2f;

    [Tooltip("Tăng thêm drag để bị rít lại.")]
    public float extraDrag = 3f;

    [Header("Move / Jump Debuff")]
    [Range(0f, 1f)]
    [Tooltip("Hệ số tốc độ chạy (0.4 = còn 40%).")]
    public float speedMultiplier = 0.4f;

    [Range(0f, 1f)]
    [Tooltip("Hệ số lực nhảy (0.6 = nhảy thấp hơn).")]
    public float jumpMultiplier = 0.6f;

    [Header("Đè xuống thêm")]
    [Tooltip("Lực đè xuống thêm mỗi FixedUpdate (0 = tắt).")]
    public float extraDownForce = 0f;

    class RBState
    {
        public float originalGravity;
        public float originalDrag;
        public int insideCount;
    }

    private Dictionary<Rigidbody2D, RBState> rbStates = new Dictionary<Rigidbody2D, RBState>();

    private void Awake()
    {
        var col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag))
            return;

        Rigidbody2D rb = other.attachedRigidbody;
        if (rb == null)
            return;

        RBState state;
        if (!rbStates.TryGetValue(rb, out state))
        {
            state = new RBState
            {
                originalGravity = rb.gravityScale,
                originalDrag = rb.linearDamping,
                insideCount = 0
            };
            rbStates.Add(rb, state);
        }

        state.insideCount++;

        rb.gravityScale = state.originalGravity * gravityMultiplier;
        rb.linearDamping = state.originalDrag + extraDrag;

        // Gọi vào script Movement để slow
        var movement = other.GetComponentInParent<Movement>();
        if (movement != null)
        {
            movement.SetExternalSpeedMultiplier(speedMultiplier);
            movement.SetExternalJumpMultiplier(jumpMultiplier);
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag))
            return;

        if (extraDownForce > 0f)
        {
            Rigidbody2D rb = other.attachedRigidbody;
            if (rb != null)
            {
                rb.AddForce(Vector2.down * extraDownForce, ForceMode2D.Force);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag))
            return;

        Rigidbody2D rb = other.attachedRigidbody;
        if (rb == null)
            return;

        if (!rbStates.TryGetValue(rb, out var state))
            return;

        state.insideCount--;

        if (state.insideCount <= 0)
        {
            rb.gravityScale = state.originalGravity;
            rb.linearDamping = state.originalDrag;
            rbStates.Remove(rb);

            var movement = other.GetComponentInParent<Movement>();
            if (movement != null)
            {
                movement.ResetExternalMultipliers();
            }
        }
    }
}
