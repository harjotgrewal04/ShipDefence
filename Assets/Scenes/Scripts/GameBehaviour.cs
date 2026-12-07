using UnityEngine;
using UnityEngine.SceneManagement;

public class GameBehaviour : MonoBehaviour
{

    public BaseStats baseStats;
    public GameObject gameOverPanel;

    

    private bool isGameOver = false;
    private bool isPaused;

    private float waveTimer;
    private float timeBetweenWaves = 30f;
    public int currentWave = 0;

    public int money = 500;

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
        if (!isGameOver && baseStats.currentBaseHealth <= 0f)
        {
            isGameOver = true;
            gameOverPanel.SetActive(true);
            Time.timeScale = 0f;
        }

        waveTimer -= Time.deltaTime;

        if (waveTimer <= 0f)
        {
            StartNewWave();
            waveTimer = timeBetweenWaves;
        }

    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void PauseGame()
    {
        if (isGameOver || isPaused) return;

        isPaused = true;
        Time.timeScale = 0f;
    }
    public void UnPauseGame()
    {
        if (isGameOver ||  !isPaused) return;
        isPaused = false;
        Time.timeScale = 1f;
    }

    void StartNewWave()
    {
        currentWave++;
        money += 500;

    }
}
