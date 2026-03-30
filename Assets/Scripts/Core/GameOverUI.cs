using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Button restartButton;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private AmbientShipSpawner ambientShipSpawner;
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private TextMeshProUGUI historyScoreText;

    private bool isShown;
    private bool scoreSaved;

    private void Awake()
    {
        if (playerController == null)
            playerController = FindFirstObjectByType<PlayerController>();

        if (enemySpawner == null)
            enemySpawner = FindFirstObjectByType<EnemySpawner>();

        if (ambientShipSpawner == null)
            ambientShipSpawner = FindFirstObjectByType<AmbientShipSpawner>();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (restartButton != null)
            restartButton.onClick.AddListener(RestartGame);

        PlayerHealth.OnPlayerDied -= Show;
        PlayerHealth.OnPlayerDied += Show;

        isShown = false;
        scoreSaved = false;
    }

    private void OnDestroy()
    {
        PlayerHealth.OnPlayerDied -= Show;

        if (restartButton != null)
            restartButton.onClick.RemoveListener(RestartGame);
    }

    private void Update()
    {
        if (!isShown)
            return;

        if (Input.GetKeyDown(KeyCode.R))
            RestartGame();
    }

    private void Show()
    {
        if (isShown)
            return;

        isShown = true;
        GameSessionState.EndSession();

        if (playerController != null)
            playerController.enabled = false;

        if (enemySpawner != null)
            enemySpawner.StopSpawning();

        if (ambientShipSpawner != null)
            ambientShipSpawner.StopSpawning();

        if (!scoreSaved)
        {
            ScoreHistory.AddScore(ScoreManager.Score);
            scoreSaved = true;
        }

        if (finalScoreText != null)
            finalScoreText.text = "Score: " + ScoreManager.Score;

        if (historyScoreText != null)
            historyScoreText.text = ScoreHistory.GetFormattedHistory();

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            gameOverPanel.transform.SetAsLastSibling();
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        ScoreManager.ResetScore();
        GameSessionState.SkipStartOnReload = true;
        GameSessionState.ResetToIdle();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}