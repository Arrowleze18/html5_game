using System.Collections;
using UnityEngine;

public class coinManager : MonoBehaviour
{
    [Header("攝影機")]
    public Camera mainCamera;

    [Header("硬幣 Prefab")]
    public GameObject coinPrefab;

    [Header("生成設定")]
    public float spawnInterval = 1f;
    public float spawnChance = 0.4f;
    [Range(0f, 1f)] public float minX = 0.1f;
    [Range(0f, 1f)] public float maxX = 0.9f;
    [Range(0f, 1f)] public float minY = 0.8f;
    [Range(0f, 1f)] public float maxY = 1.0f;

    [Header("父物件")]
    public Transform parent;
    public float depthZ = 0f;

    private bool spawning = false;

    private void Start()
    {
        if (parent == null) parent = transform;
        StartCoroutine(WaitForCountdownAndStart());
    }

    IEnumerator WaitForCountdownAndStart()
    {
        while (timer.Instance == null || !timer.Instance.countdownFinished)
            yield return null;

        spawning = true;
        InvokeRepeating(nameof(SpawnCoin), 0f, spawnInterval);
    }

    void SpawnCoin()
    {
        if (!spawning) return;
        if (GameManager.IsPaused) return;
        if (Random.value > spawnChance) return;
        if (Camera.main == null) return;

        float randomX = Random.Range(minX, maxX);
        float randomY = Random.Range(minY, maxY);

        Vector3 worldPos = Camera.main.ViewportToWorldPoint(
            new Vector3(randomX, randomY, Mathf.Abs(Camera.main.transform.position.z))
        );

        worldPos.z = depthZ;

        Instantiate(coinPrefab, worldPos, Quaternion.identity, parent);
    }

    public void StopSpawn()
    {
        spawning = false;
        CancelInvoke(nameof(SpawnCoin));
    }

    public void ResumeSpawn()
    {
        if (spawning) return;
        spawning = true;
        InvokeRepeating(nameof(SpawnCoin), 0f, spawnInterval);
    }
}
