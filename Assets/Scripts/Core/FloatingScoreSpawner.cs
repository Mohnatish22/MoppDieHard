using UnityEngine;

public static class FloatingScoreSpawner
{
    private static FloatingScoreText prefab;

    public static void SetPrefab(FloatingScoreText scorePrefab)
    {
        prefab = scorePrefab;
    }

    public static void Spawn(int score, Vector3 worldPosition)
    {
        if (prefab == null)
            return;

        FloatingScoreText instance = Object.Instantiate(prefab, worldPosition, Quaternion.identity);
        instance.Setup(score);
    }
}