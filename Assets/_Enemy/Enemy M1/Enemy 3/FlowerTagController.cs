using UnityEngine;

public class FlowerTagController : MonoBehaviour
{
    [Header("Cài đặt Tag cho Hoa")]
    [SerializeField] private string targetTag ="CarnivorousPlants"; 
    public void EnableCollisionTag()
    {
        gameObject.tag = targetTag;
    }

    public void DisableCollisionTag()
    {
        gameObject.tag = "Untagged"; 
    }
}