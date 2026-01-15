using System.Collections;
using System.Collections.Generic;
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
    if (timer.Instance == null || !timer.Instance.played)
        return; // 動畫播完前背景不動

        transform.Translate(Vector2.down * scrollSpeed * Time.deltaTime);

        if (transform.position.y <= -resetHeight)
        {
            transform.position = startPos;
        }
    }
}

