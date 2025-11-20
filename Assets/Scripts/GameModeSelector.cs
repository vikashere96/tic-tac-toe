using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
#if DOTWEEN_ENABLED
using DG.Tweening;
#endif

public class GameModeSelector : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject modeSelectionPanel;
    public Button multiplayerButton;
    public Button vsAIButton;
    public Button backButton;
    
    [Header("AI Difficulty Panel")]
    public GameObject difficultyPanel;
    public Button easyButton;
    public Button mediumButton;
    public Button hardButton;
    public Button difficultyBackButton;
    
    [Header("Settings")]
    public string gameSceneName = "GameScene";
    
    void Start()
    {
        // Setup button listeners
        if (multiplayerButton != null)
            multiplayerButton.onClick.AddListener(OnMultiplayerSelected);
        
        if (vsAIButton != null)
            vsAIButton.onClick.AddListener(OnVsAISelected);
        
        if (backButton != null)
            backButton.onClick.AddListener(OnBack);
        
        // AI Difficulty buttons
        if (easyButton != null)
            easyButton.onClick.AddListener(() => StartGameWithAI(AIPlayer.Difficulty.Easy));
        
        if (mediumButton != null)
            mediumButton.onClick.AddListener(() => StartGameWithAI(AIPlayer.Difficulty.Medium));
        
        if (hardButton != null)
            hardButton.onClick.AddListener(() => StartGameWithAI(AIPlayer.Difficulty.Hard));
        
        if (difficultyBackButton != null)
            difficultyBackButton.onClick.AddListener(OnDifficultyBack);
        
        // Hide difficulty panel initially
        if (difficultyPanel != null)
            difficultyPanel.SetActive(false);
        
        // Show mode selection panel
        if (modeSelectionPanel != null)
            modeSelectionPanel.SetActive(true);
    }
    
    void OnMultiplayerSelected()
    {
        // Set game mode to Two Player
        if (GameSettings.Instance != null)
        {
            GameSettings.Instance.currentMode = GameSettings.GameMode.TwoPlayer;
        }
        
        // Load game scene
        LoadGameScene();
    }
    
    void OnVsAISelected()
    {
        // Show difficulty selection
        if (modeSelectionPanel != null)
            AnimateOut(modeSelectionPanel);
        
        if (difficultyPanel != null)
        {
            difficultyPanel.SetActive(true);
            AnimateIn(difficultyPanel);
        }
    }
    
    void StartGameWithAI(AIPlayer.Difficulty difficulty)
    {
        // Set game mode to VS AI
        if (GameSettings.Instance != null)
        {
            GameSettings.Instance.currentMode = GameSettings.GameMode.VsAI;
            GameSettings.Instance.aiDifficulty = difficulty;
        }
        
        // Load game scene
        LoadGameScene();
    }
    
    void OnBack()
    {
        // Hide mode selection panel
        if (modeSelectionPanel != null)
            AnimateOut(modeSelectionPanel);
        
        // Notify MenuManager to show main menu
        var menuManager = FindObjectOfType<MenuManager>();
        if (menuManager != null && menuManager.mainMenu != null)
        {
            menuManager.mainMenu.SetActive(true);
            AnimateIn(menuManager.mainMenu);
        }
    }
    
    void OnDifficultyBack()
    {
        // Hide difficulty panel
        if (difficultyPanel != null)
            AnimateOut(difficultyPanel);
        
        // Show mode selection panel
        if (modeSelectionPanel != null)
        {
            modeSelectionPanel.SetActive(true);
            AnimateIn(modeSelectionPanel);
        }
    }
    
    void LoadGameScene()
    {
        // Check if scene exists
        if (Application.CanStreamedLevelBeLoaded(gameSceneName))
        {
#if DOTWEEN_ENABLED
            DOVirtual.DelayedCall(0.3f, () => {
                SceneManager.LoadScene(gameSceneName);
            });
#else
            SceneManager.LoadScene(gameSceneName);
#endif
        }
        else
        {
            Debug.LogError($"Scene '{gameSceneName}' not found! Please create the GameScene or add it to Build Settings (File > Build Settings).");
        }
    }
    
    void AnimateIn(GameObject panel)
    {
        if (panel == null) return;
        
        var animator = panel.GetComponent<UIAnimator>();
        if (animator != null)
        {
            animator.AnimateIn();
        }
        else
        {
#if DOTWEEN_ENABLED
            panel.transform.localScale = Vector3.zero;
            panel.transform.DOScale(1f, 0.3f).SetEase(Ease.OutBack);
#else
            panel.transform.localScale = Vector3.one;
#endif
        }
    }
    
    void AnimateOut(GameObject panel)
    {
        if (panel == null) return;
        
        var animator = panel.GetComponent<UIAnimator>();
        if (animator != null)
        {
            animator.AnimateOut();
#if DOTWEEN_ENABLED
            DOVirtual.DelayedCall(0.5f, () => {
                if (panel != null) panel.SetActive(false);
            });
#else
            panel.SetActive(false);
#endif
        }
        else
        {
#if DOTWEEN_ENABLED
            panel.transform.DOScale(0f, 0.3f).SetEase(Ease.InBack).OnComplete(() => {
                if (panel != null) panel.SetActive(false);
            });
#else
            panel.SetActive(false);
#endif
        }
    }
    
    public void ShowModeSelection()
    {
        if (modeSelectionPanel != null)
        {
            modeSelectionPanel.SetActive(true);
            AnimateIn(modeSelectionPanel);
        }
    }
}
