using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class UIToolkitGameController : MonoBehaviour
{
    [Header("UI Document")]
    public UIDocument uiDocument;
    
    [Header("Audio")]
    public AudioClip clickSound;
    public AudioClip winSound;
    public AudioClip drawSound;
    public AudioClip backgroundMusic;
    
    private VisualElement root;
    private AudioSource musicSource;
    private Label statusText;
    private Label xScoreLabel;
    private Label oScoreLabel;
    private Label drawsScoreLabel;
    private VisualElement gameOverPanel;
    private Label winnerText;
    
    private Button[] cellButtons = new Button[9];
    private Label[] cellLabels = new Label[9];
    private IVisualElementScheduledItem[] pulseAnimations = new IVisualElementScheduledItem[9];
    
    private string currentPlayer = "X";
    private bool gameActive = true;
    private string[] board = new string[9];
    private int xWins = 0;
    private int oWins = 0;
    private int draws = 0;
    
    private AudioSource audioSource;
    private AIPlayer aiPlayer;
    
    private int[,] winConditions = new int[,]
    {
        {0, 1, 2}, {3, 4, 5}, {6, 7, 8}, // Rows
        {0, 3, 6}, {1, 4, 7}, {2, 5, 8}, // Columns
        {0, 4, 8}, {2, 4, 6}             // Diagonals
    };
    
    void OnEnable()
    {
        if (uiDocument == null)
            uiDocument = GetComponent<UIDocument>();
        
        root = uiDocument.rootVisualElement;
        
        // Get UI elements
        statusText = root.Q<Label>("status-text");
        xScoreLabel = root.Q<Label>("x-score");
        oScoreLabel = root.Q<Label>("o-score");
        drawsScoreLabel = root.Q<Label>("draws-score");
        gameOverPanel = root.Q<VisualElement>("game-over-panel");
        winnerText = root.Q<Label>("winner-text");
        
        // Get cells
        for (int i = 0; i < 9; i++)
        {
            cellButtons[i] = root.Q<Button>($"cell-{i}");
            cellLabels[i] = root.Q<Label>($"cell-{i}-text");
            
            int index = i; // Capture for closure
            cellButtons[i].clicked += () => OnCellClicked(index);
        }
        
        // Setup buttons
        root.Q<Button>("back-button").clicked += OnBackClicked;
        root.Q<Button>("restart-button").clicked += OnRestartClicked;
        root.Q<Button>("menu-button").clicked += OnMenuClicked;
        
        // Setup audio
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        
        // Setup music
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.volume = 0.3f;
        if (backgroundMusic != null && PlayerPrefs.GetInt("MusicEnabled", 1) == 1)
        {
            musicSource.clip = backgroundMusic;
            musicSource.Play();
        }
        
        // Setup AI
        aiPlayer = gameObject.AddComponent<AIPlayer>();
        
        InitializeGame();
    }
    
    void InitializeGame()
    {
        for (int i = 0; i < 9; i++)
        {
            board[i] = "";
            cellLabels[i].text = "";
            cellButtons[i].RemoveFromClassList("has-value");
            cellButtons[i].RemoveFromClassList("player-x");
            cellButtons[i].RemoveFromClassList("player-o");
            cellButtons[i].RemoveFromClassList("winning");
            
            // Stop pulse animation if running
            if (pulseAnimations[i] != null)
            {
                pulseAnimations[i].Pause();
                pulseAnimations[i] = null;
            }
            
            // Reset scale and opacity
            cellButtons[i].style.scale = new Scale(Vector3.one);
            cellButtons[i].style.opacity = 1f;
            
            // Reset label classes
            cellLabels[i].RemoveFromClassList("x");
            cellLabels[i].RemoveFromClassList("o");
        }
        
        currentPlayer = "X";
        gameActive = true;
        statusText.text = "Player X's Turn";
        gameOverPanel.style.display = DisplayStyle.None;
        
        UpdateScoreDisplay();
    }
    
    void OnCellClicked(int index)
    {
        if (!gameActive || board[index] != "") return;
        
        MakeMove(index);
    }
    
    void MakeMove(int index)
    {
        board[index] = currentPlayer;
        
        // Clear any existing classes first
        cellLabels[index].RemoveFromClassList("x");
        cellLabels[index].RemoveFromClassList("o");
        cellButtons[index].RemoveFromClassList("player-x");
        cellButtons[index].RemoveFromClassList("player-o");
        
        // Update UI with correct classes
        cellLabels[index].text = currentPlayer;
        cellButtons[index].AddToClassList("has-value");
        
        // Add correct player class
        if (currentPlayer == "X")
        {
            cellButtons[index].AddToClassList("player-x");
            cellLabels[index].AddToClassList("x");
        }
        else
        {
            cellButtons[index].AddToClassList("player-o");
            cellLabels[index].AddToClassList("o");
        }
        
        // Animate cell
        AnimateCell(cellButtons[index]);
        
        // Play sound
        PlaySound(clickSound);
        
        // Check win/draw
        if (CheckWinner())
        {
            if (currentPlayer == "X") xWins++;
            else oWins++;
            UpdateScoreDisplay();
            EndGame($"Player {currentPlayer} Wins!");
            PlaySound(winSound);
        }
        else if (IsBoardFull())
        {
            draws++;
            UpdateScoreDisplay();
            EndGame("It's a Draw!");
            PlaySound(drawSound);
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
                    if (move != -1 && gameActive) MakeMove(move);
                }));
            }
        }
    }
    
    void SwitchPlayer()
    {
        currentPlayer = currentPlayer == "X" ? "O" : "X";
        statusText.text = $"Player {currentPlayer}'s Turn";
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
        cellButtons[a].AddToClassList("winning");
        cellButtons[b].AddToClassList("winning");
        cellButtons[c].AddToClassList("winning");
        
        // Pulse animation
        PulseCell(cellButtons[a]);
        PulseCell(cellButtons[b]);
        PulseCell(cellButtons[c]);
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
        winnerText.text = message;
        
        // Stop all cell animations and reset to normal
        for (int i = 0; i < 9; i++)
        {
            cellButtons[i].style.scale = new Scale(Vector3.one);
        }
        
        // Show game over panel with animation
        gameOverPanel.style.display = DisplayStyle.Flex;
        AnimateGameOverPanel();
    }
    
    void UpdateScoreDisplay()
    {
        xScoreLabel.text = xWins.ToString();
        oScoreLabel.text = oWins.ToString();
        drawsScoreLabel.text = draws.ToString();
    }
    
    void OnRestartClicked()
    {
        PlaySound(clickSound);
        InitializeGame();
    }
    
    void OnMenuClicked()
    {
        PlaySound(clickSound);
        SceneManager.LoadScene("MainMenu");
    }
    
    void OnBackClicked()
    {
        PlaySound(clickSound);
        SceneManager.LoadScene("MainMenu");
    }
    
    void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip, 0.5f);
        }
    }
    
    // Animations
    void AnimateCell(Button cell)
    {
        float startTime = Time.realtimeSinceStartup;
        float duration = 0.3f;
        
        cell.schedule.Execute(() => {
            float elapsed = Time.realtimeSinceStartup - startTime;
            float progress = Mathf.Clamp01(elapsed / duration);
            
            // Bounce effect
            float scale;
            if (progress < 0.5f)
            {
                scale = Mathf.Lerp(0.5f, 1.2f, progress * 2f);
            }
            else
            {
                scale = Mathf.Lerp(1.2f, 1f, (progress - 0.5f) * 2f);
            }
            
            cell.style.scale = new Scale(new Vector3(scale, scale, 1f));
            
            if (progress >= 1f)
            {
                cell.style.scale = new Scale(Vector3.one);
            }
        }).Every(16).Until(() => Time.realtimeSinceStartup - startTime >= duration);
    }
    
    void PulseCell(Button cell)
    {
        // Find the index of this cell
        int cellIndex = System.Array.IndexOf(cellButtons, cell);
        if (cellIndex == -1) return;
        
        // Stop any existing pulse animation
        if (pulseAnimations[cellIndex] != null)
        {
            pulseAnimations[cellIndex].Pause();
        }
        
        float startTime = Time.realtimeSinceStartup;
        
        // Start new pulse animation and store reference
        pulseAnimations[cellIndex] = cell.schedule.Execute(() => {
            float elapsed = Time.realtimeSinceStartup - startTime;
            float scale = 1f + Mathf.Sin(elapsed * 3f) * 0.1f;
            cell.style.scale = new Scale(new Vector3(scale, scale, 1f));
        }).Every(16);
    }
    
    void AnimateGameOverPanel()
    {
        var content = root.Q<VisualElement>("game-over-content");
        content.style.opacity = 0;
        content.style.scale = new Scale(new Vector3(0.5f, 0.5f, 1f));
        
        float startTime = Time.realtimeSinceStartup;
        float duration = 0.4f;
        
        content.schedule.Execute(() => {
            float elapsed = Time.realtimeSinceStartup - startTime;
            float progress = Mathf.Clamp01(elapsed / duration);
            
            // Ease out back
            float c1 = 1.70158f;
            float c3 = c1 + 1f;
            float eased = 1f + c3 * Mathf.Pow(progress - 1f, 3f) + c1 * Mathf.Pow(progress - 1f, 2f);
            
            content.style.opacity = progress;
            float scale = Mathf.Lerp(0.5f, 1f, eased);
            content.style.scale = new Scale(new Vector3(scale, scale, 1f));
            
            if (progress >= 1f)
            {
                content.style.opacity = 1;
                content.style.scale = new Scale(Vector3.one);
            }
        }).Every(16).Until(() => Time.realtimeSinceStartup - startTime >= duration);
    }
}
