using UnityEngine;

public class DestroyAfterTimeline : MonoBehaviour
{
    [Header("Object sẽ bị xóa sau Timeline")]
    public GameObject target;

    public void Remove()
    {
        if (target != null)
            Destroy(target);
    }
}
