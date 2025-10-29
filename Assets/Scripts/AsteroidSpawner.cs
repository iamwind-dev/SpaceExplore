using UnityEngine;
using UnityEngine.SceneManagement;

public class AsteroidSpawner : MonoBehaviour
{
    [Header("Thiên thạch")]
    [SerializeField] private GameObject[] asteroidPrefabs; 
    [SerializeField] private int totalAsteroids = 20;       
    [SerializeField] private int targetAsteroids = 5;
    [SerializeField] private float spawnInterval = 2f;      
    [SerializeField] private float startSpeed = 1f;         
    [SerializeField] private float speedIncrease = 0.5f;    
    [SerializeField] private float maxSpeed = 10f;          
    [SerializeField] private float spawnOffsetY = 1f;       

    [Header("Qua màn")]
    [SerializeField] private string nextSceneName = "Level2";
    [SerializeField] private float delayBeforeNextScene = 2f; 

    private float timer;
    private float currentSpeed;
    private int spawnedCount = 0; 
    private bool levelCompleted = false;
    private int destroyedCount = 0;

    void Start()
    {
        currentSpeed = startSpeed;
    }

    void Update()
    {
        if (levelCompleted) return; // nếu đã xong thì ngưng spawn

        timer += Time.deltaTime;
        if (timer >= spawnInterval && spawnedCount < totalAsteroids)
        {
            SpawnAsteroid();
            timer = 0f;
        }

        
        if (destroyedCount >= targetAsteroids && !levelCompleted)
        {
            levelCompleted = true;
            
            Invoke(nameof(LoadNextScene), delayBeforeNextScene);
        }
    }

    void SpawnAsteroid()
    {
        // Giới hạn số lượng spawn
        if (spawnedCount >= totalAsteroids) return;

        // Biên trên camera
        Vector3 topRight = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, 0));
        Vector3 topLeft = Camera.main.ScreenToWorldPoint(new Vector3(0, Screen.height, 0));

        // Random vị trí X
        float randomX = Random.Range(topLeft.x, topRight.x);
        float spawnY = topRight.y + spawnOffsetY;
        Vector3 spawnPos = new Vector3(randomX, spawnY, 0f);

        // Chọn prefab ngẫu nhiên
        int index = Random.Range(0, asteroidPrefabs.Length);
        GameObject asteroid = Instantiate(asteroidPrefabs[index], spawnPos, Quaternion.identity);

        // Đặt tag để đếm được
        asteroid.tag = "Meteor";

        // Thêm Rigidbody2D nếu chưa có
        Rigidbody2D rb = asteroid.GetComponent<Rigidbody2D>();
        if (rb == null) rb = asteroid.AddComponent<Rigidbody2D>();

        rb.gravityScale = 0;
        rb.linearVelocity = Vector2.down * currentSpeed;

        // Tăng tốc cho viên sau
        currentSpeed = Mathf.Min(currentSpeed + speedIncrease, maxSpeed);

        spawnedCount++;
    }

    public void OnMeteorDestroyed()
    {
        destroyedCount++;

        if (destroyedCount >= targetAsteroids && !levelCompleted)
        {
            levelCompleted = true;
            Invoke(nameof(LoadNextScene), delayBeforeNextScene);
        }
    }

    void LoadNextScene()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}
