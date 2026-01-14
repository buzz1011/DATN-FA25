using UnityEngine;

public class EnbleObject1 : MonoBehaviour
{
    public GameObject obj;

    private void Start()
    {
        obj.SetActive(false);
    }

    public void OnEnable()
    {
        obj.SetActive(true);
    }
}
