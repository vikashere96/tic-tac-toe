using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if DOTWEEN_ENABLED
using DG.Tweening;
#endif
using System.Collections;

public class SceneTransition : MonoBehaviour
{
    public static SceneTransition Instance;
    
    [Header("Transition Settings")]
    public Image fadeImage;
    public float fadeDuration = 0.5f;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            if (fadeImage != null)
            {
                fadeImage.gameObject.SetActive(true);
                fadeImage.color = new Color(0, 0, 0, 1);
#if DOTWEEN_ENABLED
                fadeImage.DOFade(0, fadeDuration);
#else
                StartCoroutine(FadeOut());
#endif
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    public void LoadScene(string sceneName)
    {
        StartCoroutine(LoadSceneCoroutine(sceneName));
    }
    
    public void LoadScene(int sceneIndex)
    {
        StartCoroutine(LoadSceneCoroutine(sceneIndex));
    }
    
    IEnumerator LoadSceneCoroutine(string sceneName)
    {
        if (fadeImage != null)
        {
#if DOTWEEN_ENABLED
            fadeImage.DOFade(1, fadeDuration);
#else
            yield return StartCoroutine(FadeIn());
#endif
            yield return new WaitForSeconds(fadeDuration);
        }
        
        SceneManager.LoadScene(sceneName);
        
        if (fadeImage != null)
        {
            yield return new WaitForSeconds(0.1f);
#if DOTWEEN_ENABLED
            fadeImage.DOFade(0, fadeDuration);
#else
            yield return StartCoroutine(FadeOut());
#endif
        }
    }
    
    IEnumerator LoadSceneCoroutine(int sceneIndex)
    {
        if (fadeImage != null)
        {
#if DOTWEEN_ENABLED
            fadeImage.DOFade(1, fadeDuration);
#else
            yield return StartCoroutine(FadeIn());
#endif
            yield return new WaitForSeconds(fadeDuration);
        }
        
        SceneManager.LoadScene(sceneIndex);
        
        if (fadeImage != null)
        {
            yield return new WaitForSeconds(0.1f);
#if DOTWEEN_ENABLED
            fadeImage.DOFade(0, fadeDuration);
#else
            yield return StartCoroutine(FadeOut());
#endif
        }
    }
    
    IEnumerator FadeIn()
    {
        float elapsed = 0;
        Color startColor = fadeImage.color;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(startColor.a, 1, elapsed / fadeDuration);
            fadeImage.color = new Color(0, 0, 0, alpha);
            yield return null;
        }
        fadeImage.color = new Color(0, 0, 0, 1);
    }
    
    IEnumerator FadeOut()
    {
        float elapsed = 0;
        Color startColor = fadeImage.color;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(startColor.a, 0, elapsed / fadeDuration);
            fadeImage.color = new Color(0, 0, 0, alpha);
            yield return null;
        }
        fadeImage.color = new Color(0, 0, 0, 0);
    }
    
    public void ReloadCurrentScene()
    {
        LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    
    public void QuitGame()
    {
        StartCoroutine(QuitGameCoroutine());
    }
    
    IEnumerator QuitGameCoroutine()
    {
        if (fadeImage != null)
        {
#if DOTWEEN_ENABLED
            fadeImage.DOFade(1, fadeDuration);
#else
            yield return StartCoroutine(FadeIn());
#endif
            yield return new WaitForSeconds(fadeDuration);
        }
        
        Application.Quit();
    }
}
