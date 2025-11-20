using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Auto-setup component for GridCell - automatically finds and assigns references
/// </summary>
[RequireComponent(typeof(GridCell))]
public class GridCellAutoSetup : MonoBehaviour
{
    void Awake()
    {
        GridCell cell = GetComponent<GridCell>();
        
        // Auto-assign button if not set
        if (cell.cellButton == null)
            cell.cellButton = GetComponent<Button>();
        
        // Auto-assign image if not set
        if (cell.cellImage == null)
            cell.cellImage = GetComponent<Image>();
        
        // Auto-assign text if not set (look in children)
        if (cell.cellText == null)
            cell.cellText = GetComponentInChildren<Text>();
        
        // Set index based on sibling index
        if (transform.parent != null)
        {
            cell.SetIndex(transform.GetSiblingIndex());
        }
    }
}
