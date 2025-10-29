using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    [SerializeField] private ScoreManager scoreManager;

    

    public void RestartGame()
    {
        // Bật lại time
        Time.timeScale = 1f;

        //  Reset lại điểm trước khi bắt đầu lại
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.ResetScore();

        SceneManager.LoadScene("Level1");
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
