using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class FlowFieldController : MonoBehaviour
{
    private static FlowFieldController _Instance;

    public static Vector3Int gridSize = new Vector3Int(346, 0, 346);
    public static float cellRadius = 25f;

    private static Dictionary<Vector3Int, FlowField> flowFieldMap = new Dictionary<Vector3Int, FlowField>();

    public GridDebug gridDebug;

    // To define which part of the terrain is accessable for the boats or not, the colors of the heightmap are being used.
    // The heightmap was modified, so that the amount of pixels align with the amount of cells in the grid.
    public Texture2D BodenseeHeightMap;
    public double maxReachableCellValue; // if the color of a pixel, or the color of a cell, is above this value, it means the cell is on land and therefore not reachabel for the boats

    public ReferenceTree referenceTree;

    public static FlowFieldController Instance
    {
        get
        {
            if (!_Instance)
            {
                _Instance = new GameObject().AddComponent<FlowFieldController>();
                _Instance.gridDebug = GameObject.FindFirstObjectByType<GridDebug>();
                _Instance.name = _Instance.GetType().ToString();
                DontDestroyOnLoad(_Instance.gameObject);
                _Instance.BodenseeHeightMap = Resources.Load<Texture2D>("Bodensee");
                _Instance.maxReachableCellValue = 0.02;
                _Instance.referenceTree = GameObject.FindFirstObjectByType<ReferenceTree>();

            }
            if (_Instance.gridDebug == null)
            {
                Debug.LogError("Unable to fetch required gameObjects when creating FlowFieldController instance!");
                return null;
            }
            return _Instance;
        }
    }

    // Removes the given flow field from the cache.
    public void RemoveFlowField(FlowField flowField)
    {
        foreach (KeyValuePair<Vector3Int, FlowField> kvp in flowFieldMap)
        { 
            if (kvp.Value.Equals(flowField)) {
                flowFieldMap.Remove(kvp.Key);
                break;
            }
        }
    }

    public FlowField MakeFlowFieldForPosition(Vector3 goal, Boat boat)
    {
        // What this does:
        // Calculate grid cell index as Vec3Int
        // Lookup index in flowFieldMap...
        // .. if exists then return it
        // .. else create new one with that cell as the target

        Vector3Int cellIndx = WorldToCellPoint(goal);

        FlowField flowField;

        if (flowFieldMap.ContainsKey(cellIndx)) // Found an already existing flowfield, so creating a new one with the same target is not necessary
        {
            flowField = flowFieldMap[cellIndx];
            flowField.boats.Add(boat);
        }
        else if (!(BodenseeHeightMap.GetPixel(cellIndx.x, cellIndx.z).r <= maxReachableCellValue)){
            throw new InvalidOperationException("Target is not a Reachable Cell");
        }
        else
        {
            flowField = new FlowField(cellRadius, gridSize, cellIndx);
            flowFieldMap[cellIndx] = flowField;

            Transform goalArrow = referenceTree.targetArrow.transform;
            MeshRenderer targetArrowBody = goalArrow.GetComponent<MeshRenderer>();

            if (!flowField.grid[cellIndx.x, cellIndx.z].isBuoyCell)
            {
                //The arrow that marks where the current goal is, gets moved to the position of the current goal cell
                goalArrow.position = CellToWorldPoint(WorldToCellPoint(new Vector3(goal.x, 0, goal.z))); 
                goalArrow.position = new Vector3(goalArrow.position.x, 30f, goalArrow.position.z);
                targetArrowBody.enabled = true;
            }
            else 
            {
                targetArrowBody.enabled = false; //The arrow should not appear, when the current goal is a buoy
            }
            flowField.boats.Add(boat);
        }

        gridDebug.SetFlowField(flowField);
        return flowField;
    }

    //Converts world coordinates into the coordinates of a cell, in which the given world coordinates are inside of, based on the grid
    public static Vector3Int WorldToCellPoint(Vector3 position) 
    {
        int cellX = (int)(position.x / (cellRadius * 2));
        int cellZ = (int)(position.z / (cellRadius * 2));
        return new Vector3Int(cellX,0, cellZ);

    }

    //does the opposite of WorldToCellPoint()
    public static Vector3 CellToWorldPoint(Vector3Int cellPosition)
    {
        int cellX = (int)(cellPosition.x * (cellRadius * 2) +cellRadius);
        int cellZ = (int)(cellPosition.z * (cellRadius * 2) + cellRadius);
        return new Vector3(cellX, cellPosition.y, cellZ);
    }

}
