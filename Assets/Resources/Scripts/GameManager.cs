using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    /* =========================================================
     * cardGame ─ 翻牌遊戲完整結構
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

    private void Start()
    {
        SetupCardToBePutIn();
        GenerateRandomCard();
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

        // 圖片
        GameObject graphic = Instantiate(Resources.Load<GameObject>("Prefabs/pic"));
        graphic.GetComponent<Image>().sprite =
        Resources.Load<Sprite>("Images/" + pattern);
        graphic.transform.SetParent(card.transform);
        graphic.transform.SetSiblingIndex(1); // ★ 這行是關鍵
        graphic.transform.localPosition = new Vector3(0, 0, 0.1f);

        // Button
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

        // ✅ 關卡完成判斷
        if (matchedCardCount >= positions.Length * 2)
        {
            // 🔒 防呆：避免 timeControl 炸掉
            float timeLeft = 0f;
            if (timeControl.Instance != null)
            {
                timeLeft = timeControl.Instance.currentTime;
                timeControl.Instance.StopGameTime(); // ⏸ 停止倒數
            }

            string grade = CalculateScore(timeLeft, matchedCardCount);
            var rewards = GetRewards(grade);

            // ✅ 顯示結算面板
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

    /* ---------- 結算 ---------- */

    void OnAllMatched()
    {
        float timeLeft = timeControl.Instance != null
            ? timeControl.Instance.currentTime
            : 0f;

        string grade = CalculateScore(timeLeft, matchedCardCount);
        var rewards = GetRewards(grade);

        scorePanelManager.Show(timeLeft, grade, rewards, ProceedToNextStage);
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
     * coinGame / 共用 API（給別的 Scene 用）
     * ========================================================= */

    public void ShowGameOver()
    {
        Debug.Log("Game Over (GameManager)");
    }

    public void ResetGame()
    {
        if (timeControl.Instance != null)
            timeControl.Instance.ResetTime();

        if (timer.Instance != null)
            timer.Instance.ResetAndPlay();
    }
}
