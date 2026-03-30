using System;

public static class GameSessionState
{
    public static bool IsSessionActive { get; private set; }
    public static bool IsGameOver { get; private set; }
    public static bool SkipStartOnReload { get; set; }

    public static event Action OnMenuEntered;
    public static event Action OnSessionStarted;
    public static event Action OnGameOverEntered;

    public static void BeginSession()
    {
        IsSessionActive = true;
        IsGameOver = false;
        OnSessionStarted?.Invoke();
    }

    public static void EndSession()
    {
        IsSessionActive = false;
        IsGameOver = true;
        OnGameOverEntered?.Invoke();
    }

    public static void ResetToIdle()
    {
        IsSessionActive = false;
        IsGameOver = false;
        OnMenuEntered?.Invoke();
    }
}