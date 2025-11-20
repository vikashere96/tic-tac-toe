using UnityEngine;
using UnityEngine.UI;

public class ThemeManager : MonoBehaviour
{
    public static ThemeManager Instance;
    
    [System.Serializable]
    public class Theme
    {
        public string themeName;
        public Color backgroundColor;
        public Color gridColor;
        public Color xColor;
        public Color oColor;
        public Color buttonColor;
        public Color textColor;
    }
    
    [Header("Themes")]
    public Theme[] themes;
    public int currentThemeIndex = 0;
    
    [Header("UI References")]
    public Image backgroundImage;
    public Image[] gridImages;
    public Text[] textElements;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        LoadTheme();
        ApplyTheme();
    }
    
    public void NextTheme()
    {
        currentThemeIndex = (currentThemeIndex + 1) % themes.Length;
        SaveTheme();
        ApplyTheme();
    }
    
    public void SetTheme(int index)
    {
        if (index >= 0 && index < themes.Length)
        {
            currentThemeIndex = index;
            SaveTheme();
            ApplyTheme();
        }
    }
    
    void ApplyTheme()
    {
        if (themes.Length == 0) return;
        
        Theme theme = themes[currentThemeIndex];
        
        if (backgroundImage != null)
            backgroundImage.color = theme.backgroundColor;
            
        foreach (var img in gridImages)
        {
            if (img != null) img.color = theme.gridColor;
        }
        
        foreach (var txt in textElements)
        {
            if (txt != null) txt.color = theme.textColor;
        }
    }
    
    public Color GetXColor()
    {
        return themes[currentThemeIndex].xColor;
    }
    
    public Color GetOColor()
    {
        return themes[currentThemeIndex].oColor;
    }
    
    void SaveTheme()
    {
        PlayerPrefs.SetInt("CurrentTheme", currentThemeIndex);
        PlayerPrefs.Save();
    }
    
    void LoadTheme()
    {
        currentThemeIndex = PlayerPrefs.GetInt("CurrentTheme", 0);
    }
}
