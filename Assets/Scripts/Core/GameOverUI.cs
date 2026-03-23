using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Button restartButton;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private EnemySpawner enemySpawner;

    private bool isShown = false;

    private void Awake()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (playerController == null)
            playerController = FindFirstObjectByType<PlayerController>();

        if (enemySpawner == null)
            enemySpawner = FindFirstObjectByType<EnemySpawner>();
    }

    private void OnEnable()
    {
        PlayerHealth.OnPlayerDied += Show;

        if (restartButton != null)
            restartButton.onClick.AddListener(RestartGame);
    }

    private void OnDisable()
    {
        PlayerHealth.OnPlayerDied -= Show;

        if (restartButton != null)
            restartButton.onClick.RemoveListener(RestartGame);
    }

    private void Update()
    {
        if (!isShown) return;

        if (Input.GetKeyDown(KeyCode.R))
            RestartGame();
    }

    private void Show()
    {
        if (isShown) return;

        isShown = true;
        GameSessionState.IsGameOver = true;

        if (playerController != null)
            playerController.enabled = false;

        if (enemySpawner != null)
            enemySpawner.StopSpawning();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        ScoreManager.ResetScore();

        GameSessionState.SkipStartOnReload = true;
        GameSessionState.IsGameOver = false;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}