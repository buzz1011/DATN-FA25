using UnityEngine;
using Unity.Cinemachine;

public class CameraLookAround : MonoBehaviour
{
    public CinemachineCamera cineCam;
    private CinemachineFollow follow;

    [Header("Offsets")]
    public Vector2 defaultOffset = new Vector2(0f, 1.5f);
    public Vector2 lookDownOffset = new Vector2(0f, 0.2f);
    public Vector2 lookUpOffset = new Vector2(0f, 2.5f);

    [Header("Settings")]
    public float lerpSpeed = 4f;
    public float holdTime = 0.25f; // giữ chút mới nhìn xuống

    private float holdTimer;

    void Start()
    {
        follow = cineCam.GetComponent<CinemachineFollow>();
        follow.FollowOffset = new Vector3(defaultOffset.x, defaultOffset.y, -10f);
    }

    void Update()
    {
        Vector2 finalOffset = defaultOffset;

        bool lookDown = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);
        bool lookUp = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);

        if (lookUp)
        {
            finalOffset = lookUpOffset;
            holdTimer = 0f;
        }
        else if (lookDown)
        {
            holdTimer += Time.deltaTime;
            if (holdTimer >= holdTime)
                finalOffset = lookDownOffset;
        }
        else
        {
            holdTimer = 0f;
        }

        follow.FollowOffset = Vector3.Lerp(
            follow.FollowOffset,
            new Vector3(finalOffset.x, finalOffset.y, -10f),
            Time.deltaTime * lerpSpeed
        );
    }
}
