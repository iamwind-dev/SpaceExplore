using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class GameOverScoreDisplay : MonoBehaviour
{
    [SerializeField] private Sprite[] numberSprites;
    [SerializeField] private GameObject digitPrefab;
    [SerializeField] private Transform scorePanel;

    private List<GameObject> digitObjects = new List<GameObject>();

    void Start()
    {
        ShowFinalScore();
    }

    private void ShowFinalScore()
    {
        foreach (GameObject obj in digitObjects)
            Destroy(obj);
        digitObjects.Clear();

        string scoreStr = ScoreManager.FinalScore > 0 ? ScoreManager.FinalScore.ToString() : "0";

        foreach (char c in scoreStr)
        {
            int digit = c - '0';
            GameObject newDigit = Instantiate(digitPrefab, scorePanel);
            newDigit.GetComponent<Image>().sprite = numberSprites[digit];
            digitObjects.Add(newDigit);
        }
    }
}
