using UnityEngine;
using UnityEngine.UI;


public class ManaBarPositioner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform dashBarRect; 
    [SerializeField] private Canvas parentCanvas; 
    
    [Header("Positioning")]
    [SerializeField] private Vector2 cornerOffset = new Vector2(20f, 20f); 
    [SerializeField] private Vector2 dashBarSize = new Vector2(200f, 30f); 
    
    private void Start()
    {
        if (dashBarRect == null || parentCanvas == null)
        {
            Debug.LogError("ManaBarPositioner: Missing references. Please assign manaBarRect and parentCanvas.");
            return;
        }
        
        SetupManaBar();
    }
    
    private void SetupManaBar()
    {
        if (parentCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
        {
            Debug.LogWarning("ManaBarPositioner: Canvas should be set to Screen Space - Overlay for best results.");
        }
        
        // Set the anchor preset to bottom right
        dashBarRect.anchorMin = new Vector2(1, 0);
        dashBarRect.anchorMax = new Vector2(1, 0);
        
        // Set the pivot to bottom right
        dashBarRect.pivot = new Vector2(1, 0);
        
        // Set the position (offset from the corner)
        dashBarRect.anchoredPosition = new Vector2(-cornerOffset.x, cornerOffset.y);
        
        // Set the size
        dashBarRect.sizeDelta = dashBarSize;
    }
}