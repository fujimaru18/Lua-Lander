using UnityEngine;

public class Fuel : MonoBehaviour
{
    public float fuelValue = 10f;
    public void DestroyFuel()
    {
        Destroy(gameObject);
    }
    
}
