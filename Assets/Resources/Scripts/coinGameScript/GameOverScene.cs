using UnityEngine;
using UnityEngine.UI;

public class GameOverScene : MonoBehaviour
{
    [Header("UI")]
    public Text scoreText;
    public Text coinText;

    [Header("Scene Roots")]
    public GameObject gameSceneRoot;
    public GameObject startSceneRoot;

    private void OnEnable()
    {
        UpdateResult();
    }

    void UpdateResult()
    {
        if (scoreManager.Instance == null)
        {
            scoreText.text = "0";
            coinText.text = "0";
            return;
        }

        int finalScore = scoreManager.Instance.CurrentScore;
        scoreText.text = finalScore.ToString();

        int coinValue = playerController.Instance != null
            ? playerController.Instance.baseCoinScore
            : 100;

        coinText.text = (finalScore / coinValue).ToString();
    }

    // Retry：重新開始一局（走倒數）
    public void Retry()
    {
        gameObject.SetActive(false);

        scoreManager.Instance.ResetAll();
        GameManager.Instance.ResetGame();
        playerController.Instance.ResetPlayer();

        // ⚠ GameScene 已經在，不用 SetActive
        // 倒數動畫會自動播放
    }

    // Home：回主選單
    public void Home()
    {
        gameObject.SetActive(false);

        gameSceneRoot.SetActive(false);
        startSceneRoot.SetActive(true);

        scoreManager.Instance.ResetAll();
        GameManager.Instance.ResetGame();
    }
}
