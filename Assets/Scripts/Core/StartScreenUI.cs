using UnityEngine;
using UnityEngine.UI;

public class StartScreenUI : MonoBehaviour
{
    [SerializeField] private GameObject startPanel;
    [SerializeField] private Button startButton;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private AmbientShipSpawner ambientShipSpawner;

    private bool gameStarted;

    private void Awake()
    {
        if (startButton != null)
            startButton.onClick.AddListener(StartGame);

        if (playerController == null)
            playerController = FindFirstObjectByType<PlayerController>();

        if (enemySpawner == null)
            enemySpawner = FindFirstObjectByType<EnemySpawner>();

        if (ambientShipSpawner == null)
            ambientShipSpawner = FindFirstObjectByType<AmbientShipSpawner>();

        Time.timeScale = 1f;
        gameStarted = false;
        GameSessionState.ResetToIdle();

        if (playerController != null)
            playerController.enabled = false;

        if (enemySpawner != null)
            enemySpawner.StopSpawning();

        if (ambientShipSpawner != null)
            ambientShipSpawner.StopSpawning();

        if (startPanel != null)
            startPanel.SetActive(true);
    }

    private void Start()
    {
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
        if (gameStarted)
            return;

        if (startPanel != null && startPanel.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
                StartGame();
        }
    }

    private void ShowStartPanel()
    {
        gameStarted = false;
        Time.timeScale = 1f;
        GameSessionState.ResetToIdle();

        if (startPanel != null)
            startPanel.SetActive(true);

        if (playerController != null)
            playerController.enabled = false;

        if (enemySpawner != null)
            enemySpawner.StopSpawning();

        if (ambientShipSpawner != null)
            ambientShipSpawner.StopSpawning();
    }

    public void StartGame()
    {
        if (gameStarted)
            return;

        gameStarted = true;
        Time.timeScale = 1f;
        GameSessionState.BeginSession();

        if (startPanel != null)
            startPanel.SetActive(false);

        if (playerController != null)
            playerController.enabled = true;

        if (enemySpawner != null)
            enemySpawner.StartSpawning();

        if (ambientShipSpawner != null)
            ambientShipSpawner.StartSpawning();
    }
}