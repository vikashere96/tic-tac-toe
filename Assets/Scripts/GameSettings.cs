using UnityEngine;

public class GameSettings : MonoBehaviour
{
    public static GameSettings Instance;
    
    public enum GameMode { TwoPlayer, VsAI }
    public GameMode currentMode = GameMode.TwoPlayer;
    
    public bool soundEnabled = true;
    public bool particlesEnabled = true;
    public AIPlayer.Difficulty aiDifficulty = AIPlayer.Difficulty.Medium;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadSettings();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    public void SetGameMode(int mode)
    {
        currentMode = (GameMode)mode;
        SaveSettings();
    }
    
    public void SetAIDifficulty(int difficulty)
    {
        aiDifficulty = (AIPlayer.Difficulty)difficulty;
        SaveSettings();
    }
    
    public void ToggleSound(bool enabled)
    {
        soundEnabled = enabled;
        SaveSettings();
    }
    
    public void ToggleParticles(bool enabled)
    {
        particlesEnabled = enabled;
        SaveSettings();
    }
    
    void SaveSettings()
    {
        PlayerPrefs.SetInt("GameMode", (int)currentMode);
        PlayerPrefs.SetInt("AIDifficulty", (int)aiDifficulty);
        PlayerPrefs.SetInt("SoundEnabled", soundEnabled ? 1 : 0);
        PlayerPrefs.SetInt("ParticlesEnabled", particlesEnabled ? 1 : 0);
        PlayerPrefs.Save();
    }
    
    void LoadSettings()
    {
        currentMode = (GameMode)PlayerPrefs.GetInt("GameMode", 0);
        aiDifficulty = (AIPlayer.Difficulty)PlayerPrefs.GetInt("AIDifficulty", 1);
        soundEnabled = PlayerPrefs.GetInt("SoundEnabled", 1) == 1;
        particlesEnabled = PlayerPrefs.GetInt("ParticlesEnabled", 1) == 1;
    }
}
