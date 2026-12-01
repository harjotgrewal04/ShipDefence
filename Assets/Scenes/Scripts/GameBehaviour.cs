using UnityEngine;

public class GameBehaviour : MonoBehaviour
{

    public BaseStats baseStats;
    public GameObject gameOverPanel;

    private bool isGameOver;
       
    void Start()
    {
        Time.timeScale = 1f;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }
 
    void Update()
    {
        if (!isGameOver && baseStats.baseHealth <= 0f)
        {
            isGameOver = true;
            gameOverPanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }
}
