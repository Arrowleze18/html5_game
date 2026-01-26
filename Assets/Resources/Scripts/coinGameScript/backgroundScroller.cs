using UnityEngine;

public class backgroundScroller : MonoBehaviour
{
    public float scrollSpeed = 2f;
    private Vector2 startPos;
    public float resetHeight = 10f;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        // 暫停 or 倒數未開始 → 完全不動
        if (GameManager.IsPaused) return;
        if (timer.Instance == null || !timer.Instance.played) return;

        transform.Translate(Vector2.down * scrollSpeed * Time.deltaTime);

        if (transform.position.y <= -resetHeight)
        {
            transform.position = startPos;
        }
    }
}
