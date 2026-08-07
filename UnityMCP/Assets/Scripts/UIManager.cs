using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Text scoreText;
    public Text bestText;
    public GameObject gameOverPanel;
    public Text finalScoreText;
    public Text finalBestText;
    public Button restartButton;

    void Start()
    {
        if (restartButton != null)
            restartButton.onClick.AddListener(() => { if (GameManager.Instance != null) GameManager.Instance.Restart(); });
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (GameManager.Instance != null) UpdateScore(GameManager.Instance.Score, GameManager.Instance.BestScore);
    }

    public void UpdateScore(int score, int best)
    {
        if (scoreText != null) scoreText.text = $"점수: {score}";
        if (bestText != null) bestText.text = $"최고: {best}";
    }

    public void ShowGameOver(int score, int best)
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        if (finalScoreText != null) finalScoreText.text = $"최종 점수: {score}";
        if (finalBestText != null) finalBestText.text = $"최고 기록: {best}";
    }
}
