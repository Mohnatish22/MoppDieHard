using UnityEngine;

public class SpawnedReflectableTracker : MonoBehaviour
{
    private EnemySpawner spawner;
    private bool notified;

    public void Init(EnemySpawner owner)
    {
        spawner = owner;
    }

    private void OnDestroy()
    {
        if (notified)
            return;

        notified = true;

        if (spawner != null)
            spawner.NotifyReflectableDestroyed();
    }
}