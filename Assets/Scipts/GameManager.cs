using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public int startingMoves = 20;
    public int pointsPerCandy = 10;

    public TMP_Text mobileScoreText;
    public TMP_Text mobileMovesText; 

    public TMP_Text pcScoreText;
    public TMP_Text pcMovesText;

    public TMP_Text finalScoreText;
    public GameObject gameOverPanel;

    private int score;
    private int moves;

    private bool gameOver;

    void Start()
    {
        score = 0;

        moves = startingMoves;

        gameOver = false;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        UpdateUI();
    }

    public void AddScore(int candyAmount)
    {
        score +=
            candyAmount *
            pointsPerCandy;

        UpdateUI();
    }

    public void UseMove()
    {
        moves--;

        UpdateUI();
    }

    void UpdateUI()
    {
        if (mobileScoreText != null)
        {
            mobileScoreText.text =
                score.ToString();
        }

        if (mobileMovesText != null)
        {
            mobileMovesText.text =
                moves.ToString();
        }

        if (pcScoreText != null)
        {
            pcScoreText.text =
                score.ToString();
        }

        if (pcMovesText != null)
        {
            pcMovesText.text =
                moves.ToString();
        }
    }

    public void CheckGameOver()
    {
        if (moves <= 0)
        {
            gameOver = true;

            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
            }

            if (finalScoreText != null)
            {
                finalScoreText.text =
                    "FINAL SCORE\n" +
                    score;
            }
        }
    }

    public bool IsGameOver()
    {
        return gameOver;
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(
            SceneManager
                .GetActiveScene()
                .buildIndex
        );
    }

    public void GoHome()
    {
        SceneManager.LoadScene("Home");
    }
}