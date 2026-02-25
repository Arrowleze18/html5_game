using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public static bool IsPaused = false;

    private void Awake()
{
    if (Instance != null && Instance != this)
    {
        Destroy(gameObject);
        return;
    }
    Instance = this;
}

    /* =========================================================
     * cardGame ─ 翻牌遊戲完整結構（完全保留）
     * ========================================================= */

    [Header("cardGame - UI / 系統")]
    public ScorePanelManager scorePanelManager;
    public Animator successAnim;

    [Header("卡牌生成位置")]
    public Transform[] positions;

    [Header("卡牌種類")]
    public List<CardPattern> cardToBePutIn = new List<CardPattern>();

    [Header("翻牌暫存")]
    public List<Card> cardComparison = new List<Card>();

    [Header("卡牌 Button 快取")]
    public List<Button> cardSave = new List<Button>();

    [Header("配對進度")]
    public int matchedCardCount = 0;

    [Header("獎勵系統")]
    public List<Sprite> allRewardSprites;
    public List<Sprite> playerOwnedSprites = new List<Sprite>();

    /* =========================================================
     * coinGame ─ 吃金幣遊戲完整結構（完全保留）
     * ========================================================= */

    private void Start()
    {
        // ⚠️ cardGame 才需要
        if (positions != null && positions.Length > 0)
        {
            SetupCardToBePutIn();
            GenerateRandomCard();
        }
    }

    /* ---------- 卡牌生成 ---------- */

    void SetupCardToBePutIn()
    {
        cardToBePutIn.Clear();
        Array array = Enum.GetValues(typeof(CardPattern));
        foreach (var item in array)
            cardToBePutIn.Add((CardPattern)item);
    }

    public void GenerateRandomCard()
    {
        int positionIndex = 0;

        for (int round = 0; round < 2; round++)
        {
            List<CardPattern> temp = new List<CardPattern>(cardToBePutIn);

            while (temp.Count > 0)
            {
                int r = UnityEngine.Random.Range(0, temp.Count);
                AddNewCard(temp[r], positionIndex);
                temp.RemoveAt(r);
                positionIndex++;
            }
        }
    }

    void AddNewCard(CardPattern pattern, int index)
    {
        GameObject card = Instantiate(
            Resources.Load<GameObject>("Prefabs/card"),
            GameObject.Find("instantiate").transform
        );

        card.name = "card_" + pattern;
        card.transform.position = positions[index].position;

        Card cardComp = card.GetComponent<Card>();
        cardComp.cardPattern = pattern;

        GameObject graphic = Instantiate(Resources.Load<GameObject>("Prefabs/pic"));
        graphic.GetComponent<Image>().sprite =
            Resources.Load<Sprite>("Images/" + pattern);

        graphic.transform.SetParent(card.transform);
        graphic.transform.SetSiblingIndex(1);
        graphic.transform.localPosition = new Vector3(0, 0, 0.1f);

        Button btn = card.GetComponent<Button>();
        if (btn != null)
            cardSave.Add(btn);
    }

    /* ---------- 翻牌流程 ---------- */

    public bool ReadyToCompareCard => cardComparison.Count == 2;

    public void AddCardInComparison(Card card)
    {
        if (!cardComparison.Contains(card))
            cardComparison.Add(card);
    }

    public void CompareCardInList()
    {
        if (!ReadyToCompareCard) return;

        DisableAllButtons();

        if (cardComparison[0].cardPattern == cardComparison[1].cardPattern)
        {
            foreach (var card in cardComparison)
                card.cardState = CardState.配對成功;

            matchedCardCount += 2;
            ClearCardComparison();

            // ✅ 完成條件
            if (matchedCardCount >= positions.Length)
            {
                float timeLeft = timeControl.Instance != null
                    ? timeControl.Instance.currentTime
                    : 0f;

                if (timeControl.Instance != null)
                    timeControl.Instance.StopGameTime();

                string grade = CalculateScore(timeLeft, matchedCardCount);
                var rewards = GetRewards(grade);

                scorePanelManager.Show(
                    timeLeft,
                    grade,
                    rewards,
                    ProceedToNextStage
                );
            }
        }
        else
        {
            StartCoroutine(MissMatchCard());
        }
    }

    public void cardShowGameOver()
    {
        if (scorePanelManager == null) return;

        scorePanelManager.Show(
            0f,
            "Fail",
            new List<RewardData>(),
            null
        );
    }

    IEnumerator MissMatchCard()
    {
        yield return new WaitForSeconds(1f);

        foreach (var card in cardComparison)
        {
            card.transform.eulerAngles = Vector3.zero;
            card.cardState = CardState.未翻牌;
            card.transform.GetChild(2).gameObject.SetActive(true);
        }

        ClearCardComparison();
    }

    void ClearCardComparison()
    {
        cardComparison.Clear();
        EnableAllButtons();
    }

    void DisableAllButtons()
    {
        foreach (var btn in cardSave)
            btn.interactable = false;
    }

    void EnableAllButtons()
    {
        foreach (var btn in cardSave)
            btn.interactable = true;
    }

    string CalculateScore(float timeLeft, int matchCount)
    {
        if (timeLeft > 45) return "Perfect";
        if (timeLeft > 30) return "S";
        if (timeLeft > 20) return "A";
        return "B";
    }

    List<RewardData> GetRewards(string grade)
    {
        int count = grade switch
        {
            "Perfect" => allRewardSprites.Count,
            "S" => Mathf.Min(7, allRewardSprites.Count),
            "A" => Mathf.Min(5, allRewardSprites.Count),
            _ => Mathf.Min(3, allRewardSprites.Count)
        };

        return allRewardSprites
            .OrderBy(_ => UnityEngine.Random.value)
            .Take(count)
            .Select(s => new RewardData { sprite = s, count = 1 })
            .ToList();
    }

    void ProceedToNextStage()
    {
        if (successAnim != null)
        {
            successAnim.gameObject.SetActive(true);
            successAnim.Play("successAnim");
        }
    }

    /* =========================================================
     * coinGame / 共用 API（補齊）
     * ========================================================= */

    [Header("coinGame")]
    public GameObject gameOverUI;
    public obstacleManager obstacleManagerInstance;

    public void ShowGameOver()
    {
        IsPaused = true;

        if (timeControl.Instance != null)
            timeControl.Instance.StopGameTime();

        if (obstacleManagerInstance != null)
            obstacleManagerInstance.StopSpawn();

        if (gameOverUI != null)
            gameOverUI.SetActive(true);
                IsPaused = true;
    }

    public void ResetGame()
    {
        IsPaused = false;

        if (gameOverUI != null)
            gameOverUI.SetActive(false);

        if (timeControl.Instance != null)
            timeControl.Instance.ResetTime();

        if (timer.Instance != null)
            timer.Instance.ResetAndPlay();

        if (obstacleManagerInstance != null)
            obstacleManagerInstance.StopSpawn();
    }

public void PauseGame()
{
    IsPaused = true;
    Time.timeScale = 0f;   // 真正的世界停止
}

public void ResumeGame()
{
    IsPaused = false;
    Time.timeScale = 1f;   // 世界繼續
}
public void RetryGame()
{
    Time.timeScale = 1f;
    IsPaused = false;

    Scene current = SceneManager.GetActiveScene();
    SceneManager.LoadScene(current.name);
}
public void GoHome(string homeSceneName)
{
    Time.timeScale = 1f;
    IsPaused = false;

    SceneManager.LoadScene(homeSceneName);
}
}
