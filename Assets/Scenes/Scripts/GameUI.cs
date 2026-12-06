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
        if (baseHealthText == null || baseStats == null ||
    waveNumberText == null || gameBehaviour == null || moneyValueText == null)
{
    Debug.LogError(
        $"GameUI on '{gameObject.name}' has missing references. " +
        $"Base Health Text: {baseHealthText == null}, " +
        $"Base Stats: {baseStats == null}, " +
        $"Wave Number Text: {waveNumberText == null}, " +
        $"Game Behaviour: {gameBehaviour == null}, " +
        $"Money Value Text: {moneyValueText == null}",
        this);

    enabled = false; // Stop this copy from reporting the same error every frame.
    return;
}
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
