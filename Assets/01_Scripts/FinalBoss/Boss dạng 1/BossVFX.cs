using UnityEngine;

public class BossVFX : MonoBehaviour
{
    [Header("Jump Smoke")]
    public GameObject jumpSmokePrefab;
    public Transform footPoint;

    // GỌI TỪ ANIMATION EVENT
    public void SpawnJumpSmoke()
    {
        if (jumpSmokePrefab == null || footPoint == null) return;

        Instantiate(
            jumpSmokePrefab,
            footPoint.position,
            Quaternion.identity
        );
    }
}
