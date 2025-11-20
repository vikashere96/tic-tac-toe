using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    
    [Header("Game Settings")]
    public GridCell[] cells;
    public Text statusText;
    public GameObject gameOverPanel;
    public Text winnerText;
    public Button restartButton;
    public Button backToMenuButton;
    public Text scoreText;
    
    [Header("AI")]
    public AIPlayer aiPlayer;
    
    [Header("Audio")]
    public AudioClip clickSound;
    public AudioClip winSound;
    public AudioClip drawSound;
    public AudioClip moveSound;
    
    private string currentPlayer = "X";
    private bool gameActive = true;
    private string[] board = new string[9];
    private int xWins = 0;
    private int oWins = 0;
    private int draws = 0;
    
    private int[,] winConditions = new int[,]
    {
        {0, 1, 2}, {3, 4, 5}, {6, 7, 8}, // Rows
        {0, 3, 6}, {1, 4, 7}, {2, 5, 8}, // Columns
        {0, 4, 8}, {2, 4, 6}             // Diagonals
    };
    
    void Awake()
    {
        Instance = this;
    }
    
    void Start()
    {
        InitializeGame();
        
        if (restartButton != null)
            restartButton.onClick.AddListener(RestartGame);
        
        if (backToMenuButton != null)
            backToMenuButton.onClick.AddListener(BackToMenu);
        
        UpdateScoreDisplay();
        
        if (aiPlayer == null)
            aiPlayer = gameObject.AddComponent<AIPlayer>();
        
        // Setup sound manager if not exists
        if (SoundManager.Instance == null)
        {
            var soundGO = new GameObject("SoundManager");
            var soundMgr = soundGO.AddComponent<SoundManager>();
            soundMgr.clickSound = clickSound;
            soundMgr.winSound = winSound;
            soundMgr.drawSound = drawSound;
        }
    }
    
    void InitializeGame()
    {
        for (int i = 0; i < 9; i++)
        {
            board[i] = "";
        }
        currentPlayer = "X";
        gameActive = true;
        
        if (statusText != null)
            statusText.text = "Player X's Turn";
        
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }
    
    public void CellClicked(int index)
    {
        if (!gameActive || board[index] != "") return;
        
        MakeMove(index);
    }
    
    void MakeMove(int index)
    {
        if (index < 0 || index >= board.Length) return;
        
        board[index] = currentPlayer;
        
        if (cells != null && index < cells.Length && cells[index] != null)
            cells[index].SetValue(currentPlayer);
        
        // Play move sound
        PlaySound(moveSound != null ? moveSound : clickSound);
        
        if (CheckWinner())
        {
            if (currentPlayer == "X") xWins++;
            else oWins++;
            UpdateScoreDisplay();
            EndGame(currentPlayer + " Wins!");
        }
        else if (IsBoardFull())
        {
            draws++;
            UpdateScoreDisplay();
            EndGame("It's a Draw!");
        }
        else
        {
            SwitchPlayer();
            
            // AI turn
            if (GameSettings.Instance != null && 
                GameSettings.Instance.currentMode == GameSettings.GameMode.VsAI && 
                currentPlayer == "O")
            {
                StartCoroutine(aiPlayer.MakeMove(board, (move) => {
                    if (move != -1) MakeMove(move);
                }));
            }
        }
    }
    
    void SwitchPlayer()
    {
        currentPlayer = currentPlayer == "X" ? "O" : "X";
        
        if (statusText != null)
            statusText.text = "Player " + currentPlayer + "'s Turn";
    }
    
    bool CheckWinner()
    {
        for (int i = 0; i < winConditions.GetLength(0); i++)
        {
            int a = winConditions[i, 0];
            int b = winConditions[i, 1];
            int c = winConditions[i, 2];
            
            if (board[a] != "" && board[a] == board[b] && board[b] == board[c])
            {
                HighlightWinningCells(a, b, c);
                return true;
            }
        }
        return false;
    }
    
    void HighlightWinningCells(int a, int b, int c)
    {
        if (cells != null && cells.Length > Mathf.Max(a, b, c))
        {
            if (cells[a] != null) cells[a].Highlight();
            if (cells[b] != null) cells[b].Highlight();
            if (cells[c] != null) cells[c].Highlight();
        }
    }
    
    bool IsBoardFull()
    {
        foreach (string cell in board)
        {
            if (cell == "") return false;
        }
        return true;
    }
    
    void EndGame(string message)
    {
        gameActive = false;
        
        if (winnerText != null)
            winnerText.text = message;
        
        // Play appropriate sound
        if (message.Contains("Wins"))
            PlaySound(winSound);
        else if (message.Contains("Draw"))
            PlaySound(drawSound);
            
        StartCoroutine(ShowGameOverPanel());
    }
    
    void UpdateScoreDisplay()
    {
        if (scoreText != null)
            scoreText.text = $"X: {xWins}  O: {oWins}  Draws: {draws}";
    }
    
    IEnumerator ShowGameOverPanel()
    {
        yield return new WaitForSeconds(0.5f);
        
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            var animator = gameOverPanel.GetComponent<UIAnimator>();
            if (animator != null)
                animator.AnimateIn();
        }
    }
    
    public void RestartGame()
    {
        PlaySound(clickSound);
        
        if (cells != null)
        {
            foreach (GridCell cell in cells)
            {
                if (cell != null)
                    cell.Reset();
            }
        }
        InitializeGame();
    }
    
    void BackToMenu()
    {
        PlaySound(clickSound);
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
    
    void PlaySound(AudioClip clip)
    {
        if (clip == null) return;
        
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.GetComponent<AudioSource>()?.PlayOneShot(clip);
        }
        else
        {
            // Fallback: play directly
            AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, 0.5f);
        }
    }
}
