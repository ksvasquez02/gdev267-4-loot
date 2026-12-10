using TMPro;
using UnityEngine;

public class UITextManager : MonoBehaviour
{
    private static UITextManager S;

    [Header("Inscribed")]
    public TMP_Text gameOverText;
    public TMP_Text roundResultText;
    public TMP_Text highScoreText;

    [Header("Dynamic")]
    [SerializeField]
    private bool _resultsUIFieldsVisible = false;

    public bool ResultsUIFieldsVisible
    {
        get { return _resultsUIFieldsVisible; }
        private set
        {
            _resultsUIFieldsVisible = value;
            gameOverText.gameObject.SetActive(value);
            roundResultText.gameObject.SetActive(value);
        }
    }

    void Start()
    {
        if (S != null) Debug.LogWarning("Attempt to set Singleton again");
        S = this;

        ShowHighScore();
        ResultsUIFieldsVisible = false;
    }

    void ShowHighScore()
    {
        string str = $"High Score: {ScoreManager.HIGH_SCORE:#,##0}";
        highScoreText.text = str;
    }

    public void GameOverUI(bool won)
    {
        int score = ScoreManager.SCORE;
        string str;
        if (won)
        {
            gameOverText.text = "Round Over";
            str = $"You won this round!\nRound Score: {ScoreManager.SCORE_THIS_ROUND:#,##0}";
        }
        else
        {
            gameOverText.text = "Game Over";
            if (ScoreManager.HIGH_SCORE <= score)
            {
                str = $"You got the high score!\nHigh score: {score:#,##0}";
            }
            else
            {
                str = $"Your final score was:\n{score:#,##0}";
            }
        }

        roundResultText.text = str;
        ResultsUIFieldsVisible = true;
        ShowHighScore();
    }

    public static void GAME_OVER_UI(bool won)
    {
        S.GameOverUI(won);
    }
}
