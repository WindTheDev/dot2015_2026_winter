
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Rules")]
    [SerializeField] private int startLives = 3;
    [SerializeField] private float timeLimit = 120f;

    [Header("Player")]
    [SerializeField] private Rigidbody2D player;
    [SerializeField] private Transform spawnPoint;

    [Header("End screens (Part 10)")]
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;

    // Other scripts can read these, but only the GameManager changes them.
    public int Coins { get; private set; }
    public int Lives { get; private set; }
    public float TimeLeft { get; private set; }
    public bool IsGameOver { get; private set; }

    private void Awake()
    {
        // Make sure there is only one GameManager.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        Lives = startLives;
        TimeLeft = timeLimit;
        Time.timeScale = 1f; // Un-freeze, in case the last game ended frozen.
    }

    private void Start()
    {
        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
    }

    private void Update()
    {
        if (IsGameOver) return;

        // Count the time down. Running out of time loses the game.
        TimeLeft -= Time.deltaTime;
        if (TimeLeft <= 0f)
        {
            TimeLeft = 0f;
            EndGame(false);
        }
    }

    public void AddCoins(int amount)
    {
        if (IsGameOver) return;
        Coins += amount;
    }

    // Called by enemies and the kill zone.
    public void PlayerHit()
    {
        if (IsGameOver) return;

        Lives--;
        if (Lives <= 0)
        {
            EndGame(false);
        }
        else
        {
            // Back to the start, standing still.
            player.position = spawnPoint.position;
            player.linearVelocity = Vector2.zero;
        }
    }

    // Called by the goal flag.
    public void Win()
    {
        if (IsGameOver) return;
        EndGame(true);
    }

    private void EndGame(bool won)
    {
        IsGameOver = true;
        Debug.Log(won ? "You win!" : "Game over");

        GameObject panel = won ? winPanel : losePanel;
        if (panel != null) panel.SetActive(true);

        Time.timeScale = 0f; // Freeze the game.
    }

    // Called by the Play again buttons (Part 10).
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
