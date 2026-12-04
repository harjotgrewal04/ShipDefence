using UnityEngine;

public class BaseStats : MonoBehaviour
{
    public float baseHealth = 500f;
    public float currentBaseHealth;
    
    void Start()
    {
        currentBaseHealth = baseHealth;
    }
    public void UpgradeHealth()
    {
        baseHealth += 100f;
    }

    public void RestoreHealth()
    {
        currentBaseHealth = baseHealth;
    }

    public void removeHealth()
    {
        currentBaseHealth -= 10f;
    }
    

}
