using UnityEngine;

public class SpikeSpawner : MonoBehaviour
{
    public GameObject spikePrefab;
    public Transform player;
    public float spawnInterval = 1f;
    public float spawnDistanceAbovePlayer = 10f;
    public float horizontalRange = 8f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnSpike();
        }
    }

    void SpawnSpike()
    {
        float randomX = Random.Range(-horizontalRange, horizontalRange);
        Vector3 spawnPos = new Vector3(randomX, player.position.y + spawnDistanceAbovePlayer, 0);
        Instantiate(spikePrefab, spawnPos, Quaternion.identity);
    }
}
