using System.Collections;
using UnityEngine;

public class AmbientShipSpawner : MonoBehaviour
{
    [SerializeField] private GameObject shipPrefab;
    [SerializeField] private float spawnX = -12f;
    [SerializeField] private float minY = 1.5f;
    [SerializeField] private float maxY = 3.5f;
    [SerializeField] private float minSpeed = 2f;
    [SerializeField] private float maxSpeed = 4f;
    [SerializeField] private float destroyX = 12f;
    [SerializeField] private float minDelay = 3f;
    [SerializeField] private float maxDelay = 6f;

    private Coroutine spawnRoutine;
    private bool isSpawning;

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
        isSpawning = false;
    }

    public void StartSpawning()
    {
        if (isSpawning)
            return;

        if (!GameSessionState.IsSessionActive || GameSessionState.IsGameOver)
            return;

        if (shipPrefab == null)
            return;

        enabled = true;

        isSpawning = true;
        spawnRoutine = StartCoroutine(SpawnRoutine());
    }

    public void StopSpawning()
    {
        isSpawning = false;

        StopAllCoroutines();

        spawnRoutine = null;

        enabled = false;
    }

    private IEnumerator SpawnRoutine()
    {
        while (isSpawning)
        {
            if (!GameSessionState.IsSessionActive || GameSessionState.IsGameOver)
            {
                StopSpawning();
                yield break;
            }

            float delay = Random.Range(minDelay, maxDelay);
            yield return new WaitForSeconds(delay);

            if (!isSpawning || !GameSessionState.IsSessionActive || GameSessionState.IsGameOver)
            {
                StopSpawning();
                yield break;
            }

            SpawnShip();
        }
    }

    private void SpawnShip()
    {
        if (shipPrefab == null)
            return;

        Vector3 spawnPosition = new Vector3(spawnX, Random.Range(minY, maxY), 0f);
        GameObject ship = Instantiate(shipPrefab, spawnPosition, Quaternion.identity);

        AmbientShipFly fly = ship.GetComponent<AmbientShipFly>();
        if (fly != null)
            fly.Init(Random.Range(minSpeed, maxSpeed), destroyX);
    }
}