using UnityEngine;
using UnityEngine.SceneManagement;

public class Spaceship : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    private Rigidbody2D rb;

    [Header("Shooting")]
    [SerializeField] private GameObject[] BulletList;
    [SerializeField] private int CurrentTierBullet;
    [SerializeField] private AudioClip shootSound;
    private AudioSource audioSource;

    [Header("Explosion")]
    [SerializeField] private GameObject explosionVFX;     // hiệu ứng nổ khi va chạm
    [SerializeField] private AudioClip explosionSound;     //  âm thanh nổ khi va chạm

    [Header("Score & Lives")]
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private int maxLives = 3;
    private int currentLives;
    [SerializeField] private UnityEngine.UI.Image[] heartImages; // mảng 3 tim

    [SerializeField] private string nextSceneName = "Gameover";
    [SerializeField] private float delayBeforeNextScene = 1f;


    private Vector2 moveInput;

    private void Start()
    {
        UpdateHeartsUI();
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        currentLives = maxLives;
        UpdateHeartsUI();

    }

    void Update()
    {
        // Di chuyển
        float moveX = Input.GetAxis("Horizontal");
        float moveY = Input.GetAxis("Vertical");
        moveInput = new Vector2(moveX, moveY).normalized;

        // Bắn
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Fire();
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = moveInput * moveSpeed;
    }

    void LateUpdate()
    {
        Vector3 topRight = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, 0f));
        Vector3 bottomLeft = Camera.main.ScreenToWorldPoint(new Vector3(0, 0, 0f));

        transform.position = new Vector3(
            Mathf.Clamp(transform.position.x, bottomLeft.x, topRight.x),
            Mathf.Clamp(transform.position.y, bottomLeft.y, topRight.y),
            transform.position.z
        );
    }

    void Fire()
    {
        Vector3 spawnPos = transform.position + Vector3.up * 1.5f;
        GameObject bullet = Instantiate(BulletList[CurrentTierBullet], spawnPos, Quaternion.identity);

        Collider2D shipCollider = GetComponent<Collider2D>();
        Collider2D bulletCollider = bullet.GetComponent<Collider2D>();
        if (shipCollider != null && bulletCollider != null)
            Physics2D.IgnoreCollision(shipCollider, bulletCollider);

        // Âm thanh bắn
        if (shootSound != null)
            audioSource.PlayOneShot(shootSound);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Meteor"))
        {
            //  Hiệu ứng nổ
            if (explosionVFX != null)
            {
                var vfx = Instantiate(explosionVFX, transform.position, Quaternion.identity);
                Destroy(vfx, 1f);
            }

            //  Âm thanh nổ
            if (explosionSound != null)
            {
                AudioSource.PlayClipAtPoint(explosionSound, transform.position);
            }

            // Trừ mạng
            currentLives--;
            UpdateHeartsUI();
            

            if (currentLives <= 0)
            {
                // Hết mạng → Game Over
                if (ScoreManager.Instance != null)
                    ScoreManager.Instance.SaveFinalScore();

                Invoke(nameof(LoadNextScene), delayBeforeNextScene);
            }
            else
            {
                // Reset vị trí giữa màn hình
                transform.position = Vector3.zero;
            }
        }
    }

    private void UpdateHeartsUI()
    {
        for (int i = 0; i < heartImages.Length; i++)
        {
            heartImages[i].enabled = i < currentLives;
        }
    }

    void LoadNextScene()
    {
        SceneManager.LoadScene(nextSceneName);
    }

}
