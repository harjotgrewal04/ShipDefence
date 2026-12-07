using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class GameBehaviour : MonoBehaviour
{



    public BaseStats baseStats;
    public GameObject gameOverPanel;

    

    private bool isGameOver = false;
    private bool isPaused;

    [SerializeField] private Enemymovement enemyPrefab;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private float secondsBetweenSpawns = 2.0f;
    [SerializeField] private float secondsBetweenWaves = 5.0f;

    private readonly List<Enemymovement> activeEnemies = new List<Enemymovement>();
    private int enemiesLeftToSpawn;
    private float nextSpawnTime;
    private float nextWaveTime;
    private bool waveActive;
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
        if (isGameOver || isPaused){
            return;
        }

        UpdateWaves();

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

    private void StartNewWave() {

        currentWave++;
        enemiesLeftToSpawn = 3 + (currentWave - 1) * 2;
        nextSpawnTime = Time.time;
        waveActive = true;
    }

    private void UpdateWaves() {

        if (!waveActive) {
            if(Time.time >= nextWaveTime){
                StartNewWave();

            }
                return;

        }
            activeEnemies.RemoveAll(enemy => enemy == null);

            if (enemiesLeftToSpawn > 0 && Time.time >= nextSpawnTime) {
                int randomIndex = Random.Range(0,spawnPoints.Length);
                Transform spawnPoint = spawnPoints[randomIndex];

                Enemymovement enemy = Instantiate(enemyPrefab,spawnPoint.position,spawnPoint.rotation);

                enemy.SetTarget(baseStats.transform);
                activeEnemies.Add(enemy);

                enemiesLeftToSpawn--;
                nextSpawnTime = Time.time + secondsBetweenSpawns;
            }


            if (enemiesLeftToSpawn == 0 && activeEnemies.Count == 0) {
                money += 500;
                waveActive = false;
                nextWaveTime = Time.time + secondsBetweenWaves;
            }
        }
    }

