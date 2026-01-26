using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class coinManager : MonoBehaviour
{
    [Header("攝影機")]
    public Camera mainCamera;

    [Header("硬幣Prefab")]
    public GameObject coinPrefab;

    [Header("硬幣生成設定")]
    public float spawnInterval = 1f;
    public float spawnChance = 0.4f;
    [Range(0f, 1f)] public float minX = 0.1f;
    [Range(0f, 1f)] public float maxX = 0.9f;
    [Range(0f, 1f)] public float minY = 0.2f;
    [Range(0f, 1f)] public float maxY = 0.8f;

    [Header("父物件設定")]
    public Transform parent;
    public float depthZ = 0f;
    

    private void Start()
    {
        if (parent == null) parent = transform;

        // 改成協程，等待倒數結束後才開始 Spawn
        StartCoroutine(WaitForCountdownAndStart());
    }
    private void Update(){
        if (GameManager.IsPaused) return;
    }

    IEnumerator WaitForCountdownAndStart()
    {
        // 等待 timer.cs 告知倒數結束
        while (timer.Instance == null || !timer.Instance.countdownFinished)
            yield return null;

        // 倒數結束 → 才開始重複生成
        InvokeRepeating(nameof(SpawnCoin), 0f, spawnInterval);
    }

    void SpawnCoin()
    {
        if (Random.value < spawnChance && Camera.main != null)
        {
            float randomX = Random.Range(minX, maxX);
            float randomY = Random.Range(minY, maxY);

            float distanceFromCamera = Mathf.Abs(Camera.main.transform.position.z - depthZ);
            Vector3 screenPoint = new Vector3(randomX, randomY, distanceFromCamera);
            Vector3 worldPos = Camera.main.ViewportToWorldPoint(screenPoint);

            worldPos.z = depthZ;

            GameObject coin = Instantiate(coinPrefab, worldPos, Quaternion.identity, parent);
            coin.name = "Coin";
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Camera cam = Camera.main;
#if UNITY_EDITOR
        if (cam == null && UnityEditor.SceneView.lastActiveSceneView != null)
            cam = UnityEditor.SceneView.lastActiveSceneView.camera;
#endif
        if (cam == null) return;

        float distanceFromCamera = Mathf.Abs(cam.transform.position.z - depthZ);
        Vector3 bottomLeft = cam.ViewportToWorldPoint(new Vector3(minX, minY, distanceFromCamera));
        Vector3 topRight = cam.ViewportToWorldPoint(new Vector3(maxX, maxY, distanceFromCamera));

        Gizmos.color = new Color(1f, 0.84f, 0f, 0.3f);
        Gizmos.DrawCube((bottomLeft + topRight) / 2f, topRight - bottomLeft);
    }
#endif
}
