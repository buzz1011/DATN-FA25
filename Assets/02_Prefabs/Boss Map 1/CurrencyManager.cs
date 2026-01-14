using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance;
    public int currency = 0;

    private void Awake()
    {
        Instance = this;
    }

    public void Add(int value)
    {
        currency += value;
        Debug.Log("💰 Currency = " + currency);
    }
}
