using UnityEngine;
using UnityEngine.UI;

public class timeControl : MonoBehaviour
{
    public static timeControl Instance;
    public bool isPaused { get; private set; }

    [Header("Time Settings")]
    [SerializeField] private float startTime = 40f;

    // ✅ 這就是你缺的東西
    public float currentTime { get; private set; }

    [Header("UI")]
    public Text timeText;

    public bool played = false;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        ResetTime();
    }

private void Update()
{
    if (!played || isPaused) return;

    currentTime -= Time.deltaTime;

    if (currentTime <= 0f)
    {
        currentTime = 0f;
        UpdateUI();
        TimeUp();
        return;
    }

    UpdateUI();
}

    private void UpdateUI()
    {
        if (timeText != null)
            timeText.text = Mathf.CeilToInt(currentTime).ToString();
    }

    public void StartGameTime()
    {
        played = true;
    }

    public void StopGameTime()
    {
        played = false;
    }

    public void ResetTime()
    {
        currentTime = startTime;
        played = false;
        UpdateUI();
    }

    private void TimeUp()
    {
        played = false;

        if (GameManager.Instance != null)
            GameManager.Instance.ShowGameOver();
    }
}
