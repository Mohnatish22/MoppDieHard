using UnityEngine;

public class ScoreValue : MonoBehaviour
{
    [SerializeField] private int normalKillScore = 100;
    [SerializeField] private int reflectKillScore = 1000;
    [SerializeField] private Vector3 floatingOffset = new Vector3(0f, 0.8f, 0f);

    public int GetScore(bool fromReflectable)
    {
        return fromReflectable ? reflectKillScore : normalKillScore;
    }

    public void AwardScore(bool fromReflectable, Vector3 worldPosition)
    {
        int score = GetScore(fromReflectable);
        ScoreManager.AddScore(score);
        FloatingScoreSpawner.Spawn(score, worldPosition + floatingOffset);
    }
}