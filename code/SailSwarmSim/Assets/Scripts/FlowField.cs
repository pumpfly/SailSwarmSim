using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FlowField
{
    public Cell[,] grid { get; private set; }
    public Vector3Int gridSize {  get; private set; }
    public float cellRadius { get; private set; }

    public List<Boat> boats = new List<Boat>();

    public FlowField(float _cellRadius, Vector3Int _gridSize, Vector3Int targetCellIndx)
    {
        cellRadius = _cellRadius;
        float cellDiameter = cellRadius * 2f;
        gridSize = _gridSize;

        grid = new Cell[gridSize.x, gridSize.z];

        for (int x = 0; x < gridSize.x; x++)
        {
            for (int z = 0; z < gridSize.z; z++)
            {
                Vector3 worldPos = new Vector3(cellDiameter * x + cellRadius, 0, cellDiameter * z + cellRadius);
                FlowFieldController ff = FlowFieldController.Instance;
                grid[x, z] = new Cell(worldPos, new Vector3Int(x, 0, z), ff.BodenseeHeightMap.GetPixel(x, z).r <= ff.maxReachableCellValue);
                
            }
        }
        GenerateVectors(targetCellIndx);

    }

    public List<Cell> cellNeighbors(Cell cell)
    {
        ///   __ __ __
        ///  |__|__|__|
        ///  |__|CL|__|
        ///  |__|__|__|
        /// 
        List<Cell> cellNeighborsList = new List<Cell>();

        Vector3Int[] offset = GetNeighborOffsets(false);

        for (int i = 0; i < offset.Length; i++)
        {
            Cell neighbor = null;
            Vector3Int neighborIndex = new Vector3Int(cell.gridIndex.x + offset[i].x, 0,  cell.gridIndex.z + offset[i].z);
            if (neighborIndex.x >= gridSize.x || neighborIndex.z >= gridSize.z || neighborIndex.x < 0 || neighborIndex.z < 0)
            {
                continue;
            }
            else
            {
                neighbor = grid[neighborIndex.x, neighborIndex.z];
                if (neighbor.isReachable && !IsBuoyCell(neighbor))
                {
                    cellNeighborsList.Add(neighbor);
                }
                else if (IsBuoyCell(neighbor))
                {
                    neighbor.flow = new Vector3(1, 0, 0);
                }
                else
                {    
                    if (neighbor.flow == Vector3.zero)
                    {
                        Vector3 pushOfLandVector = new Vector3(cell.gridIndex.x - neighborIndex.x, 0, cell.gridIndex.z - neighborIndex.z);
                        neighbor.flow = pushOfLandVector.normalized;
                    }
                    continue;
                }
            }
        }

        return cellNeighborsList;
    }

    public List<Cell> secondCellRow(Cell cell)
    {
        ///   __ __ __ __ __
        ///  |__|__|__|__|__|
        ///  |__|        |__|
        ///  |__|  |CL|  |__|
        ///  |__|__ __ __|__|
        ///  |__|__|__|__|__|
        ///  
        List<Cell> secondCellRowList = new List<Cell>();

        Vector3Int[] offset = GetNeighborOffsets(true);

        for (int i = 0; i < offset.Length; i++)
        {
            Cell secondRowCell = null;
            Vector3Int neighborIndex = new Vector3Int(cell.gridIndex.x + offset[i].x, 0, cell.gridIndex.z + offset[i].z);
            if (neighborIndex.x >= gridSize.x || neighborIndex.z >= gridSize.z || neighborIndex.x < 0 || neighborIndex.z < 0)
            {
                continue;
            }
            else
            {
                secondRowCell = grid[neighborIndex.x, neighborIndex.z];
                if (secondRowCell.isReachable)
                {
                    secondCellRowList.Add(secondRowCell);
                }
                else
                {
                    continue;
                }
            }
        }

        return secondCellRowList;
    }

    public Vector3Int[] GetNeighborOffsets(bool isOuterRow)
    {
         if(isOuterRow == false)
        {
            //// MC = Main Cell, which is the cell, where the offset will be added on
            ///   __ __ __
            ///  |__|__|__|
            ///  |__|MC|__|
            ///  |__|__|__|
            ///  

            Vector3Int[] offset = {
            new Vector3Int(-1, 0, 1),
            new Vector3Int(-1, 0, 0),
            new Vector3Int(-1, 0, -1),
            new Vector3Int(0, 0, -1),
            new Vector3Int(1, 0, -1),
            new Vector3Int(1, 0, 0),
            new Vector3Int(1, 0, 1),
            new Vector3Int(0, 0, 1)};

            return offset;
        }
         else
        {
            //// MC = Main Cell
            ///   __ __ __ __ __
            ///  |__|__|__|__|__|
            ///  |__|        |__|
            ///  |__|  |MC|  |__|
            ///  |__|__ __ __|__|
            ///  |__|__|__|__|__|

            Vector3Int[] offset = {
            new Vector3Int(-2, 0, 2),
            new Vector3Int(-2, 0, 1),
            new Vector3Int(-2, 0, 0),
            new Vector3Int(-2,0, -1),
            new Vector3Int(-2, 0, -2),
            new Vector3Int(-1, 0 , -2),
            new Vector3Int(0, 0, -2),
            new Vector3Int(1, 0, -2),
            new Vector3Int(2, 0, -2),
            new Vector3Int(2, 0, -1),
            new Vector3Int(2, 0, 0),
            new Vector3Int(2, 0, 1),
            new Vector3Int(2, 0, 2),
            new Vector3Int(1, 0, 2),
            new Vector3Int(0, 0, 2),
            new Vector3Int(-1, 0, 2)};

            return offset;
        }
    }

    public bool IsBuoyCell(Cell cell)
    {
        foreach(Transform boje in FlowFieldController.Instance.referenceTree.bojenList.transform)
        {
            Vector3Int bojenIndex = FlowFieldController.WorldToCellPoint(boje.transform.position);
            if (cell.gridIndex == bojenIndex)
            {
                return true;
            }
               
        }
        return false;
    }

    public void SetLoopFlowVectorsForBojen(List<Cell> neighbors, Vector3Int bojenPos) //makes the vectors around a buoy to form a circle/loop
    {
        for (int i = 0; i < neighbors.Count; i++)
        {
            int prevIdx = i - 1;

            if (i == 0) prevIdx = neighbors.Count - 1;

            Vector3Int element = neighbors[i].gridIndex;
            Vector3Int prev = neighbors[prevIdx].gridIndex;
            bool corner = Mathf.Abs(element.x - bojenPos.x) == Mathf.Abs(element.z - bojenPos.z);

            Vector3 direction; 
            if (corner)
            {
                int nextIdx = i+1 == neighbors.Count ? 0 : i+1;
                Vector3Int next = neighbors[nextIdx].gridIndex;
                direction = next - element;
            }
            else
            {
                direction = element - prev;
            }
            neighbors[i].flow = Quaternion.Euler(0, -10, 0) * direction.normalized;
        }
    }


    public void GenerateVectors(Vector3Int targetCellIdx)
    {
        SortedSet<Cell> cells = new SortedSet<Cell>(new CellDistanceComparer());

        //The Target Cells are the first Cells to be added to the SortedSet
        Cell targetCell = grid[targetCellIdx.x, targetCellIdx.z];
        if (targetCell.isReachable)
        {
            cells.Add(targetCell);
        }
        else
        {
            return;
        }

        targetCell.isBuoyCell = IsBuoyCell(targetCell);

        //Coloring of the cells, in order to mark which cells have been visited and not: WHITE means not visited yet, GREY means visited and BALCK means finished
        foreach (Cell cell in grid)
        {
            if (cell == targetCell)
            {
                cell.distance = 0;
                cell.visitedStatus = Cell.CELL_COLOR.GREY; //Target Cells or Goal cells are grey by default
            }
            else
            {
                cell.visitedStatus = Cell.CELL_COLOR.WHITE;
                cell.distance = int.MaxValue;
            }
        }

        while (cells.Count > 0)
        {
            Cell cell = cells.Min;

            List<Cell> neighbors = cellNeighbors(cell);
            foreach (Cell neighbor in neighbors)
            {
                if (neighbor.visitedStatus != Cell.CELL_COLOR.BLACK && neighbor.distance > cell.distance + 1)
                {
                    neighbor.visitedStatus = Cell.CELL_COLOR.GREY;
                    Vector3 directionToCell = new Vector3(cell.gridIndex.x - neighbor.gridIndex.x, 0, cell.gridIndex.z - neighbor.gridIndex.z);
                    neighbor.flow = directionToCell.normalized;
                    neighbor.distance = cell.distance + 1;
                    neighbor.predecessor = cell;
                    cells.Add(neighbor);
                }
            }
            cell.visitedStatus = Cell.CELL_COLOR.BLACK;
            cells.Remove(cell);
        }

        if(targetCell.isBuoyCell)
        {
            targetCell.flow = new Vector3(1, 0, 1);
            List<Cell> firstRow = cellNeighbors(targetCell);
            List<Cell> secondRow = secondCellRow(targetCell);

            SetLoopFlowVectorsForBojen(firstRow, targetCell.gridIndex);
            SetLoopFlowVectorsForBojen(secondRow, targetCell.gridIndex);
        }
    }
    public void RemoveBoat(Boat boat)
    {
        boats.Remove(boat);
        if (!boats.Any<Boat>())
        {
            FlowFieldController.Instance.RemoveFlowField(this);
        }

    }


}
class CellDistanceComparer : IComparer<Cell>
{
    public int Compare(Cell x, Cell y)
    {
        int result = x.distance.CompareTo(y.distance);
        if (result == 0)
        {
            result = x.gridIndex.x.CompareTo(y.gridIndex.x);
            if (result == 0)
            {
                return x.gridIndex.z.CompareTo(y.gridIndex.z);
            }
        }
        return result;
    }
}