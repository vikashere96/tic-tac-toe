using UnityEngine;
using UnityEngine.UI;
#if DOTWEEN_ENABLED
using DG.Tweening;
#endif

public class GridCell : MonoBehaviour
{
    [Header("References")]
    public Text cellText;
    public Image cellImage;
    public Button cellButton;
    
    [Header("Colors")]
    public Color normalColor = Color.white;
    public Color highlightColor = Color.yellow;
    public Color xColor = new Color(0.2f, 0.6f, 1f);
    public Color oColor = new Color(1f, 0.3f, 0.3f);
    
    private int cellIndex;
    
    void Start()
    {
        if (cellButton != null)
            cellButton.onClick.AddListener(OnCellClick);
        
        if (cellText != null)
            cellText.text = "";
        
        if (cellImage != null)
            cellImage.color = normalColor;
    }
    
    public void SetIndex(int index)
    {
        cellIndex = index;
    }
    
    void OnCellClick()
    {
        GameManager.Instance.CellClicked(cellIndex);
    }
    
    public void SetValue(string value)
    {
        if (cellText == null) return;
        
        cellText.text = value;
        cellText.color = value == "X" ? xColor : oColor;
        
#if DOTWEEN_ENABLED
        // Scale animation
        cellText.transform.localScale = Vector3.zero;
        cellText.transform.DOScale(1f, 0.3f).SetEase(Ease.OutBack);
        
        // Pulse effect
        cellImage.transform.DOPunchScale(Vector3.one * 0.1f, 0.3f, 5, 0.5f);
#else
        // Fallback without DOTween
        cellText.transform.localScale = Vector3.one;
#endif
    }
    
    public void Highlight()
    {
        if (cellImage == null || cellText == null) return;
        
#if DOTWEEN_ENABLED
        cellImage.DOColor(highlightColor, 0.3f);
        cellText.transform.DOPunchScale(Vector3.one * 0.2f, 0.5f, 5, 0.5f);
#else
        // Fallback without DOTween
        cellImage.color = highlightColor;
#endif
    }
    
    public void Reset()
    {
        if (cellText != null)
        {
            cellText.text = "";
            cellText.transform.localScale = Vector3.one;
        }
        
        if (cellImage != null)
            cellImage.color = normalColor;
    }
}
