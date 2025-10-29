using UnityEngine;

public class StarSpawner : MonoBehaviour
{
    [SerializeField] private GameObject starPrefab;   // prefab ngôi sao
    [SerializeField] private float spawnInterval = 0.2f;  // thời gian giữa mỗi lần spawn
    [SerializeField] private float minSpeed = 0.5f;   // tốc độ rơi chậm nhất
    [SerializeField] private float maxSpeed = 2f;     // tốc độ rơi nhanh nhất
    [SerializeField] private float spawnOffsetY = 1f; // spawn cao hơn camera

    private float timer;
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;

            // 50% cơ hội spawn sao
            if (Random.value < 0.1f)
            {
                SpawnStar();
            }
        }
    }

    void SpawnStar()
    {
        // Lấy biên trên camera
        Vector3 topRight = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, 0));
        Vector3 topLeft = Camera.main.ScreenToWorldPoint(new Vector3(0, Screen.height, 0));

        // Random vị trí X
        float randomX = Random.Range(topLeft.x, topRight.x);
        float spawnY = topRight.y + spawnOffsetY;

        Vector3 spawnPos = new Vector3(randomX, spawnY, 0f);

        // Sinh ngôi sao
        GameObject star = Instantiate(starPrefab, spawnPos, Quaternion.identity);

        // Thêm Rigidbody2D nếu prefab chưa có
        Rigidbody2D rb = star.GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            rb = star.AddComponent<Rigidbody2D>();
        }
        rb.gravityScale = 0; // tắt gravity mặc định

        // Random tốc độ rơi
        float fallSpeed = Random.Range(minSpeed, maxSpeed);
        rb.linearVelocity = Vector2.down * fallSpeed;

        // Auto hủy sao khi rơi ra khỏi màn hình
        Destroy(star, 10f);
    }

    
}
