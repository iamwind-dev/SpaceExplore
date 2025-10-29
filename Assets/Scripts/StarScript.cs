using UnityEngine;

public class StartScript : MonoBehaviour
{
    [SerializeField] private AudioClip collectSound; // âm thanh khi ăn sao
    [SerializeField] private float volume = 1f;       // Âm lượng tùy chỉnh

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ship"))
        {
            //  Cộng điểm
            FindObjectOfType<ScoreManager>().AddScore(1);

            //  Phát âm thanh ăn sao
            if (collectSound != null)
            {
                AudioSource.PlayClipAtPoint(collectSound, transform.position, volume);
            }

            //  Xóa ngôi sao
            Destroy(gameObject);
        }
    }
}
