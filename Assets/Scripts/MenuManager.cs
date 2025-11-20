using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
#if DOTWEEN_ENABLED
using DG.Tweening;
#endif

public class MenuManager : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject mainMenu;
    public GameObject settingsPanel;
    public Button playButton;
    public Button settingsButton;
    public Button quitButton;
    public Button backButton;
    
    [Header("Title Animation")]
    public Text titleText;
    
    void Start()
    {
        if (playButton != null)
            playButton.onClick.AddListener(PlayGame);
        
        if (settingsButton != null)
            settingsButton.onClick.AddListener(OpenSettings);
        
        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);
        
        if (backButton != null)
            backButton.onClick.AddListener(CloseSettings);
        
        AnimateTitle();
        
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }
    
    void AnimateTitle()
    {
        if (titleText == null) return;
        
#if DOTWEEN_ENABLED
        titleText.transform.localScale = Vector3.zero;
        titleText.transform.DOScale(1f, 0.8f).SetEase(Ease.OutElastic);
        
        titleText.DOColor(Color.cyan, 1f).SetLoops(-1, LoopType.Yoyo);
#else
        // Fallback without DOTween
        titleText.transform.localScale = Vector3.one;
#endif
    }
    
    void PlayGame()
    {
        // Hide main menu
        if (mainMenu != null)
        {
            var animator = mainMenu.GetComponent<UIAnimator>();
            if (animator != null) 
                animator.AnimateOut();
            else
                mainMenu.SetActive(false);
        }
        
        // Show game mode selection
        var modeSelector = FindObjectOfType<GameModeSelector>();
        if (modeSelector != null)
        {
            modeSelector.ShowModeSelection();
        }
        else
        {
            // Fallback: Load game directly if no mode selector
#if DOTWEEN_ENABLED
            DOVirtual.DelayedCall(0.5f, () => SceneManager.LoadScene("GameScene"));
#else
            Invoke(nameof(LoadGameScene), 0.5f);
#endif
        }
    }
    
    void LoadGameScene()
    {
        SceneManager.LoadScene("GameScene");
    }
    
    void OpenSettings()
    {
        if (settingsPanel == null)
        {
            Debug.LogWarning("Settings Panel is not assigned in MenuManager! Please assign it in the Inspector.");
            return;
        }
        
        settingsPanel.SetActive(true);
        var animator = settingsPanel.GetComponent<UIAnimator>();
        if (animator != null) animator.AnimateIn();
    }
    
    void CloseSettings()
    {
        if (settingsPanel == null) return;
        
        var animator = settingsPanel.GetComponent<UIAnimator>();
        if (animator != null) animator.AnimateOut();
        
#if DOTWEEN_ENABLED
        DOVirtual.DelayedCall(0.5f, () => {
            if (settingsPanel != null)
                settingsPanel.SetActive(false);
        });
#else
        Invoke(nameof(DeactivateSettings), 0.5f);
#endif
    }
    
    void DeactivateSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }
    
    void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
