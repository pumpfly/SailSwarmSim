using UnityEngine;

public class Cell
{
    // The enum is for the Dijkstra/Vector calculation inside the FlowField class, in order to distinguish if a cell has been visited by the algorithm or not
    public enum CELL_COLOR
    {
        WHITE, GREY, BLACK
    }
    public CELL_COLOR visitedStatus;
    public Cell predecessor = null;

    public Vector3 worldPos;
    public Vector3Int gridIndex;

    // cells that are on water are reachable, cells on land are not
    public bool isReachable;

    // cost and distance variables for Dijkstra path calculation
    public int distance;
    public byte cost;

    // checks if a buoy is inside a cell or not
    public bool isBuoyCell = false;

    // The Vector that determines the flow direction of a single cell
    public Vector3 flow;


    public Cell(Vector3 _worldPos, Vector3Int _gridIndex, bool _isReachable)
    {
        worldPos = _worldPos;
        gridIndex = _gridIndex;
        cost = 1;
        isReachable = _isReachable;
    }

}