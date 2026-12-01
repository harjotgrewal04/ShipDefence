using UnityEngine;

public class BaseStats : MonoBehaviour
{
    public float baseHealth = 500f;

    public void UpgradeHealth()
    {
        baseHealth += 100f;
    }

    public void removeHealth()
    {
        baseHealth -= 10f;
    }
    

}
