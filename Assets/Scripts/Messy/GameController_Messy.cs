using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController_Messy : MonoBehaviour
{
    public static GameController_Messy I;

    public GameObject bulletPrefab;
    public GameObject enemyPrefab;
    public GameObject explosionPrefab;

    public Transform player;
    public Transform firePoint;

    public Transform[] spawnPoints;

    public float bulletSpeed = 25f;
    public float spawnInterval = 0.6f;

    // 0 menu, 1 playing, 2 paused, 3 gameover (magic numbers)
    public int gameState = 0;

    float spawnTimer;

    void Awake()
    {
        I = this;
    }

    void Start()
    {
        Time.timeScale = 1f;
        gameState = 1;
    }

    void Update()
    {
        // State logic is a pile of ifs
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (gameState == 2)
            {
                gameState = 1;
                Time.timeScale = 1f;
            }
            else
            {
                gameState = 2;
                Time.timeScale = 0f;
            }
        }

        if (gameState == 3)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
            return;
        }

        if (gameState != 1) return;

        // Shoot: Instantiate every click
        if (Input.GetMouseButton(0))
        {
            GameObject b = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            Rigidbody rb = b.GetComponent<Rigidbody>();
            if (rb != null) rb.velocity = firePoint.forward * bulletSpeed;
        }

        // Spawn enemies in Update
        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;
            int i = Random.Range(0, spawnPoints.Length);
            Transform p = spawnPoints[i];
            GameObject e = Instantiate(enemyPrefab, p.position, p.rotation);

            // Random scale "for variety" (breaks collisions sometimes)
            e.transform.localScale = Vector3.one * Random.Range(0.7f, 1.4f);
        }
    }

    public void GameOver()
    {
        gameState = 3;
        Time.timeScale = 0.7f; // weird slowmo
    }
}
