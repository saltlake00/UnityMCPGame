using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public PlayerController Player;
    public UIManager UI;

    public bool IsGameOver { get; private set; }
    public int Score { get; private set; }
    public int BestScore { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        BestScore = PlayerPrefs.GetInt("BestScore", 0);
    }

    public void AddScore(int amount)
    {
        if (IsGameOver) return;
        Score = Mathf.Max(Score, amount);
        if (Score > BestScore) BestScore = Score;
        if (UI != null) UI.UpdateScore(Score, BestScore);
    }

    public void GameOver()
    {
        if (IsGameOver) return;
        IsGameOver = true;
        if (Player != null) Player.Die();
        PlayerPrefs.SetInt("BestScore", BestScore);
        PlayerPrefs.Save();
        if (UI != null) UI.ShowGameOver(Score, BestScore);
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
