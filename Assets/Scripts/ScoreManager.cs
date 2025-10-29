using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private Sprite[] numberSprites;
    [SerializeField] private GameObject digitPrefab;
    [SerializeField] private Transform scorePanel;

    private int score = 0;
    private List<GameObject> digitObjects = new List<GameObject>();

    public static ScoreManager Instance;
    private static int finalScore = 0;
    public static int FinalScore => finalScore;

    private void Awake()
    {
        
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded; 
        } else
        {
            Destroy(gameObject);
            return;
        }
       
    }

    void Start()
    {
        UpdateScoreDisplay();
    }

    
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scorePanel == null)
        {
            GameObject panelObj = GameObject.FindWithTag("ScorePanel"); 
            if (panelObj != null)
            {
                scorePanel = panelObj.transform;
                UpdateScoreDisplay(); 
            }
            
        }
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreDisplay();
    }

    public int GetScore() => score;

    public void SaveFinalScore() => finalScore = score;

    public void ResetScore()
    {
        score = 0;
        UpdateScoreDisplay();
    }

    public void UpdateScoreDisplay()
    {
        if (scorePanel == null) return;

        
        foreach (GameObject obj in digitObjects)
            Destroy(obj);
        digitObjects.Clear();

        string scoreStr = score > 0 ? score.ToString() : "0";

        foreach (char c in scoreStr)
        {
            int digit = c - '0';
            GameObject newDigit = Instantiate(digitPrefab, scorePanel);
            newDigit.GetComponent<Image>().sprite = numberSprites[digit];
            digitObjects.Add(newDigit);
        }
    }
}
