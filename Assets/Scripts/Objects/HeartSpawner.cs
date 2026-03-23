using UnityEngine;

public class HeartSpawner : MonoBehaviour
{
    [Header("Spawn")]
    [SerializeField] private GameObject heartPrefab;
    [SerializeField] private float spawnInterval = 30f;

    [Header("Arena")]
    [SerializeField] private BoxCollider2D arenaCollider;

    [Header("Offsets")]
    [SerializeField] private float topOffset = 0.3f;
    [SerializeField] private float sidePadding = 0.5f;

    private float timer;

    private void Start()
    {
        timer = spawnInterval;
    }

    private void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            SpawnHeart();
            timer = spawnInterval;
        }
    }

    private void SpawnHeart()
    {
        if (heartPrefab == null)
        {
            Debug.LogWarning("Heart Prefab не назначен!");
            return;
        }

        if (arenaCollider == null)
        {
            Debug.LogWarning("Arena Collider не назначен!");
            return;
        }

        Bounds bounds = arenaCollider.bounds;

        float minX = bounds.min.x + sidePadding;
        float maxX = bounds.max.x - sidePadding;
        float spawnY = bounds.max.y - topOffset;

        float randomX = Random.Range(minX, maxX);
        Vector3 spawnPos = new Vector3(randomX, spawnY, 0f);

        Instantiate(heartPrefab, spawnPos, Quaternion.identity);
    }
}