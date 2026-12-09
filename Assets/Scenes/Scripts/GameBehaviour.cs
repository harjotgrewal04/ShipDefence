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
    [SerializeField] private GameObject upgradePanel;
    [SerializeField] private EnemyMovementReport movementReport;
    public bool CanUpgrade => !isGameOver && !waveActive && isPaused;

    private readonly List<Enemymovement> activeEnemies = new List<Enemymovement>();
    private int enemiesLeftToSpawn;
    private float nextSpawnTime;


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

        upgradePanel.SetActive(false);

        currentWave = 0;
        StartNewWave();
    }
 
    void Update()
    {
        if (isGameOver) {
            return;
        }

        if (baseStats.currentBaseHealth <=0.0f) {
            isGameOver = true;

            if (gameOverPanel != null) {
                gameOverPanel.SetActive(true);
            }

            Time.timeScale = 0.0f;
            return;
        }

        if (!isPaused && waveActive) {
            UpdateWaves();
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
        if (isGameOver ||  !isPaused || CanUpgrade) return;
        isPaused = false;
        Time.timeScale = 1f;
    }

    private void StartNewWave() {

        currentWave++;
        movementReport.BeginWave();
        enemiesLeftToSpawn = 3 + (currentWave - 1) * 2;
        nextSpawnTime = Time.time;
        waveActive = true;
    }

    private void UpdateWaves() {

            activeEnemies.RemoveAll(enemy => enemy == null);

            if (enemiesLeftToSpawn > 0 && Time.time >= nextSpawnTime) {
                int randomIndex = Random.Range(0,spawnPoints.Length);
                Transform spawnPoint = spawnPoints[randomIndex];

                Enemymovement enemy = Instantiate(enemyPrefab,spawnPoint.position,spawnPoint.rotation);

                enemy.SetTarget(baseStats.transform);
                enemy.GetComponent<EnemyHealth>().SetWaveStrength(currentWave);
                activeEnemies.Add(enemy);
                movementReport.RegisterEnemy(enemy.transform);

                enemiesLeftToSpawn--;
                nextSpawnTime = Time.time + secondsBetweenSpawns;
            }


            if (enemiesLeftToSpawn == 0 && activeEnemies.Count == 0) {
                money += 500;
                movementReport.FinishWave(currentWave);
                waveActive = false;
                PauseGame();
                upgradePanel.SetActive(true);
            }
        }

        public void StartNextWave() {
            if (!CanUpgrade) {
                return;
            }

            upgradePanel.SetActive(false);
            StartNewWave();
            UnPauseGame();
        }

        public void CloseShop() {
            if(CanUpgrade) {
                StartNextWave();
                return;
            }

            upgradePanel.SetActive(false);
            UnPauseGame();
        }
    }

