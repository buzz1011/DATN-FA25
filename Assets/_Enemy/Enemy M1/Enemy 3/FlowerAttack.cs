using UnityEngine;
using System.Collections;

public class FlowerAttack : MonoBehaviour
{
    [Header("Cài đặt")]
    [SerializeField] private float attackInterval = 9f; 

    [Header("Hoạt ảnh")]
    [SerializeField] private Animator animator;
    private int attackHash; 

    private void Start()
    {
        attackHash = Animator.StringToHash("attack"); 
        StartCoroutine(AttackRoutine());
    }
    private IEnumerator AttackRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(attackInterval); 
            animator.SetTrigger(attackHash);
        }
    }
}
