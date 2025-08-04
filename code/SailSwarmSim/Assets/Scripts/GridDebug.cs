using UnityEngine;


public enum FlowFieldDisplayType { None, AllIcons, DestinationIcon, CostField, IntegrationField };

public class GridDebug : MonoBehaviour
{
    // This class draws the flow field and the grid, in order to help with debuging
    public bool displayGrid;

    public FlowFieldDisplayType curDisplayType;
    private float cellRadius;
    private FlowField curFlowField;
    
    public void SetFlowField(FlowField newFlowField)
    {
        curFlowField = newFlowField;
    }
    
    public void ClearCellDisplay()
    {
        foreach (Transform t in transform)
        {
            GameObject.Destroy(t.gameObject);
        }
    }
    
    private void OnDrawGizmos()
    {
        if (displayGrid && curFlowField != null)
        {
            cellRadius = curFlowField.cellRadius;
            //DrawGrid(Color.grey, cellRadius); // In order to display the grid, uncomment this line. 
        }
    }

    private void DrawGrid(Color drawColor, float drawCellRadius)
    {
        Gizmos.color = drawColor;
        for (int x = 0; x < curFlowField.grid.GetLength(0); x++)
        {
            for (int z = 0; z < curFlowField.grid.GetLength(1); z++)
            {
                Vector3 center = new Vector3(drawCellRadius * 2 * x + drawCellRadius, 0, drawCellRadius * 2 * z + drawCellRadius);
                Vector3 size = Vector3.one * drawCellRadius * 2;
                Gizmos.DrawWireCube(center, size);
                Vector3 flowDirection = new Vector3(curFlowField.grid[x,z].flow.x,0, curFlowField.grid[x, z].flow.z);
                Cell currCell = curFlowField.grid[x, z];
                Debug.DrawLine(center, center + flowDirection * 20, Color.blue);
            }
        }
    }
}