using UnityEngine;
using UnityEngine.UI;

public class timer : MonoBehaviour
{
    public static timer Instance;

    public Animator countDownAnim;
    public Text countdownText;

    public bool played { get; private set; }
    public bool countdownFinished { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    public void ResetAndPlay()
    {
        played = false;
        countdownFinished = false;

        if (countDownAnim)
        {
            countDownAnim.Rebind();
            countDownAnim.Update(0f);
            countDownAnim.Play("coverAnim", 0, 0f);
        }
    }

    // 🔔 動畫最後一幀事件
    public void OnCountdownFinish()
    {
        played = true;
        countdownFinished = true;

        if (timeControl.Instance != null)
        timeControl.Instance.StartGameTime(); // ★ 關鍵
    }
}
