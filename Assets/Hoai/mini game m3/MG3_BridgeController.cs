using UnityEngine;
using System.Collections;

public class MG3_BridgeController : MonoBehaviour
{
    public float downDistance = 3f;
    public float moveSpeed = 2f;
    public float riseDelay = 2f;

    private Vector3 originalPos;
    private Vector3 loweredPos;
    private BoxCollider2D col;

    void Start()
    {
        originalPos = transform.position;
        loweredPos = originalPos + Vector3.down * downDistance;
        col = GetComponent<BoxCollider2D>();
    }

    public void LowerBridge()
    {
        StopAllCoroutines();
        StartCoroutine(LowerRoutine());
    }

    IEnumerator LowerRoutine()
    {
        col.enabled = false;

        while (Vector3.Distance(transform.position, loweredPos) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(transform.position, loweredPos, moveSpeed * Time.deltaTime);
            yield return null;
        }

        transform.position = loweredPos;

        yield return new WaitForSeconds(riseDelay);

        StartCoroutine(RaiseRoutine());
    }

    IEnumerator RaiseRoutine()
    {
        while (Vector3.Distance(transform.position, originalPos) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(transform.position, originalPos, moveSpeed * Time.deltaTime);
            yield return null;
        }

        transform.position = originalPos;
        col.enabled = true;
    }
}
