using System.Collections;
using UnityEngine;

public class obstacleManager : MonoBehaviour
{
    public GameObject obstaclePrefab;

    [Header("Spawn Settings (Viewport 0~1)")]
    public float spawnInterval = 1.5f;
    public float spawnChance = 0.3f;
    [Range(0f, 1f)] public float minX = 0.1f;
    [Range(0f, 1f)] public float maxX = 0.9f;
    [Range(0f, 1f)] public float minY = 0.8f;   // 建議從上方掉下來
    [Range(0f, 1f)] public float maxY = 1.0f;

    public Transform parent;
    bool spawning = false;


    private void Start()
    {
        if (parent == null) parent = transform;
        StartCoroutine(WaitForCountdownAndStart());
    }
    private void Update(){
        if (GameManager.IsPaused) return;
    }

    IEnumerator WaitForCountdownAndStart()
    {
        while (timer.Instance == null || !timer.Instance.countdownFinished)
            yield return null;

        spawning = true;
        InvokeRepeating(nameof(SpawnObstacle), 0f, spawnInterval);
    }

    void SpawnObstacle()
    {
        if (!spawning) return;
        if (GameManager.IsPaused) return;

        if (Random.value > spawnChance || Camera.main == null) return;

        float randomX = Random.Range(minX, maxX);
        float randomY = Random.Range(minY, maxY);

        Vector3 worldPos = Camera.main.ViewportToWorldPoint(
            new Vector3(randomX, randomY, 0f)
        );

        worldPos.z = 0f; //關鍵：與 Player / Wall 同一平面

        Instantiate(obstaclePrefab, worldPos, Quaternion.identity, parent);
    }

    private void OnTriggerEnter2D(Collider2D collision)
{
    if (collision.CompareTag("Wall"))
    {
        Destroy(gameObject);
    }
}

public void StopSpawn()
{
    CancelInvoke(nameof(SpawnObstacle));
}

public void ResumeSpawn()
{
    InvokeRepeating(nameof(SpawnObstacle), 0f, spawnInterval);
}


}
