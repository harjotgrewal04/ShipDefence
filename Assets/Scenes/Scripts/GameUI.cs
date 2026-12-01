using UnityEngine;
using TMPro;

public class GameUI : MonoBehaviour
{
    public BaseStats baseStats;
    public TMP_Text baseHealthText;
    


    void Update()
    {
        baseHealthText.text = "Base HP: " + baseStats.baseHealth;
    }
}
