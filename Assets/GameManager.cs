using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public int lives = 5;
    public int score = 0;
    public Transform ship;
    public float spawnRate = 2f;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI livesText;
    public GameObject asteroidPrefab;
    public GameObject asteroidPrefab2;
    public GameObject asteroidPrefab3;
    public GameObject gameOverText;
    public int asteroidCount = 5;

    void Start()
    {
        InvokeRepeating("SpawnRandomAsteroid", 1f, spawnRate);
        UpdateUI();
        SpawnRandomAsteroid();
    }

    void SpawnRandomAsteroid()
    {
        Vector2 spawnPos = GetRandomEdgePosition();

        int randomType = Random.Range(0, 3);

        GameObject asteroidToSpawn = null;

        if (randomType == 0)
            asteroidToSpawn = asteroidPrefab;
        else if (randomType == 1)
            asteroidToSpawn = asteroidPrefab2;
        else
            asteroidToSpawn = asteroidPrefab3;

        Instantiate(asteroidToSpawn, spawnPos, Quaternion.identity);
    }
    Vector2 GetRandomEdgePosition()
    {
        float x, y;

        if (Random.value > 0.5f)
        {
            x = Random.Range(-9f, 9f);
            y = Random.value > 0.5f ? 5f : -5f;
        }
        else
        {
            x = Random.value > 0.5f ? 9f : -9f;
            y = Random.Range(-5f, 5f);
        }

        return new Vector2(x, y);
    }
    public void AddScore(int amount)
    {
        score += amount;
        UpdateUI();
    }

    public void LoseLife()
    {
        lives--;
        UpdateUI();

        if (lives <= 0)
        {
            CancelInvoke();
            Time.timeScale = 0f;
            ShowGameOver();
            Debug.Log("Game Over");
        }
    }

    void UpdateUI()
    {
        scoreText.text = "Score: " + score;
        livesText.text = "Lives: " + lives;
    }
    void ShowGameOver()
    {
        gameOverText.SetActive(true);
    }

}