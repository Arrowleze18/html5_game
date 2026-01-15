using UnityEngine;

public class ComboFollowPlayer : MonoBehaviour
{
    public Transform player;          // 玩家位置
    public Vector3 offset;            // UI 微調偏移
    public Canvas canvas;             // 你的 Canvas
    public Camera uiCamera;           // Canvas 的 render camera
    RectTransform rectTransform;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    void LateUpdate()
    {
        if (player == null) return;

        // 1. 玩家世界座標 → 螢幕座標
        Vector3 screenPos = uiCamera.WorldToScreenPoint(player.position + offset);

        // 2. 螢幕座標 → Canvas 座標
        Vector2 uiPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas.transform as RectTransform,
            screenPos,
            uiCamera,
            out uiPos
        );

        // 套用位置
        rectTransform.anchoredPosition = uiPos;
    }
}
