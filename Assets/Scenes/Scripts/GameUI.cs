using UnityEngine;
using TMPro;

public class GameUI : MonoBehaviour
{
    public BaseStats baseStats;
    public TMP_Text baseHealthText;
    public GameObject shopPanel;

    public GameBehaviour gameBehaviour;
    public TMP_Text waveNumberText;

    public TMP_Text moneyValueText;

    void Update()
    {
        baseHealthText.text = "Base HP: " + baseStats.currentBaseHealth + "/" + baseStats.baseHealth;
        waveNumberText.text = "Wave " + gameBehaviour.currentWave;
        moneyValueText.text = "$ " + gameBehaviour.money;
    }

    public void OpenShop()
    {
        shopPanel.SetActive(true);
    }
    public void CloseShop()
    {
        shopPanel.SetActive(false);
    }
}
