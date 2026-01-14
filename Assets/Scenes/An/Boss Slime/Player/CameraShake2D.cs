using System.Collections;
using UnityEngine;

public class CameraShake2D : MonoBehaviour
{
    private static CameraShake2D _inst;
    private Vector3 _origLocalPos;

    private void Awake()
    {
        _inst = this;
        _origLocalPos = transform.localPosition;
    }

    /// <summary>
    /// Gọi ở bất kỳ script nào: CameraShake2D.Shake(duration, magnitude)
    /// </summary>
    public static void Shake(float duration, float magnitude)
    {
        if (_inst != null)
            _inst.StartCoroutine(_inst.CoShake(duration, magnitude));
    }

    private IEnumerator CoShake(float duration, float magnitude)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime; // chạy cả khi HitStop (timeScale=0)
            float x = (Random.value * 2f - 1f) * magnitude;
            float y = (Random.value * 2f - 1f) * magnitude;
            transform.localPosition = _origLocalPos + new Vector3(x, y, 0f);
            yield return null;
        }
        transform.localPosition = _origLocalPos;
    }
}
