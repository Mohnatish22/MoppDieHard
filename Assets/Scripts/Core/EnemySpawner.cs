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

    [SerializeField] private BoxCollider2D arena;
    [SerializeField] private Transform player;

    [Header("Barrels")]
    [SerializeField] private SpawnEntry[] barrelPrefabs;
    [SerializeField] private float barrelSpawnInterval = 3.5f;
    [SerializeField] private int maxBarrelsAlive = 4;
    [SerializeField] private float topSpawnOffset = 0.8f;

    [Header("Aliens")]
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

    [Header("Reflectables")]
    [SerializeField] private bool enableReflectableSpawning = true;
    [SerializeField] private SpawnEntry[] reflectablePrefabs;
    [SerializeField] private float reflectableSpawnInterval = 12f;
    [SerializeField] private int maxReflectablesAlive = 1;
    [SerializeField] private float reflectableTopOffset = 0.35f;
    [SerializeField] private float reflectableSidePadding = 0.5f;

    [Header("Auto Components")]
    [SerializeField] private bool addFacePlayerToAliens = true;
    [SerializeField] private bool addFacePlayerToReflectables = true;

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

    private void Awake()
    {
        StopSpawning();
    }

    private void OnEnable()
    {
        if (!GameSessionState.IsSessionActive)
            StopSpawning();
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        isActive = false;
    }

    public void StartSpawning()
    {
        if (isActive)
            return;

        if (!GameSessionState.IsSessionActive || GameSessionState.IsGameOver)
            return;

        if (arena == null)
            return;

        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
        }

        enabled = true;

        aliveBarrels = 0;
        aliveAliens = 0;
        aliveReflectables = 0;

        isActive = true;
        startTime = Time.time;

        barrelLoop = StartCoroutine(BarrelSpawnLoop());
        alienLoop = StartCoroutine(AlienSpawnLoop());

        if (enableHeartSpawning && heartPrefab != null)
            heartLoop = StartCoroutine(HeartSpawnLoop());

        if (enableReflectableSpawning && reflectablePrefabs != null && reflectablePrefabs.Length > 0)
            reflectableLoop = StartCoroutine(ReflectableSpawnLoop());
    }

    public void StopSpawning()
    {
        isActive = false;

        StopAllCoroutines();

        barrelLoop = null;
        alienLoop = null;
        heartLoop = null;
        reflectableLoop = null;

        enabled = false;
    }

    private IEnumerator BarrelSpawnLoop()
    {
        while (isActive)
        {
            if (!GameSessionState.IsSessionActive || GameSessionState.IsGameOver)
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
            if (!GameSessionState.IsSessionActive || GameSessionState.IsGameOver)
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
            if (!GameSessionState.IsSessionActive || GameSessionState.IsGameOver)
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
            if (!GameSessionState.IsSessionActive || GameSessionState.IsGameOver)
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
        SpawnEntry entry = PickWeightedEntry(barrelPrefabs);
        if (entry == null)
            return;

        Bounds b = arena.bounds;

        for (int i = 0; i < maxSpawnPointAttempts; i++)
        {
            float x = Random.Range(b.min.x + spawnPadding, b.max.x - spawnPadding);
            float y = b.max.y + topSpawnOffset;
            Vector3 pos = new Vector3(x, y, 0f);

            if (player != null && Vector2.Distance(pos, player.position) < minDistanceFromPlayer)
                continue;

            GameObject obj = Instantiate(entry.prefab, pos, Quaternion.identity);

            aliveBarrels++;
            RegisterSpawnedEnemy(obj, EnemyGroup.Barrel);
            return;
        }
    }

    private void SpawnAlien()
    {
        SpawnEntry entry = PickWeightedEntry(alienPrefabs);
        if (entry == null)
            return;

        if (!TryGetAlienSideSpawnPosition(out Vector3 pos))
            return;

        GameObject obj = Instantiate(entry.prefab, pos, Quaternion.identity);

        if (addFacePlayerToAliens)
            EnsureFacePlayer(obj);

        aliveAliens++;
        RegisterSpawnedEnemy(obj, EnemyGroup.Alien);
    }

    private void SpawnHeart()
    {
        if (heartPrefab == null || arena == null)
            return;

        Bounds b = arena.bounds;
        float x = Random.Range(b.min.x + heartSidePadding, b.max.x - heartSidePadding);
        float y = b.max.y + heartTopOffset;
        Vector3 pos = new Vector3(x, y, 0f);

        Instantiate(heartPrefab, pos, Quaternion.identity);
    }

    private void SpawnReflectable()
    {
        SpawnEntry entry = PickWeightedEntry(reflectablePrefabs);
        if (entry == null || arena == null)
            return;

        Bounds b = arena.bounds;

        for (int i = 0; i < maxSpawnPointAttempts; i++)
        {
            float x = Random.Range(b.min.x + reflectableSidePadding, b.max.x - reflectableSidePadding);
            float y = b.max.y + reflectableTopOffset;
            Vector3 pos = new Vector3(x, y, 0f);

            if (player != null && Vector2.Distance(pos, player.position) < minDistanceFromPlayer)
                continue;

            GameObject obj = Instantiate(entry.prefab, pos, Quaternion.identity);

            if (addFacePlayerToReflectables)
                EnsureFacePlayer(obj);

            aliveReflectables++;
            RegisterSpawnedReflectable(obj);
            return;
        }
    }

    private bool TryGetAlienSideSpawnPosition(out Vector3 pos)
    {
        pos = Vector3.zero;

        if (arena == null)
            return false;

        Bounds b = arena.bounds;

        for (int i = 0; i < maxSpawnPointAttempts; i++)
        {
            bool spawnLeft = Random.value < 0.5f;
            float x = spawnLeft ? b.min.x + alienEdgeInset : b.max.x - alienEdgeInset;
            float y = Random.Range(b.min.y + spawnPadding, b.max.y - spawnPadding);
            Vector3 candidate = new Vector3(x, y, 0f);

            if (player != null && Vector2.Distance(candidate, player.position) < minDistanceFromPlayer)
                continue;

            pos = candidate;
            return true;
        }

        return false;
    }

    private void EnsureFacePlayer(GameObject obj)
    {
        if (obj == null || player == null)
            return;

        FacePlayer face = obj.GetComponent<FacePlayer>();
        if (face == null)
            face = obj.AddComponent<FacePlayer>();

        face.SetTarget(player);
    }

    private SpawnEntry PickWeightedEntry(SpawnEntry[] entries)
    {
        if (entries == null || entries.Length == 0)
            return null;

        float totalWeight = 0f;

        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i] != null && entries[i].prefab != null)
                totalWeight += Mathf.Max(0.01f, entries[i].weight);
        }

        if (totalWeight <= 0f)
            return null;

        float roll = Random.value * totalWeight;
        float sum = 0f;

        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i] == null || entries[i].prefab == null)
                continue;

            sum += Mathf.Max(0.01f, entries[i].weight);

            if (roll <= sum)
                return entries[i];
        }

        return entries[entries.Length - 1];
    }

    private float GetProgress01()
    {
        if (rampDuration <= 0f)
            return 1f;

        return Mathf.Clamp01((Time.time - startTime) / rampDuration);
    }

    private float GetCurrentBarrelInterval()
    {
        return Mathf.Lerp(barrelSpawnInterval, minBarrelInterval, GetProgress01());
    }

    private float GetCurrentAlienInterval()
    {
        return Mathf.Lerp(alienSpawnInterval, minAlienInterval, GetProgress01());
    }

    private void RegisterSpawnedEnemy(GameObject obj, EnemyGroup group)
    {
        if (obj == null)
            return;

        SpawnedEnemy tracker = obj.GetComponent<SpawnedEnemy>();
        if (tracker == null)
            tracker = obj.AddComponent<SpawnedEnemy>();

        tracker.Init(this, group);
    }

    private void RegisterSpawnedReflectable(GameObject obj)
    {
        if (obj == null)
            return;

        SpawnedReflectableTracker tracker = obj.GetComponent<SpawnedReflectableTracker>();
        if (tracker == null)
            tracker = obj.AddComponent<SpawnedReflectableTracker>();

        tracker.Init(this);
    }

    public void NotifyEnemyDestroyed(EnemyGroup group)
    {
        if (group == EnemyGroup.Barrel)
            aliveBarrels = Mathf.Max(0, aliveBarrels - 1);

        if (group == EnemyGroup.Alien)
            aliveAliens = Mathf.Max(0, aliveAliens - 1);
    }

    public void NotifyReflectableDestroyed()
    {
        aliveReflectables = Mathf.Max(0, aliveReflectables - 1);
    }
}