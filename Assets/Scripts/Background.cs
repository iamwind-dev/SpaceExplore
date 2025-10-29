using UnityEngine;

public class BackgroundAutoScroll : MonoBehaviour
{
    public float scrollSpeed = 2f;  // tốc độ chạy (đơn vị / giây)
    public float backgroundHeight = 10f; // chiều cao 1 hình nền

    public Transform topBackground;     // nền hiện tại
    public Transform bottomBackground;  // nền kế tiếp (nằm dưới)

    void Update()
    {
        // Di chuyển cả 2 nền xuống liên tục
        topBackground.Translate(Vector2.down * scrollSpeed * Time.deltaTime);
        bottomBackground.Translate(Vector2.down * scrollSpeed * Time.deltaTime);

        // Khi 1 nền ra khỏi màn hình -> đưa nó lên trên
        if (topBackground.position.y <= -backgroundHeight)
        {
            topBackground.position = bottomBackground.position + Vector3.up * backgroundHeight;
            SwapBackgrounds();
        }

        if (bottomBackground.position.y <= -backgroundHeight)
        {
            bottomBackground.position = topBackground.position + Vector3.up * backgroundHeight;
            SwapBackgrounds();
        }
    }

    void SwapBackgrounds()
    {
        // hoán đổi thứ tự để giữ cho vòng lặp đúng
        Transform temp = topBackground;
        topBackground = bottomBackground;
        bottomBackground = temp;
    }
}
