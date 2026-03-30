using UnityEngine;

public class SpawnedEnemy : MonoBehaviour
{
    private EnemySpawner ownerSpawner;
    private EnemySpawner.EnemyGroup group;
    private bool initialized;
    private bool notified;

    public void Init(EnemySpawner spawner, EnemySpawner.EnemyGroup enemyGroup)
    {
        ownerSpawner = spawner;
        group = enemyGroup;
        initialized = true;
        notified = false;
    }

    private void OnDestroy()
    {
        if (!initialized)
            return;

        if (notified)
            return;

        if (ownerSpawner == null)
            return;

        notified = true;
        ownerSpawner.NotifyEnemyDestroyed(group);
    }
}