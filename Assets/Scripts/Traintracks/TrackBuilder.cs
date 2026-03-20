using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class TrackBuilder : MonoBehaviour
{
    Vector3[] path;

    [SerializeField] private float selectionRadius = 1f;
    private Vector2 debugMousePos;

    private List<Vector3Int> storedOccupiedGrids = new List<Vector3Int>();

    private SelectedPoint selectedPoint;
    private SelectedPoint endSelecedPoint;

    private Vector2 oldEndPoint;

    void Update()
    {
        Vector3 MouseScreenPos = Mouse.current.position.ReadValue();
        Vector2 MousePos = Camera.main.ScreenToWorldPoint(MouseScreenPos);
        debugMousePos = MousePos;

        TryToSelectPoints(MousePos);

        if (selectedPoint.position != Vector2.zero && endSelecedPoint.position != Vector2.zero)
        {
            BuildTrack(selectedPoint.position, selectedPoint.rotation, endSelecedPoint.position, endSelecedPoint.rotation);
        }
    }

    public void OnPathFound(Vector3[] newPath, bool pathSuccessful)
    {
        if (pathSuccessful && newPath != null && newPath.Length > 0)
        {
            Debug.Log("Path found with " + newPath.Length + " waypoints.");
            path = newPath;
            UpdatePathLine();
        }
    }

    void UpdatePathLine()
    {
        LineRenderer lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = path.Length;
        lineRenderer.SetPositions(path);
    }

    void TryToSelectPoints(Vector2 mousePos)
    {
        float closestPointAngle;
        Vector2 closestPoint = GetClosestPointToMouse(mousePos, out closestPointAngle);
        endSelecedPoint = new SelectedPoint { position = closestPoint, rotation = closestPointAngle };

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            closestPoint = GetClosestPointToMouse(mousePos, out closestPointAngle);
            selectedPoint = new SelectedPoint { position = closestPoint, rotation = closestPointAngle };
        }
    }

    private void BuildTrack(Vector2 beginPoint, float beginrotation, Vector2 endPoint, float endrotation)
    {
        if (endPoint != oldEndPoint)
        {
            oldEndPoint = endPoint;

            //ResetPathFindingGridNodes();
            //DisablePathfindingGridNodesAtInvalidAngle(beginPoint, beginrotation);
            //DisablePathfindingGridNodesAtInvalidAngle(endPoint, endrotation);

            PathRequestManager.RequestPath(beginPoint, beginrotation, endPoint, endrotation, OnPathFound);
        }
    }

    private void DisablePathfindingGridNodesAtInvalidAngle(Vector2 Point, float rotation)
    {
        Vector3Int GridPoint = GridManager.instance.grid.WorldToCell(Point);
        for (int i = -1; i <= 1; i++)
        {
            for (int j = -1; j <= 1; j++)
            {
                Vector3Int adjacentPoint = new Vector3Int(GridPoint.x + i, GridPoint.y + j, GridPoint.z);
                if (GridManager.instance.GridDataMap.TryGetValue(adjacentPoint, out TileData tileData))
                {
                    float angleToAdjacent = Mathf.Atan2(tileData.worldPosition.y - Point.y, tileData.worldPosition.x - Point.x) * Mathf.Rad2Deg;
                    float angleDifference = Mathf.Abs(Mathf.DeltaAngle(rotation, angleToAdjacent));
                    if (angleDifference > 45f)
                    {
                        tileData.walkable = false;
                        tileData.occupied = true;
                        GridManager.instance.GridDataMap[adjacentPoint] = tileData;
                        storedOccupiedGrids.Add(adjacentPoint);
                    }
                }
            }
        }
    }

    private void ResetPathFindingGridNodes()
    {
        foreach (Vector3Int occupiedGrid in storedOccupiedGrids)
        {
            if (GridManager.instance.GridDataMap.TryGetValue(occupiedGrid, out TileData tileData))
            {
                tileData.walkable = true;
                tileData.occupied = false;
                GridManager.instance.GridDataMap[occupiedGrid] = tileData;
            }
        }
        storedOccupiedGrids.Clear();
    }

    private Vector2 GetClosestPointToMouse(Vector2 mousePos, out float closestPointAngle)
    {
        // get closest Track Point OR Station Point to mouse position
        Vector2 closestPoint = Vector2.zero;
        float closestDistance = Mathf.Infinity;

        if (TrackManager.Instance.TrackDataMap.Count > 0)
        {
            foreach (Vector2 point in TrackManager.Instance.TrackDataMap.Keys)
            {
                float distance = Vector2.Distance(mousePos, point);
                if (distance > selectionRadius) continue;
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestPoint = point;
                }
            }
        }
        if (StationManager.Instance.StationDataMap.Count > 0)
        {
            foreach (Vector2 point in StationManager.Instance.StationDataMap.Keys)
            {
                float distance = Vector2.Distance(mousePos, point);
                if (distance > selectionRadius) continue;
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestPoint = point;
                }
            }
        }

        TrackData trackdata;

        if (StationManager.Instance.StationDataMap.ContainsKey(closestPoint))
        {
            closestPointAngle = StationManager.Instance.StationDataMap[closestPoint].angle;
            return closestPoint;
        } else if (TrackManager.Instance.TrackDataMap.TryGetValue(closestPoint, out trackdata))
        {
            Vector2 closestConnectedPoint = Vector2.zero;
            if (trackdata.connections.Count == 1) closestConnectedPoint = trackdata.connections[0];

            foreach (Vector2 connection in trackdata.connections)
            {
                float distance = Vector2.Distance(mousePos, connection);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestConnectedPoint = connection;
                }
            }

            float connectionAngle = GetAngleBetweenPoints(closestPoint, closestConnectedPoint);
            closestPointAngle = (connectionAngle + 180);  // % 360 - 180 use this to reverse angle! prob not needed
            return closestPoint;
        }

        closestPointAngle = 0f;
        return closestPoint;
    }

    private float GetAngleBetweenPoints(Vector2 from, Vector2 to)
    {
        Vector2 direction = to - from;
        return Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(debugMousePos, selectionRadius);

        if (path != null)
        {
            Gizmos.color = Color.green;
            for (int i = 0; i < path.Length - 1; i++)
            {
                Gizmos.DrawLine(path[i], path[i + 1]);
            }
        }

        if (selectedPoint.position != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(selectedPoint.position, 0.2f);
        }
        if (endSelecedPoint.position != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawSphere(endSelecedPoint.position, 0.2f);
        }
    }
}
