using UnityEngine;
using UnityEngine.UI;

public class StartScreenUI : MonoBehaviour
{
    [SerializeField] private GameObject startPanel;
    [SerializeField] private Button startButton;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private EnemySpawner enemySpawner;

    private bool gameStarted = false;

    private void Awake()
    {
        if (startButton != null)
            startButton.onClick.AddListener(StartGame);

        if (playerController == null)
            playerController = FindFirstObjectByType<PlayerController>();

        if (enemySpawner == null)
            enemySpawner = FindFirstObjectByType<EnemySpawner>();
    }

    private void Start()
    {
        Time.timeScale = 1f;

        if (GameSessionState.SkipStartOnReload)
        {
            GameSessionState.SkipStartOnReload = false;
            StartGame();
            return;
        }

        ShowStartPanel();
    }

    private void OnDestroy()
    {
        if (startButton != null)
            startButton.onClick.RemoveListener(StartGame);
    }

    private void Update()
    {
        if (gameStarted) return;

        if (startPanel != null && startPanel.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
                StartGame();
        }
    }

    private void ShowStartPanel()
    {
        gameStarted = false;
        GameSessionState.IsGameOver = false;

        if (startPanel != null)
            startPanel.SetActive(true);

        if (playerController != null)
            playerController.enabled = false;

        if (enemySpawner != null)
            enemySpawner.StopSpawning();
    }

    public void StartGame()
    {
        if (gameStarted) return;

        gameStarted = true;
        GameSessionState.IsGameOver = false;

        if (startPanel != null)
            startPanel.SetActive(false);

        if (playerController != null)
            playerController.enabled = true;

        if (enemySpawner != null)
            enemySpawner.StartSpawning();
    }
}