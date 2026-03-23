using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [System.Serializable]
    public class SpawnEntry
    {
        public GameObject prefab;
        [Min(0.01f)] public float weight = 1f;
    }

    public enum EnemyGroup
    {
        Barrel,
        Alien
    }

    [Header("References")]
    [SerializeField] private BoxCollider2D arena;
    [SerializeField] private Transform player;

    [Header("Barrels (spawn from top)")]
    [SerializeField] private SpawnEntry[] barrelPrefabs;
    [SerializeField] private float barrelSpawnInterval = 3.5f;
    [SerializeField] private int maxBarrelsAlive = 4;
    [SerializeField] private float topSpawnOffset = 0.8f;
    [SerializeField] private Vector3 barrelFixedScale = new Vector3(0.35f, 0.35f, 1f);

    [Header("Aliens (spawn on side edges)")]
    [SerializeField] private SpawnEntry[] alienPrefabs;
    [SerializeField] private float alienSpawnInterval = 4.5f;
    [SerializeField] private int maxAliensAlive = 3;
    [SerializeField] private float alienEdgeInset = 0.6f;

    [Header("Hearts")]
    [SerializeField] private bool enableHeartSpawning = true;
    [SerializeField] private GameObject heartPrefab;
    [SerializeField] private float heartSpawnInterval = 30f;
    [SerializeField] private float heartTopOffset = 0.3f;
    [SerializeField] private float heartSidePadding = 0.5f;

    [Header("Reflectable Items")]
    [SerializeField] private bool enableReflectableSpawning = true;
    [SerializeField] private GameObject reflectablePrefab;
    [SerializeField] private float reflectableSpawnInterval = 12f;
    [SerializeField] private int maxReflectablesAlive = 1;
    [SerializeField] private float reflectableTopOffset = 0.35f;
    [SerializeField] private float reflectableSidePadding = 0.5f;

    [Header("Difficulty")]
    [SerializeField] private float minBarrelInterval = 1.4f;
    [SerializeField] private float minAlienInterval = 1.8f;
    [SerializeField] private float rampDuration = 90f;
    [SerializeField] private int extraBarrelsOverTime = 3;
    [SerializeField] private int extraAliensOverTime = 2;

    [Header("Spawn Rules")]
    [SerializeField] private float spawnPadding = 0.6f;
    [SerializeField] private float minDistanceFromPlayer = 2.2f;
    [SerializeField] private int maxSpawnPointAttempts = 20;

    private bool isActive;
    private float startTime;

    private int aliveBarrels;
    private int aliveAliens;
    private int aliveReflectables;

    private Coroutine barrelLoop;
    private Coroutine alienLoop;
    private Coroutine heartLoop;
    private Coroutine reflectableLoop;

    public void StartSpawning()
    {
        if (GameSessionState.IsGameOver) return;
        if (isActive) return;

        if (arena == null)
        {
            Debug.LogError("EnemySpawner: arena is not assigned.");
            return;
        }

        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
        }

        aliveBarrels = 0;
        aliveAliens = 0;
        aliveReflectables = 0;

        isActive = true;
        startTime = Time.time;

        barrelLoop = StartCoroutine(BarrelSpawnLoop());
        alienLoop = StartCoroutine(AlienSpawnLoop());

        if (enableHeartSpawning && heartPrefab != null)
            heartLoop = StartCoroutine(HeartSpawnLoop());

        if (enableReflectableSpawning && reflectablePrefab != null)
            reflectableLoop = StartCoroutine(ReflectableSpawnLoop());
    }

    public void StopSpawning()
    {
        isActive = false;

        if (barrelLoop != null)
        {
            StopCoroutine(barrelLoop);
            barrelLoop = null;
        }

        if (alienLoop != null)
        {
            StopCoroutine(alienLoop);
            alienLoop = null;
        }

        if (heartLoop != null)
        {
            StopCoroutine(heartLoop);
            heartLoop = null;
        }

        if (reflectableLoop != null)
        {
            StopCoroutine(reflectableLoop);
            reflectableLoop = null;
        }

        StopAllCoroutines();
    }

    private IEnumerator BarrelSpawnLoop()
    {
        while (isActive)
        {
            if (GameSessionState.IsGameOver)
            {
                StopSpawning();
                yield break;
            }

            int currentMax = maxBarrelsAlive + Mathf.RoundToInt(GetProgress01() * extraBarrelsOverTime);

            if (aliveBarrels < currentMax)
                SpawnBarrel();

            yield return new WaitForSeconds(GetCurrentBarrelInterval());
        }
    }

    private IEnumerator AlienSpawnLoop()
    {
        while (isActive)
        {
            if (GameSessionState.IsGameOver)
            {
                StopSpawning();
                yield break;
            }

            int currentMax = maxAliensAlive + Mathf.RoundToInt(GetProgress01() * extraAliensOverTime);

            if (aliveAliens < currentMax)
                SpawnAlien();

            yield return new WaitForSeconds(GetCurrentAlienInterval());
        }
    }

    private IEnumerator HeartSpawnLoop()
    {
        while (isActive)
        {
            if (GameSessionState.IsGameOver)
            {
                StopSpawning();
                yield break;
            }

            SpawnHeart();
            yield return new WaitForSeconds(heartSpawnInterval);
        }
    }

    private IEnumerator ReflectableSpawnLoop()
    {
        while (isActive)
        {
            if (GameSessionState.IsGameOver)
            {
                StopSpawning();
                yield break;
            }

            if (aliveReflectables < maxReflectablesAlive)
                SpawnReflectable();

            yield return new WaitForSeconds(reflectableSpawnInterval);
        }
    }

    private void SpawnBarrel()
    {
        if (GameSessionState.IsGameOver) return;

        GameObject prefab = PickWeightedPrefab(barrelPrefabs);
        if (prefab == null) return;

        Bounds b = arena.bounds;

        for (int i = 0; i < maxSpawnPointAttempts; i++)
        {
            float x = Random.Range(b.min.x + spawnPadding, b.max.x - spawnPadding);
            float y = b.max.y + topSpawnOffset;

            Vector3 spawnPos = new Vector3(x, y, 0f);

            if (player != null && Vector2.Distance(spawnPos, player.position) < minDistanceFromPlayer)
                continue;

            GameObject obj = Instantiate(prefab, spawnPos, Quaternion.identity);
            obj.transform.localScale = barrelFixedScale;

            aliveBarrels++;
            RegisterSpawnedEnemy(obj, EnemyGroup.Barrel);
            return;
        }
    }

    private void SpawnAlien()
    {
        if (GameSessionState.IsGameOver) return;

        GameObject prefab = PickWeightedPrefab(alienPrefabs);
        if (prefab == null) return;

        if (!TryGetAlienSideSpawnPosition(out Vector3 spawnPos))
            return;

        GameObject obj = Instantiate(prefab, spawnPos, Quaternion.identity);

        aliveAliens++;
        RegisterSpawnedEnemy(obj, EnemyGroup.Alien);
    }

    private void SpawnHeart()
    {
        if (GameSessionState.IsGameOver) return;
        if (!enableHeartSpawning) return;
        if (heartPrefab == null) return;
        if (arena == null) return;

        Bounds bounds = arena.bounds;

        float minX = bounds.min.x + heartSidePadding;
        float maxX = bounds.max.x - heartSidePadding;
        float spawnY = bounds.max.y + heartTopOffset;

        float randomX = Random.Range(minX, maxX);
        Vector3 spawnPos = new Vector3(randomX, spawnY, 0f);

        Instantiate(heartPrefab, spawnPos, Quaternion.identity);
    }

    private void SpawnReflectable()
    {
        if (GameSessionState.IsGameOver) return;
        if (!enableReflectableSpawning) return;
        if (reflectablePrefab == null) return;
        if (arena == null) return;

        Bounds bounds = arena.bounds;

        for (int i = 0; i < maxSpawnPointAttempts; i++)
        {
            float minX = bounds.min.x + reflectableSidePadding;
            float maxX = bounds.max.x - reflectableSidePadding;
            float spawnY = bounds.max.y + reflectableTopOffset;

            float randomX = Random.Range(minX, maxX);
            Vector3 spawnPos = new Vector3(randomX, spawnY, 0f);

            if (player != null && Vector2.Distance(spawnPos, player.position) < minDistanceFromPlayer)
                continue;

            GameObject obj = Instantiate(reflectablePrefab, spawnPos, Quaternion.identity);

            ReflectableItem item = obj.GetComponent<ReflectableItem>();
            if (item != null)
                item.Init(this);

            aliveReflectables++;
            return;
        }
    }

    private bool TryGetAlienSideSpawnPosition(out Vector3 result)
    {
        Bounds b = arena.bounds;

        for (int i = 0; i < maxSpawnPointAttempts; i++)
        {
            bool left = Random.value < 0.5f;

            float x = left ? b.min.x + alienEdgeInset : b.max.x - alienEdgeInset;
            float y = Random.Range(b.min.y + spawnPadding, b.max.y - spawnPadding);

            Vector3 candidate = new Vector3(x, y, 0f);

            if (player != null && Vector2.Distance(candidate, player.position) < minDistanceFromPlayer)
                continue;

            result = candidate;
            return true;
        }

        result = Vector3.zero;
        return false;
    }

    private GameObject PickWeightedPrefab(SpawnEntry[] entries)
    {
        if (entries == null || entries.Length == 0) return null;

        float totalWeight = 0f;

        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i] != null && entries[i].prefab != null)
                totalWeight += Mathf.Max(0f, entries[i].weight);
        }

        if (totalWeight <= 0f) return null;

        float roll = Random.value * totalWeight;
        float sum = 0f;

        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i] == null || entries[i].prefab == null)
                continue;

            sum += Mathf.Max(0f, entries[i].weight);

            if (roll <= sum)
                return entries[i].prefab;
        }

        return null;
    }

    private void RegisterSpawnedEnemy(GameObject obj, EnemyGroup group)
    {
        SpawnedEnemy marker = obj.GetComponent<SpawnedEnemy>();

        if (marker == null)
            marker = obj.AddComponent<SpawnedEnemy>();

        marker.Init(this, group);
    }

    public void NotifyEnemyDestroyed(EnemyGroup group)
    {
        if (group == EnemyGroup.Barrel)
            aliveBarrels = Mathf.Max(0, aliveBarrels - 1);
        else
            aliveAliens = Mathf.Max(0, aliveAliens - 1);
    }

    public void NotifyReflectableDestroyed()
    {
        aliveReflectables = Mathf.Max(0, aliveReflectables - 1);
    }

    private float GetCurrentBarrelInterval()
    {
        return Mathf.Lerp(barrelSpawnInterval, minBarrelInterval, GetProgress01());
    }

    private float GetCurrentAlienInterval()
    {
        return Mathf.Lerp(alienSpawnInterval, minAlienInterval, GetProgress01());
    }

    private float GetProgress01()
    {
        if (rampDuration <= 0f) return 1f;
        return Mathf.Clamp01((Time.time - startTime) / rampDuration);
    }
}