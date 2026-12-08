using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private int coinValue = 10;
    public int GetCoinValue()
    {
        return coinValue;
    }
    public void DestroyCoin()
    {
        Destroy(gameObject);
    }
}
