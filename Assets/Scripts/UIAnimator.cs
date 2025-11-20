using UnityEngine;
#if DOTWEEN_ENABLED
using DG.Tweening;
#endif

public class UIAnimator : MonoBehaviour
{
    [Header("Animation Settings")]
    public float animationDuration = 0.5f;
#if DOTWEEN_ENABLED
    public Ease easeType = Ease.OutBack;
#endif
    
    private CanvasGroup canvasGroup;
    private RectTransform rectTransform;
    
    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
            
        rectTransform = GetComponent<RectTransform>();
    }
    
    public void AnimateIn()
    {
#if DOTWEEN_ENABLED
        // Fade in
        canvasGroup.alpha = 0;
        canvasGroup.DOFade(1, animationDuration);
        
        // Scale in
        transform.localScale = Vector3.zero;
        transform.DOScale(1f, animationDuration).SetEase(easeType);
#else
        // Fallback without DOTween
        canvasGroup.alpha = 1;
        transform.localScale = Vector3.one;
#endif
    }
    
    public void AnimateOut()
    {
#if DOTWEEN_ENABLED
        canvasGroup.DOFade(0, animationDuration);
        transform.DOScale(0f, animationDuration).SetEase(Ease.InBack);
#else
        // Fallback without DOTween
        canvasGroup.alpha = 0;
        transform.localScale = Vector3.zero;
#endif
    }
}
