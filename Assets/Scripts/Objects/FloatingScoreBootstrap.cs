using UnityEngine;

public class FloatingScoreBootstrap : MonoBehaviour
{
    [SerializeField] private FloatingScoreText floatingScorePrefab;

    private void Awake()
    {
        FloatingScoreSpawner.SetPrefab(floatingScorePrefab);
    }
}