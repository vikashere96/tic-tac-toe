using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class UIToolkitMenuController : MonoBehaviour
{
    [Header("UI Document")]
    public UIDocument uiDocument;
    
    [Header("Settings")]
    public string gameSceneName = "GameScene";
    
    private VisualElement root;
    private VisualElement mainMenuPanel;
    private VisualElement modeSelectionPanel;
    private VisualElement difficultyPanel;
    private VisualElement settingsPanel;
    
    void OnEnable()
    {
        if (uiDocument == null)
            uiDocument = GetComponent<UIDocument>();
        
        root = uiDocument.rootVisualElement;
        
        // Get panels
        mainMenuPanel = root.Q<VisualElement>("main-menu-panel");
        modeSelectionPanel = root.Q<VisualElement>("mode-selection-panel");
        difficultyPanel = root.Q<VisualElement>("difficulty-panel");
        settingsPanel = root.Q<VisualElement>("settings-panel");
        
        // Hide all panels except main menu initially
        if (modeSelectionPanel != null)
            modeSelectionPanel.style.display = DisplayStyle.None;
        if (difficultyPanel != null)
            difficultyPanel.style.display = DisplayStyle.None;
        if (settingsPanel != null)
            settingsPanel.style.display = DisplayStyle.None;
        
        // Main menu buttons
        root.Q<Button>("play-button").clicked += OnPlayClicked;
        root.Q<Button>("settings-button").clicked += OnSettingsClicked;
        root.Q<Button>("quit-button").clicked += OnQuitClicked;
        
        // Mode selection buttons
        root.Q<Button>("multiplayer-button").clicked += OnMultiplayerClicked;
        root.Q<Button>("vsai-button").clicked += OnVsAIClicked;
        root.Q<Button>("mode-back-button").clicked += OnModeBackClicked;
        
        // Difficulty buttons
        root.Q<Button>("easy-button").clicked += () => OnDifficultySelected(AIPlayer.Difficulty.Easy);
        root.Q<Button>("medium-button").clicked += () => OnDifficultySelected(AIPlayer.Difficulty.Medium);
        root.Q<Button>("hard-button").clicked += () => OnDifficultySelected(AIPlayer.Difficulty.Hard);
        root.Q<Button>("difficulty-back-button").clicked += OnDifficultyBackClicked;
        
        // Settings
        var settingsBackBtn = root.Q<Button>("settings-back-button");
        if (settingsBackBtn != null)
            settingsBackBtn.clicked += OnSettingsBackClicked;
        
        var soundToggle = root.Q<Toggle>("sound-toggle");
        if (soundToggle != null)
            soundToggle.RegisterValueChangedCallback(OnSoundToggled);
        
        var musicToggle = root.Q<Toggle>("music-toggle");
        if (musicToggle != null)
            musicToggle.RegisterValueChangedCallback(OnMusicToggled);
        
        var particlesToggle = root.Q<Toggle>("particles-toggle");
        if (particlesToggle != null)
            particlesToggle.RegisterValueChangedCallback(OnParticlesToggled);
        
        var hapticsToggle = root.Q<Toggle>("haptics-toggle");
        if (hapticsToggle != null)
            hapticsToggle.RegisterValueChangedCallback(OnHapticsToggled);
        
        // Load settings
        LoadSettings();
        
        // Ensure GameSettings exists
        if (FindObjectOfType<GameSettings>() == null)
        {
            var go = new GameObject("GameSettings");
            go.AddComponent<GameSettings>();
        }
    }
    
    void LoadSettings()
    {
        var soundToggle = root.Q<Toggle>("sound-toggle");
        if (soundToggle != null)
            soundToggle.value = PlayerPrefs.GetInt("SoundEnabled", 1) == 1;
        
        var musicToggle = root.Q<Toggle>("music-toggle");
        if (musicToggle != null)
            musicToggle.value = PlayerPrefs.GetInt("MusicEnabled", 1) == 1;
        
        var particlesToggle = root.Q<Toggle>("particles-toggle");
        if (particlesToggle != null)
            particlesToggle.value = PlayerPrefs.GetInt("ParticlesEnabled", 1) == 1;
        
        var hapticsToggle = root.Q<Toggle>("haptics-toggle");
        if (hapticsToggle != null)
            hapticsToggle.value = PlayerPrefs.GetInt("HapticsEnabled", 1) == 1;
    }
    
    void OnPlayClicked()
    {
        PlayClickSound();
        HidePanel(mainMenuPanel);
        ShowPanel(modeSelectionPanel);
    }
    
    void OnSettingsClicked()
    {
        PlayClickSound();
        HidePanel(mainMenuPanel);
        ShowPanel(settingsPanel);
    }
    
    void OnQuitClicked()
    {
        PlayClickSound();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
    
    void PlayClickSound()
    {
        // Create a temporary audio source for UI sounds
        var audioGO = new GameObject("UISound");
        var audioSource = audioGO.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.volume = 0.5f;
        
        // Try to find a click sound
        var clickClip = Resources.Load<AudioClip>("Sounds/Click");
        if (clickClip != null)
        {
            audioSource.PlayOneShot(clickClip);
            Destroy(audioGO, 1f);
        }
        else
        {
            Destroy(audioGO);
        }
    }
    
    void OnMultiplayerClicked()
    {
        PlayClickSound();
        if (GameSettings.Instance != null)
        {
            GameSettings.Instance.currentMode = GameSettings.GameMode.TwoPlayer;
        }
        LoadGame();
    }
    
    void OnVsAIClicked()
    {
        PlayClickSound();
        HidePanel(modeSelectionPanel);
        ShowPanel(difficultyPanel);
    }
    
    void OnModeBackClicked()
    {
        PlayClickSound();
        HidePanel(modeSelectionPanel);
        ShowPanel(mainMenuPanel);
    }
    
    void OnDifficultySelected(AIPlayer.Difficulty difficulty)
    {
        PlayClickSound();
        if (GameSettings.Instance != null)
        {
            GameSettings.Instance.currentMode = GameSettings.GameMode.VsAI;
            GameSettings.Instance.aiDifficulty = difficulty;
        }
        LoadGame();
    }
    
    void OnDifficultyBackClicked()
    {
        PlayClickSound();
        HidePanel(difficultyPanel);
        ShowPanel(modeSelectionPanel);
    }
    
    void OnSettingsBackClicked()
    {
        PlayClickSound();
        HidePanel(settingsPanel);
        ShowPanel(mainMenuPanel);
    }
    
    void OnSoundToggled(ChangeEvent<bool> evt)
    {
        PlayClickSound();
        PlayerPrefs.SetInt("SoundEnabled", evt.newValue ? 1 : 0);
        PlayerPrefs.Save();
        
        if (GameSettings.Instance != null)
            GameSettings.Instance.soundEnabled = evt.newValue;
        
        Debug.Log($"Sound {(evt.newValue ? "enabled" : "disabled")}");
    }
    
    void OnMusicToggled(ChangeEvent<bool> evt)
    {
        PlayClickSound();
        PlayerPrefs.SetInt("MusicEnabled", evt.newValue ? 1 : 0);
        PlayerPrefs.Save();
        
        // Control music playback
        var musicSources = FindObjectsOfType<AudioSource>();
        foreach (var source in musicSources)
        {
            if (source.loop && source.clip != null) // Background music is looping
            {
                if (evt.newValue)
                    source.Play();
                else
                    source.Pause();
            }
        }
        
        Debug.Log($"Music {(evt.newValue ? "enabled" : "disabled")}");
    }
    
    void OnParticlesToggled(ChangeEvent<bool> evt)
    {
        PlayClickSound();
        PlayerPrefs.SetInt("ParticlesEnabled", evt.newValue ? 1 : 0);
        PlayerPrefs.Save();
        
        if (GameSettings.Instance != null)
            GameSettings.Instance.particlesEnabled = evt.newValue;
        
        Debug.Log($"Particles {(evt.newValue ? "enabled" : "disabled")}");
    }
    
    void OnHapticsToggled(ChangeEvent<bool> evt)
    {
        PlayClickSound();
        PlayerPrefs.SetInt("HapticsEnabled", evt.newValue ? 1 : 0);
        PlayerPrefs.Save();
        
        Debug.Log($"Haptics {(evt.newValue ? "enabled" : "disabled")}");
    }
    
    void LoadGame()
    {
        if (Application.CanStreamedLevelBeLoaded(gameSceneName))
        {
            SceneManager.LoadScene(gameSceneName);
        }
        else
        {
            Debug.LogError($"Scene '{gameSceneName}' not found! Create it or add to Build Settings.");
        }
    }
    
    void ShowPanel(VisualElement panel)
    {
        if (panel == null) return;
        
        // Set initial state
        panel.style.display = DisplayStyle.Flex;
        panel.style.opacity = 0;
        panel.style.scale = new Scale(new Vector3(0.8f, 0.8f, 1f));
        panel.RemoveFromClassList("hidden");
        
        // Animate in
        AnimatePanel(panel, 0, 1, 0.8f, 1f, 300);
    }
    
    void HidePanel(VisualElement panel)
    {
        if (panel == null) return;
        
        // Animate out
        AnimatePanel(panel, 1, 0, 1f, 0.8f, 200, () => {
            panel.style.display = DisplayStyle.None;
            panel.AddToClassList("hidden");
        });
    }
    
    void AnimatePanel(VisualElement panel, float fromOpacity, float toOpacity, 
                      float fromScale, float toScale, long duration, System.Action onComplete = null)
    {
        float startTime = Time.realtimeSinceStartup;
        bool animationComplete = false;
        
        var animation = panel.schedule.Execute(() => {
            if (animationComplete) return;
            
            float elapsed = (Time.realtimeSinceStartup - startTime) * 1000; // Convert to ms
            float progress = Mathf.Clamp01(elapsed / duration);
            
            // Ease out back for bouncy effect (like iOS)
            float eased;
            if (toOpacity > fromOpacity) // Fade in
            {
                // Ease out back with overshoot
                float c1 = 1.70158f;
                float c3 = c1 + 1f;
                eased = 1f + c3 * Mathf.Pow(progress - 1f, 3f) + c1 * Mathf.Pow(progress - 1f, 2f);
            }
            else // Fade out
            {
                // Ease in cubic for smooth fade out
                eased = progress * progress * progress;
            }
            
            // Apply opacity
            panel.style.opacity = Mathf.Lerp(fromOpacity, toOpacity, progress);
            
            // Apply scale with easing
            float scale = Mathf.Lerp(fromScale, toScale, eased);
            panel.style.scale = new Scale(new Vector3(scale, scale, 1f));
            
            // Check if animation is complete
            if (progress >= 1f)
            {
                animationComplete = true;
                panel.style.opacity = toOpacity;
                panel.style.scale = new Scale(new Vector3(toScale, toScale, 1f));
                onComplete?.Invoke();
            }
        });
        
        animation.Every(16); // ~60 FPS
    }
}
