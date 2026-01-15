using UnityEngine;
using UnityEngine.UI;

public class scoreManager : MonoBehaviour
{
    public static scoreManager Instance;
    public int CurrentScore => score;

    [Header("UI")]
    public Text scoreText;
    public Text comboText;

    [Header("Combo")]
    public float comboDuration = 1.5f;

    private int score;
    private int combo;
    private float comboTimer;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        if (combo > 0)
        {
            comboTimer -= Time.deltaTime;
            if (comboTimer <= 0)
                ResetCombo();
        }
    }

    public void AddCoin()
    {
        combo++;
        comboTimer = comboDuration;

        score += playerController.Instance.baseCoinScore * combo;
        UpdateUI();
    }

    public void ResetCombo()
    {
        combo = 0;
        comboTimer = 0;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (scoreText) scoreText.text = score.ToString();
        if (comboText)
            comboText.text = combo > 1 ? $"Combo x{combo}" : "";
    }

    public void ResetAll()
    {
        score = 0;
        combo = 0;
        comboTimer = 0;
        UpdateUI();
    }
}
