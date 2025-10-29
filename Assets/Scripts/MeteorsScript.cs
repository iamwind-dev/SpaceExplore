using UnityEngine;

public class MeteorsScript : MonoBehaviour
{

    [SerializeField] private float minRotation = -100f;
    [SerializeField] private float maxRotation = 100f;
    

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Gán tốc độ xoay ngẫu nhiên
        rb.angularVelocity = Random.Range(minRotation, maxRotation);
    }

    

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bullet"))
        {
            Destroy(gameObject);
        }
    }
}
