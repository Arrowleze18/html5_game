using UnityEngine;

public class obstacleMovement : MonoBehaviour
{
    public GameObject obstaclePrefab;
    public float spawnInterval = 1.5f;

    private void Start()
    {
        InvokeRepeating(nameof(Spawn), 1f, spawnInterval);
    }

    void Spawn()
    {
        if (!timer.Instance.played) return;

        Vector3 pos = Camera.main.ViewportToWorldPoint(
            new Vector3(Random.value, 1.1f, 0)
        );
        pos.z = 0;

        Instantiate(obstaclePrefab, pos, Quaternion.identity);
    }

    private void OnDisable()
    {
        CancelInvoke();
    }
}
