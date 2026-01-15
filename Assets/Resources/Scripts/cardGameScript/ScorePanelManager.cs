using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScorePanelManager : MonoBehaviour
{
    public static ScorePanelManager Instance;

    [Header("面板UI元件")]
    public GameObject panelRoot;
    public Text timeLeftText;
    public Text gradeText;
    public Transform rewardItemRoot;
    public GameObject rewardItemPrefab; // 最終獎勵獲得的藥草prefab
    public Button closeButton;

    private System.Action onCloseCallback;

    public void Start()
    {
        Instance = this;
    }
    public void Show(float timeLeft, string grade, List<RewardData> rewards, System.Action onClose = null)
    {
        panelRoot.SetActive(true);

        timeLeftText.text = $"{timeLeft:F1}";
        gradeText.text = $"{grade}";

        // �M���ª��D��
        foreach (Transform child in rewardItemRoot)
        {
            Destroy(child.gameObject);
        }
        // �ͦ��s���D��
        foreach (var reward in rewards)
        {
            var go = Instantiate(rewardItemPrefab, rewardItemRoot); //go是獲得的藥草prefab
            go.GetComponentInChildren<Image>().sprite = reward.sprite;
        }

        onCloseCallback = onClose;
        closeButton.onClick.RemoveAllListeners();
        closeButton.onClick.AddListener(Close);
    }

    public void Close()
    {
        panelRoot.SetActive(false);
        onCloseCallback?.Invoke();
    }
}

[System.Serializable]
public class RewardData
{
    public Sprite sprite;
    public int count;
}