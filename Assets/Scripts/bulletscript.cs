using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private float distanceDestroy;
    [SerializeField] private GameObject VFX;         
    [SerializeField] private AudioClip explosionSound; 
    [SerializeField] private int scoreValue = 10;

    

    void Update()
    {
        // Đạn bay lên
        transform.Translate(Vector3.up * Time.deltaTime * speed);

        // Nếu ra khỏi màn hình hoặc quá xa thì tự hủy
        if (transform.position.y > distanceDestroy)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Meteor"))
        {
           

            AsteroidSpawner spawner = FindObjectOfType<AsteroidSpawner>();
            if (spawner != null)
            {
                spawner.OnMeteorDestroyed();
            }

            // Hiệu ứng nổ
            if (VFX != null)
            {
                var vfx = Instantiate(VFX, transform.position, Quaternion.identity);
                Destroy(vfx, 1f);
            }

            // Âm thanh nổ
            if (explosionSound != null)
            {
                AudioSource.PlayClipAtPoint(explosionSound, transform.position);
            }

            // Cộng điểm
            ScoreManager scoreManager = FindObjectOfType<ScoreManager>();
            if (scoreManager != null)
            {
                scoreManager.AddScore(scoreValue);
            }

            // Hủy thiên thạch và viên đạn
            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }
}
