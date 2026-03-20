using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.Tilemaps;
using System;

public class Pathfinding : MonoBehaviour
{
    [SerializeField] private bool showDebugCosts = false;
    [SerializeField] private int turnPenalty = 5;

    Vector3[] waypoints = new Vector3[0];
    bool pathSuccess = false;

    private Vector2 colorNode;
    PathRequestManager RequestManager;

    [SerializeField] private GridManager gridManager;
    [SerializeField] private Grid tilemap;

    private Vector3Int startCell;
    private Vector3Int endCell;

    private float startExitAngle;
    private float endEntryAngle;

    private void Awake()
    {
        RequestManager = GetComponent<PathRequestManager>();
    }

    public void StartFindPath(Vector3 startPos, float startExitAngle, Vector3 endPos, float endEntryAngle)
    {

        if (gridManager != null && gridManager.GridDataMap != null)
        {
            Vector3Int startCell = tilemap.WorldToCell(startPos);
            Vector3Int endCell = tilemap.WorldToCell(endPos);
            
            this.startCell = startCell;
            this.endCell = endCell;

            this.startExitAngle = startExitAngle;
            this.endEntryAngle = endEntryAngle;
        }
        else
        {
            Debug.LogError("GridManager or tileDataMap is null in StartFindPath!");
        }
        StartCoroutine(FindPath(startPos, startExitAngle, endPos, endEntryAngle));
    }


    // Add a struct to hold neighbor cost and position for debugging
    private struct NeighborDebugInfo
    {
        public Vector3 position;
        public int Fcost;
        public int Gcost;
        public int Hcost;
        public int Tcost; // Turn cost
        public NeighborDebugInfo(Vector3 pos, int Fc, int Gc, int Hc, int Tc)
        {
            position = pos;
            Fcost = Fc;
            Gcost = Gc;
            Hcost = Hc;
            Tcost = Tc;
        }
    }

    // List to store neighbor debug info for the current pathfinding step
    private List<NeighborDebugInfo> neighborDebugInfos = new List<NeighborDebugInfo>();

    IEnumerator FindPath(Vector3 startWorldPos, float startExitAngle, Vector3 targetWorldPos, float endEntryAngle)
    {
        // Reset all TileData costs and parent before pathfinding
        foreach (var tileData in gridManager.GridDataMap.Values)
        {
            tileData.gCost = 0;
            tileData.hCost = 0;
            tileData.parent = null;
        }
        neighborDebugInfos.Clear();

        TileData startNode = gridManager.GetTileData(tilemap.WorldToCell(startWorldPos));
        TileData endNode = gridManager.GetTileData(tilemap.WorldToCell(targetWorldPos));

        if (!endNode.occupied)
        {
            List<TileData> OpenSet = new List<TileData>();
            HashSet<TileData> ClosedSet = new HashSet<TileData>();
            OpenSet.Add(startNode);

            while (OpenSet.Count > 0)
            {
                TileData currentNode = OpenSet[0];
                for (int i = 1; i < OpenSet.Count; i++)
                {
                    if (OpenSet[i].fCost < currentNode.fCost || OpenSet[i].fCost == currentNode.fCost && OpenSet[i].hCost < currentNode.hCost)
                    {
                        currentNode = OpenSet[i];
                    }
                }

                OpenSet.Remove(currentNode);
                ClosedSet.Add(currentNode);

                colorNode = currentNode.worldPosition;

                if (currentNode == endNode)
                {
                    pathSuccess = true;
                    break;
                }
                foreach (TileData neighbor in GetNeighbours(currentNode))
                {
                    if (neighbor == null)
                    {
                        Debug.LogWarning("Neighbor is null at position: " + currentNode.cellPosition);
                        continue;
                    }

                    if (neighbor.occupied || ClosedSet.Contains(neighbor))
                    {
                        continue;
                    }

                    int movementCost = GetDistance(currentNode, neighbor);
                    int turnCost = GetTurnPenalty(currentNode, neighbor);
                    int newCostToNeighbor = currentNode.gCost + movementCost + turnCost;

                    if (newCostToNeighbor < neighbor.gCost || !OpenSet.Contains(neighbor))
                    {
                        neighbor.gCost = newCostToNeighbor;
                        neighbor.hCost = GetDistance(neighbor, endNode);
                        neighbor.parent = currentNode;
                        if (!OpenSet.Contains(neighbor))
                            OpenSet.Add(neighbor);
                    }

                    // Add debug info for this neighbor (corrected to include turnCost)
                    neighborDebugInfos.Add(new NeighborDebugInfo(
                        neighbor.worldPosition,
                        neighbor.fCost,
                        neighbor.gCost,
                        neighbor.hCost,
                        turnCost
                    ));
                }
            }
        }
        yield return null;
        if (pathSuccess)
        {
            waypoints = RetracePath(startNode, endNode);
        }
        RequestManager.FinishedProcessingPath(waypoints, pathSuccess);
    }

    int GetTurnPenalty(TileData currentNode, TileData neighbor)
    {
        // No penalty for the first move (no parent)
        if (currentNode.parent == null)
            return 0;

        // Calculate the direction from parent to current
        Vector3Int previousDirection = new Vector3Int(
            currentNode.cellPosition.x - currentNode.parent.cellPosition.x,
            currentNode.cellPosition.y - currentNode.parent.cellPosition.y,
            0
        );

        // Calculate the direction from current to neighbor
        Vector3Int currentDirection = new Vector3Int(
            neighbor.cellPosition.x - currentNode.cellPosition.x,
            neighbor.cellPosition.y - currentNode.cellPosition.y,
            0
        );

        // If we're continuing in the same direction, no penalty
        if (previousDirection == currentDirection)
            return 0;

        // If we're turning, apply penalty
        return turnPenalty;
    }

    Vector3[] RetracePath(TileData startNode, TileData endNode)
    {
        List<TileData> path = new List<TileData>();
        TileData currentNode = endNode;
        while (currentNode != startNode)
        {
            if (currentNode == null)
            {
                Debug.LogError("RetracePath failed: parent chain broken or no path found.");
                return new Vector3[0];
            }
            path.Add(currentNode);
            currentNode = currentNode.parent;
        }

        Vector3[] waypoints = SimplifyPath(path);
        Array.Reverse(waypoints);
        return waypoints;
    }

    Vector3[] SimplifyPath(List<TileData> path)
    {
        List<Vector3> waypoints = new List<Vector3>();
        for (int i = 0; i < path.Count; i++)
        {
            // Always add every node's world position (optionally offset as before)
            waypoints.Add(path[i].worldPosition - new Vector3(0, 0, 0));
        }
        return waypoints.ToArray();
    }

    private List<TileData> GetNeighbours(TileData tileData)
    {
        List<TileData> neighbours = new List<TileData>();
        Vector3Int pos = tileData.cellPosition;

        if (tileData.parent == null)
        {
            Vector3Int angleToNextNeigbor = AngleToDirection(startExitAngle);
            Vector3Int neighborPos = new Vector3Int(pos.x + angleToNextNeigbor.x, pos.y + angleToNextNeigbor.y, pos.z);
            TileData neighborNode = gridManager.GetTileData(neighborPos);
            if (neighborNode != null)
            {
                neighbours.Add(neighborNode);
                return neighbours;
            }
        }

        // Calculate direction from parent to current position
        Vector3Int parentPos = tileData.parent.cellPosition;
        Vector3Int currentDirection = new Vector3Int(
            pos.x - parentPos.x,
            pos.y - parentPos.y,
            0
        );

        // Normalize direction to -1, 0, or 1
        currentDirection.x = Mathf.Clamp(currentDirection.x, -1, 1);
        currentDirection.y = Mathf.Clamp(currentDirection.y, -1, 1);

        // Define the three allowed directions: front, front-left, front-right
        Vector3Int[] allowedDirections = GetTrainDirections(currentDirection);

        foreach (Vector3Int direction in allowedDirections)
        {
            Vector3Int neighborPos = new Vector3Int(pos.x + direction.x, pos.y + direction.y, pos.z);
            TileData neighborNode = gridManager.GetTileData(neighborPos);
            if (neighborNode == null) continue;

            // Check for diagonal movement constraints (same as original)
            if (Mathf.Abs(direction.x) == 1 && Mathf.Abs(direction.y) == 1)
            {
                TileData node1 = gridManager.GetTileData(new Vector3Int(pos.x + direction.x, pos.y, pos.z));
                TileData node2 = gridManager.GetTileData(new Vector3Int(pos.x, pos.y + direction.y, pos.z));

                if (node1 != null && node2 != null && !node1.occupied && !node2.occupied && neighborNode.cellPosition != endCell)
                {
                    neighbours.Add(neighborNode);
                }
            }
            else
            {
                //if (neighborNode.cellPosition == endCell)
                //{
                //    Vector3Int endEntryAngleInt = AngleToDirection(endEntryAngle);
                //    Vector3Int neighborDirection = new Vector3Int(
                //        neighborNode.cellPosition.x - pos.x,
                //        neighborNode.cellPosition.y - pos.y,
                //        0
                //    );
                //    Debug.Log($"Checking end entry angle: {endEntryAngleInt} against neighbor direction: {neighborDirection}");
                //    if (endEntryAngleInt == neighborDirection)
                //    {
                //        neighbours.Add(neighborNode);
                //    }
                //}
                //else
                //{
                    neighbours.Add(neighborNode);
                //}
            }
        }

        return neighbours;
    }

    private Vector3Int[] GetTrainDirections(Vector3Int currentDirection)
    {
        // Based on current direction, return the three allowed directions:
        // front, front-left, front-right (45-degree turns maximum)

        Vector3Int front = currentDirection;
        Vector3Int frontLeft, frontRight;

        if (currentDirection.x == 0 && currentDirection.y == 1) // Moving North
        {
            frontLeft = new Vector3Int(-1, 1, 0);   // Northwest
            frontRight = new Vector3Int(1, 1, 0);   // Northeast
        }
        else if (currentDirection.x == 1 && currentDirection.y == 1) // Moving Northeast
        {
            frontLeft = new Vector3Int(0, 1, 0);    // North
            frontRight = new Vector3Int(1, 0, 0);   // East
        }
        else if (currentDirection.x == 1 && currentDirection.y == 0) // Moving East
        {
            frontLeft = new Vector3Int(1, 1, 0);    // Northeast
            frontRight = new Vector3Int(1, -1, 0);  // Southeast
        }
        else if (currentDirection.x == 1 && currentDirection.y == -1) // Moving Southeast
        {
            frontLeft = new Vector3Int(1, 0, 0);    // East
            frontRight = new Vector3Int(0, -1, 0);  // South
        }
        else if (currentDirection.x == 0 && currentDirection.y == -1) // Moving South
        {
            frontLeft = new Vector3Int(1, -1, 0);   // Southeast
            frontRight = new Vector3Int(-1, -1, 0); // Southwest
        }
        else if (currentDirection.x == -1 && currentDirection.y == -1) // Moving Southwest
        {
            frontLeft = new Vector3Int(0, -1, 0);   // South
            frontRight = new Vector3Int(-1, 0, 0);  // West
        }
        else if (currentDirection.x == -1 && currentDirection.y == 0) // Moving West
        {
            frontLeft = new Vector3Int(-1, -1, 0);  // Southwest
            frontRight = new Vector3Int(-1, 1, 0);  // Northwest
        }
        else if (currentDirection.x == -1 && currentDirection.y == 1) // Moving Northwest
        {
            frontLeft = new Vector3Int(-1, 0, 0);   // West
            frontRight = new Vector3Int(0, 1, 0);   // North
        }
        else
        {
            // Fallback case - shouldn't happen with normalized directions
            frontLeft = new Vector3Int(-1, 0, 0);
            frontRight = new Vector3Int(1, 0, 0);
        }

        return new Vector3Int[] { front, frontLeft, frontRight };
    }

    int GetDistance(TileData nodeA, TileData nodeB)
    {
        int dstX = Mathf.Abs(nodeA.gridX - nodeB.gridX);
        int dstY = Mathf.Abs(nodeA.gridY - nodeB.gridY);

        if (dstX > dstY)
            return 14 * dstY + 10 * (dstX - dstY);
        return 14 * dstX + 10 * (dstY - dstX);
    }

    private Vector3Int AngleToDirection(float angle)
{
    // Convert angle to radians
    float rad = angle * Mathf.Deg2Rad;
    // Get direction as a unit vector
    float dx = Mathf.Round(Mathf.Cos(rad));
    float dy = Mathf.Round(Mathf.Sin(rad));
    // Clamp to -1, 0, 1 for grid movement
    return new Vector3Int((int)dx, (int)dy, 0);
}

    void OnDrawGizmos()
    {
        if (showDebugCosts)
        {
#if UNITY_EDITOR
            // Draw neighbor costs as labels at their world positions
            if (neighborDebugInfos != null)
            {
                foreach (var info in neighborDebugInfos)
                {
                    // Compose the cost string
                    string costText = $"F:{info.Fcost}\nG:{info.Gcost}\nH:{info.Hcost}\nT:{info.Tcost}";
                    // Draw the label at the neighbor's position
                    Handles.Label(info.position + new Vector3(0, 0, 0), costText, EditorStyles.boldLabel);
                }
            }
#endif
        }
    }
}