using System.Collections.Generic;
using System.Text;
using UnityEngine;

public static class ScoreHistory
{
    private const string CountKey = "score_history_count";
    private const string ItemKeyPrefix = "score_history_item_";
    private const int MaxItems = 5;

    public static void AddScore(int score)
    {
        List<int> scores = GetScores();
        scores.Insert(0, score);

        if (scores.Count > MaxItems)
            scores.RemoveRange(MaxItems, scores.Count - MaxItems);

        SaveScores(scores);
    }

    public static List<int> GetScores()
    {
        int count = PlayerPrefs.GetInt(CountKey, 0);
        List<int> scores = new List<int>();

        for (int i = 0; i < count; i++)
            scores.Add(PlayerPrefs.GetInt(ItemKeyPrefix + i, 0));

        return scores;
    }

    public static string GetFormattedHistory()
    {
        List<int> scores = GetScores();

        if (scores.Count == 0)
            return "Last 5 games\nNo games yet";

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("Last 5 games");

        for (int i = 0; i < scores.Count; i++)
            sb.AppendLine((i + 1) + ". " + scores[i]);

        return sb.ToString().TrimEnd();
    }

    private static void SaveScores(List<int> scores)
    {
        PlayerPrefs.SetInt(CountKey, scores.Count);

        for (int i = 0; i < scores.Count; i++)
            PlayerPrefs.SetInt(ItemKeyPrefix + i, scores[i]);

        PlayerPrefs.Save();
    }
}