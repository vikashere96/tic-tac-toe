using UnityEngine;
using UnityEngine.EventSystems;

public class MobileInputHandler : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private Vector3 touchStartPos;
    private bool isDragging = false;
    
    [Header("Swipe Settings")]
    public float swipeThreshold = 50f;
    
    public void OnPointerDown(PointerEventData eventData)
    {
        touchStartPos = eventData.position;
        isDragging = true;
    }
    
    public void OnPointerUp(PointerEventData eventData)
    {
        if (!isDragging) return;
        
        Vector3 touchEndPos = eventData.position;
        Vector3 swipeDelta = touchEndPos - touchStartPos;
        
        if (swipeDelta.magnitude > swipeThreshold)
        {
            HandleSwipe(swipeDelta.normalized);
        }
        
        isDragging = false;
    }
    
    void HandleSwipe(Vector2 direction)
    {
        // Can be used for menu navigation or special gestures
        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            if (direction.x > 0)
                OnSwipeRight();
            else
                OnSwipeLeft();
        }
        else
        {
            if (direction.y > 0)
                OnSwipeUp();
            else
                OnSwipeDown();
        }
    }
    
    void OnSwipeRight() { }
    void OnSwipeLeft() { }
    void OnSwipeUp() { }
    void OnSwipeDown() { }
}
