using System.Collections.Generic;
using System.Net;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class TrackBuilder : MonoBehaviour
{
    Vector3[] path;

    public bool Active = false;
    public bool ActiveToggle = false;

    private bool hasStartPoint = false;
    private bool allowTrackBuilding = false;
    private bool mousePressed = false;
    private bool trackBuildingInProgress = false;

    [SerializeField] private float selectionRadius = 1f;
    [SerializeField] private GameObject arrowPrefab;
    [SerializeField] private GameObject trackObject;
    [SerializeField] private GameObject gridObject;
    private Vector2 debugMousePos;

    private List<Vector3Int> storedOccupiedGrids =   new List<Vector3Int>();

    private SelectedPoint selectedPoint;
    private SelectedPoint endSelecedPoint;

    private Vector2 slectedConnectedPoint;
    private Vector2 endConnectedPoint;

    private Vector2 oldEndPoint;
    private float oldEnRotation;

    private bool makeFinalPath = false;

    public static TrackBuilder instance;

    private float rotationOverride = 0f;

    private bool hasEndSnapRotation = false;
    private bool hasStartSnapRotation = false;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            instance = this;
        }
    }

    void Update()
    {
        LineRenderer lineRenderer = GetComponent<LineRenderer>();
        if (!Active)
        {
            arrowPrefab.SetActive(false);
            lineRenderer.enabled = false;
            if (!ActiveToggle)
            {
                gridObject.SetActive(false);
            }
            ActiveToggle = true;

            hasStartPoint = false;
            allowTrackBuilding = false;
            mousePressed = false;
            trackBuildingInProgress = false;

            hasEndSnapRotation = false;
            hasStartSnapRotation = false;

            selectedPoint = new SelectedPoint { position = Vector2.zero, rotation = 0f };
            return;
        } else
        {
            ActiveToggle = false;
            gridObject.SetActive(true);
            arrowPrefab.SetActive(true);
            lineRenderer.enabled = true;
        }
        Vector3 MouseScreenPos = Mouse.current.position.ReadValue();
        Vector2 MousePos = Camera.main.ScreenToWorldPoint(MouseScreenPos);
        debugMousePos = MousePos;

        if (selectedPoint.position == Vector2.zero && selectedPoint.position == Vector2.zero && !hasStartSnapRotation)
        {
            Vector2 tilePos = GridManager.instance.grid.GetCellCenterWorld(GridManager.instance.grid.WorldToCell(MousePos));
            trackObject.transform.position = tilePos;
            trackObject.SetActive(true);
        }
        else if (selectedPoint.position != Vector2.zero && !hasStartSnapRotation)
        {
            trackObject.SetActive(true);
        }
        else
        {
            trackObject.SetActive(false);
        }


        if (selectedPoint.position != Vector2.zero && endSelecedPoint.position != Vector2.zero)
        {
            BuildTrack(selectedPoint.position, selectedPoint.rotation, endSelecedPoint.position, endSelecedPoint.rotation, false);
        }
        else if (AllowedToBuild(selectedPoint.position, MousePos))
        {
            BuildTrack(selectedPoint.position, selectedPoint.rotation, MousePos, 0f, false);
        }


        if (Mouse.current.leftButton.wasPressedThisFrame && hasStartPoint && allowTrackBuilding)
        {
            mousePressed = true;
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame && hasStartPoint && allowTrackBuilding)
        {
            trackBuildingInProgress = true;
            mousePressed = false;
            allowTrackBuilding = false;
            if (selectedPoint.position != Vector2.zero && endSelecedPoint.position != Vector2.zero)
            {
                Debug.Log("end point is selected point");
                MakeFinalPath(selectedPoint.position, selectedPoint.rotation, endSelecedPoint.position, endSelecedPoint.rotation, true);
            }
            else if (AllowedToBuild(selectedPoint.position, MousePos))
            {
                Debug.Log("end point is mouse");
                MakeFinalPath(selectedPoint.position, selectedPoint.rotation, MousePos, 0f, true);
            }
        }
        
        if (!mousePressed && !Mouse.current.leftButton.wasReleasedThisFrame && !trackBuildingInProgress)
        {
            TryToSelectPoints(MousePos);
        }
        else
        {
            float mouseEndPointDistance = Vector2.Distance(MousePos, endSelecedPoint.position);
            if (mouseEndPointDistance >= 0.5f)
            {
                hasEndSnapRotation = true;
                float angle = (GetAngleBetweenPoints(endSelecedPoint.position, MousePos) + 180) % 360f;
                float snappedAngle = Mathf.Round(angle / 45f) * 45f;
                endSelecedPoint.rotation = snappedAngle;
            }
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame && hasStartPoint)
        {
            allowTrackBuilding = true;
        }

        if (Mouse.current.rightButton.wasPressedThisFrame && !trackBuildingInProgress)
        {
            mousePressed = false;
            hasStartPoint = false;
            allowTrackBuilding = false;
            selectedPoint = new SelectedPoint { position = Vector2.zero, rotation = 0f };
        }

        //rotation
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            rotationOverride += 45f;
            rotationOverride = rotationOverride % 360f;
        }
        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            rotationOverride -= 45f;
            rotationOverride = rotationOverride % 360f;
        }
    }

    public void OnPathFound(Vector3[] newPath, bool pathSuccessful)
    {
        if (pathSuccessful && newPath != null && newPath.Length > 0)
        {
            path = newPath;
            UpdatePathLine();
            if (makeFinalPath)
            {

                Vector2 current = selectedPoint.position;
                Vector2 to = newPath[0];

                Vector2 dir = (current - to).normalized;
                int connectionToPoint = GetDirectionNumber(dir);

                makeFinalPath = false;
                float angle = GetAngleBetweenPoints(selectedPoint.position, path[0]);
                TrackData trackData = new TrackData { connectionPoints = new List<int> { connectionToPoint, (connectionToPoint + 4) % 8 }, position = selectedPoint.position };
                TrackManager.Instance.AddTrackPiece(selectedPoint.position, trackData);

                for (int i = 0; i < newPath.Length; i++)
                {
                    Vector2 from;

                    if (i == 0)
                    {
                        from = selectedPoint.position;
                    }
                    else
                    {
                        from = newPath[i - 1];
                    }

                    current = newPath[i];

                    dir = (current - from).normalized;
                    int connectionFromPoint = GetDirectionNumber(dir);

                    if (i == newPath.Length - 1)
                    {
                        trackData = new TrackData { connectionPoints = new List<int> { connectionFromPoint, (connectionFromPoint + 4) % 8 }, position = current };
                        TrackManager.Instance.AddTrackPiece(current, trackData);
                    }
                    else
                    {
                        to = newPath[i + 1];
                        dir = (current - to).normalized;
                        connectionToPoint = GetDirectionNumber(dir);

                        angle = GetAngleBetweenPoints(current, to);
                        trackData = new TrackData { connectionPoints = new List<int> { connectionFromPoint, connectionToPoint}, position = current };
                        TrackManager.Instance.AddTrackPiece(current, trackData);
                    }
                }

                Debug.Log("connected: " + selectedPoint.position + " To " + slectedConnectedPoint + " and " + endSelecedPoint.position + " To " + endConnectedPoint);

                selectedPoint = new SelectedPoint { position = endSelecedPoint.position, rotation = angle };
                hasStartSnapRotation = true;
            }
            trackBuildingInProgress = false;
        }
        else
        {
            if (makeFinalPath)
            {
                makeFinalPath = false;
                //hasStartSnapRotation = false;
                trackBuildingInProgress = false;
            }
        }
    }

    int GetDirectionNumber(Vector2 dir)
    {
        int x = Mathf.RoundToInt(dir.x);
        int y = Mathf.RoundToInt(dir.y);

        if (x == 0 && y > 0) return 4;
        if (x > 0 && y > 0) return 5;
        if (x > 0 && y == 0) return 6;
        if (x > 0 && y < 0) return 7;
        if (x == 0 && y < 0) return 0;
        if (x < 0 && y < 0) return 1;
        if (x < 0 && y == 0) return 2;
        if (x < 0 && y > 0) return 3;

        return -1; // No direction
    }

    void UpdatePathLine()
    {
        LineRenderer lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = path.Length;
        lineRenderer.SetPositions(path);
    }

    void TryToSelectPoints(Vector2 mousePos)
    {
        float closestPointTrackAngle = 0;
        Vector2 closestPoint = GetClosestSnapPointFromMouse(mousePos, out closestPointTrackAngle, out Vector2 closestTrackPoint);

        float endRotation = GetEndRotationBasedOnMouseCurser(closestPoint, closestPointTrackAngle, mousePos);

        Vector2 endPos = Vector2.zero;

        if (closestPoint != Vector2.zero)
        {
            Vector2 direction = Quaternion.Euler(0, 0, endRotation) * Vector2.right;
            endPos = closestPoint + (direction * 0.26f);

            if (GridManager.instance != null && GridManager.instance.grid != null)
            {
                Vector3Int cellPosition = GridManager.instance.grid.WorldToCell(endPos);
                endPos = GridManager.instance.grid.GetCellCenterWorld(cellPosition);
            }
            
            direction = Quaternion.Euler(0, 0, endRotation) * Vector2.right;
            endConnectedPoint = closestPoint + (direction * -0.26f);

            if (GridManager.instance != null && GridManager.instance.grid != null)
            {
                Vector3Int cellPosition = GridManager.instance.grid.WorldToCell(endConnectedPoint);
                endConnectedPoint = GridManager.instance.grid.GetCellCenterWorld(cellPosition);
            }

            Debug.Log("NEW end connected point: " + endConnectedPoint);
            hasEndSnapRotation = true;
        }
        else
        {
            endPos =  GridManager.instance.grid.GetCellCenterWorld(GridManager.instance.grid.WorldToCell(mousePos));

            endConnectedPoint = Vector2.zero;
            hasEndSnapRotation = false;
        }

        endSelecedPoint = new SelectedPoint { position = endPos, rotation = endRotation };
        ShowArrow(closestPoint, endRotation);
        
        if (Mouse.current.leftButton.wasPressedThisFrame && !hasStartPoint)
        {
            hasStartPoint = true;
            hasStartSnapRotation = hasEndSnapRotation;
            if (hasStartSnapRotation)
            {
                Vector2 directionVector = new Vector2(Mathf.Cos(endRotation * Mathf.Deg2Rad), Mathf.Sin(endRotation * Mathf.Deg2Rad)).normalized * 0.5f;
                endPos = GridManager.instance.grid.GetCellCenterWorld(GridManager.instance.grid.WorldToCell(endPos - directionVector));
                selectedPoint = new SelectedPoint { position = endPos, rotation = endRotation };
            }
            else
            {
                selectedPoint = new SelectedPoint { position = endPos, rotation = endRotation };
            }
            slectedConnectedPoint = endConnectedPoint;
        }
    }

    private float GetEndRotationBasedOnMouseCurser(Vector2 startPos, float rotation, Vector2 mousePos)
    {
        float endRotation = rotation;

        Vector2 forward = new Vector2(Mathf.Cos(endRotation * Mathf.Deg2Rad), Mathf.Sin(endRotation * Mathf.Deg2Rad)).normalized;
        Vector2 toMouse = (mousePos - startPos).normalized;

        float dot = Vector2.Dot(forward, toMouse);

        if (dot >= 0)
        {
            return endRotation;
        }
        else
        {
            return (endRotation + 180) % 360;
        }
    }

    private void BuildTrack(Vector2 beginPoint, float beginrotation, Vector2 endPoint, float endrotation, bool forceBuild)
    {
        if (endPoint != oldEndPoint || endrotation != oldEnRotation || forceBuild)
        {

            oldEndPoint = endPoint;
            oldEnRotation = endrotation;
            ResetPathFindingGridNodes();

            if (!hasStartSnapRotation)
            {
                float AngleToMouse = GetAngleBetweenPoints(beginPoint, endPoint);
                // snap angle to 45 degree increments
                beginrotation = Mathf.Round(AngleToMouse / 45f) * 45f;
            }
            if (hasEndSnapRotation)
            {
                DisablePathfindingGridNodesAtInvalidAngle(endPoint, endrotation);
            }
            PathRequestManager.RequestPath(beginPoint, beginrotation, endPoint, endrotation, OnPathFound);
        }
    }


    private void DisablePathfindingGridNodesAtInvalidAngle(Vector2 Point, float rotation)
    {
        // To Do: at the end point we want to restrict the pathfinding to only enter the end point at a setan angle
        // O O X
        // X X X
        // X . O
        // X X X
        // O O X

        // X X O O
        // X X O O
        // X . X X
        // X X X X

        // O = walkable and unoccupied
        // X = unwalkable and occupied
        // . = end point

        // this in theory will make it so the A* will have to curve into the end point.

        rotation = Mathf.RoundToInt(rotation);

        Vector3Int GridPoint = GridManager.instance.grid.WorldToCell(Point);
        bool isStraight = (rotation % 90) == 0;

        float RoundToNearestHalf(float value)
        {
            return Mathf.Round(value * 2f) / 2f;
        }

        Vector2 direction = new Vector2(
            RoundToNearestHalf(Mathf.Cos(rotation * Mathf.Deg2Rad)),
            RoundToNearestHalf(Mathf.Sin(rotation * Mathf.Deg2Rad))
        );
        Vector2 perpendicularDirection = new Vector2(-direction.y, direction.x);

        if (!isStraight)
        {
            direction = direction * 2;
            perpendicularDirection = perpendicularDirection * 2;
        }

        Vector2Int directionInt = new Vector2Int(Mathf.RoundToInt(direction.x), Mathf.RoundToInt(direction.y));
        Vector2Int perpendicularDirectionInt = new Vector2Int(Mathf.RoundToInt(perpendicularDirection.x), Mathf.RoundToInt(perpendicularDirection.y));

        Vector3Int adjacentPoint;

        if (!isStraight)
        {
            adjacentPoint = new Vector3Int(GridPoint.x - directionInt.x, GridPoint.y - directionInt.y, GridPoint.z);
            SetTileToOccupied(adjacentPoint);

            adjacentPoint = new Vector3Int(GridPoint.x + perpendicularDirectionInt.x, GridPoint.y + perpendicularDirectionInt.y, GridPoint.z);
            SetTileToOccupied(adjacentPoint);
            adjacentPoint = new Vector3Int(GridPoint.x - perpendicularDirectionInt.x, GridPoint.y - perpendicularDirectionInt.y, GridPoint.z);
            SetTileToOccupied(adjacentPoint);

            adjacentPoint = new Vector3Int(GridPoint.x + perpendicularDirectionInt.x, GridPoint.y, GridPoint.z);
            SetTileToOccupied(adjacentPoint);
            adjacentPoint = new Vector3Int(GridPoint.x, GridPoint.y - perpendicularDirectionInt.y, GridPoint.z);
            SetTileToOccupied(adjacentPoint);

            adjacentPoint = new Vector3Int(GridPoint.x - perpendicularDirectionInt.x, GridPoint.y, GridPoint.z);
            SetTileToOccupied(adjacentPoint);
            adjacentPoint = new Vector3Int(GridPoint.x, GridPoint.y + perpendicularDirectionInt.y, GridPoint.z);
            SetTileToOccupied(adjacentPoint);


            adjacentPoint = new Vector3Int(GridPoint.x + perpendicularDirectionInt.x + directionInt.x, GridPoint.y + perpendicularDirectionInt.y + directionInt.y, GridPoint.z);
            SetTileToOccupied(adjacentPoint);
            adjacentPoint = new Vector3Int(GridPoint.x - perpendicularDirectionInt.x + directionInt.x, GridPoint.y - perpendicularDirectionInt.y + directionInt.y, GridPoint.z);
            SetTileToOccupied(adjacentPoint);

            direction = directionInt;
            perpendicularDirection = perpendicularDirectionInt;
            float halfDirectionX = (direction.x / 2) + (perpendicularDirection.x / 2);
            float halfDirectionY = (direction.y / 2) + (perpendicularDirection.y / 2);
            int halfDirectionXInt = Mathf.RoundToInt(halfDirectionX);
            int halfDirectionYInt = Mathf.RoundToInt(halfDirectionY);

            adjacentPoint = new Vector3Int(GridPoint.x + perpendicularDirectionInt.x + halfDirectionXInt, GridPoint.y + perpendicularDirectionInt.y + halfDirectionYInt, GridPoint.z);
            SetTileToOccupied(adjacentPoint);

            halfDirectionX = (direction.x / 2) - (perpendicularDirection.x / 2);
            halfDirectionY = (direction.y / 2) - (perpendicularDirection.y / 2);
            halfDirectionXInt = Mathf.RoundToInt(halfDirectionX);
            halfDirectionYInt = Mathf.RoundToInt(halfDirectionY);

            adjacentPoint = new Vector3Int(GridPoint.x - perpendicularDirectionInt.x + halfDirectionXInt, GridPoint.y - perpendicularDirectionInt.y + halfDirectionYInt, GridPoint.z);
            SetTileToOccupied(adjacentPoint);
        }
        else
        {
            adjacentPoint = new Vector3Int(GridPoint.x - directionInt.x, GridPoint.y - directionInt.y, GridPoint.z);
            SetTileToOccupied(adjacentPoint);
            adjacentPoint = new Vector3Int(GridPoint.x + perpendicularDirectionInt.x, GridPoint.y + perpendicularDirectionInt.y, GridPoint.z);
            SetTileToOccupied(adjacentPoint);
            adjacentPoint = new Vector3Int(GridPoint.x - perpendicularDirectionInt.x, GridPoint.y - perpendicularDirectionInt.y, GridPoint.z);
            SetTileToOccupied(adjacentPoint);

            adjacentPoint = new Vector3Int(GridPoint.x - directionInt.x + perpendicularDirectionInt.x, GridPoint.y + perpendicularDirectionInt.y - directionInt.y, GridPoint.z);
            SetTileToOccupied(adjacentPoint);
            adjacentPoint = new Vector3Int(GridPoint.x - directionInt.x - perpendicularDirectionInt.x, GridPoint.y - perpendicularDirectionInt.y - directionInt.y, GridPoint.z);
            SetTileToOccupied(adjacentPoint);

            adjacentPoint = new Vector3Int(GridPoint.x + perpendicularDirectionInt.x + directionInt.x, GridPoint.y + perpendicularDirectionInt.y + directionInt.y, GridPoint.z);
            SetTileToOccupied(adjacentPoint);
            adjacentPoint = new Vector3Int(GridPoint.x - perpendicularDirectionInt.x + directionInt.x, GridPoint.y - perpendicularDirectionInt.y + directionInt.y, GridPoint.z);
            SetTileToOccupied(adjacentPoint);

            adjacentPoint = new Vector3Int(GridPoint.x + (perpendicularDirectionInt.x * 2) + directionInt.x, GridPoint.y + (perpendicularDirectionInt.y * 2) + directionInt.y, GridPoint.z);
            SetTileToOccupied(adjacentPoint);
            adjacentPoint = new Vector3Int(GridPoint.x - (perpendicularDirectionInt.x * 2) + directionInt.x, GridPoint.y - (perpendicularDirectionInt.y * 2) + directionInt.y, GridPoint.z);
            SetTileToOccupied(adjacentPoint);
        }
    }

    private void SetTileToOccupied(Vector3Int adjacentPoint)
    {
        if (GridManager.instance.GridDataMap.TryGetValue(adjacentPoint, out TileData tileData))
        {
            if (tileData.occupied) return;
            tileData.walkable = false;
            tileData.occupied = true;
            GridManager.instance.GridDataMap[adjacentPoint] = tileData;
            storedOccupiedGrids.Add(adjacentPoint);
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

    private Vector2 GetClosestSnapPointFromMouse(Vector2 mousePos, out float closestPointAngle, out Vector2 closestTrackPoint)
    {
        Vector2 closestPlacementPoint = Vector2.zero;
        Vector2 closestTrack = Vector2.zero;
        Vector2 closestPoint = Vector2.zero;
        float closestTrackDistance = Mathf.Infinity;
        float closestDistance = Mathf.Infinity;
        float currentClosestPointangle = 0f;

        if (TrackManager.Instance.TrackDataMap.Count > 0)
        {
            foreach (TrackData trackpiece in TrackManager.Instance.TrackDataMap.Values)
            {
                foreach (SelectedPoint placementPoint in trackpiece.placePoints)
                {
                    float distance = Vector2.Distance(mousePos, placementPoint.position);
                    if (distance > selectionRadius) continue;
                    if (distance < closestDistance)
                    {
                        closestDistance = distance;
                        closestPlacementPoint = placementPoint.position;
                        currentClosestPointangle = placementPoint.rotation;
                    }
                }

                float trackDistance = Vector2.Distance(mousePos, trackpiece.position);
                if (trackDistance > selectionRadius) continue;
                if (trackDistance < closestTrackDistance)
                {
                    closestTrackDistance = trackDistance;
                    closestTrack = trackpiece.position;
                }
            }
        }

        closestTrackPoint = closestTrack;
        //currentClosestPointangle = GetAngleBetweenPoints(closestPlacementPoint, mousePos);
        closestPointAngle = currentClosestPointangle;
        return closestPlacementPoint;
    }

    //private Vector2 GetClosestPointToMouse(Vector2 mousePos, out float closestPointangle, out Vector2 trackPoint)
    //{
    //    // get closest Track Point OR Station Point to mouse position
    //    Vector2 closestTrackPoint = Vector2.zero;
    //    Vector2 closestPoint = Vector2.zero;
    //    float closestDistance = Mathf.Infinity;
    //    float currentClosestPointangle = 0f;
    //    trackPoint = mousePos;

    //    if (TrackManager.Instance.TrackDataMap.Count > 0)
    //    {
    //        foreach (Vector2 point in TrackManager.Instance.TrackDataMap.Keys)
    //        {
    //            float distance = Vector2.Distance(mousePos, point);
    //            if (distance > selectionRadius) continue;
    //            if (distance < closestDistance)
    //            {
    //                closestDistance = distance;
    //                closestTrackPoint = point;
    //            }
    //        }

    //        trackPoint = closestTrackPoint;
    //        closestDistance = Mathf.Infinity;

    //        if (TrackManager.Instance.TrackDataMap.TryGetValue(closestTrackPoint, out TrackData track))
    //        {
    //            foreach(Vector2 point in track.connections)
    //            {
    //                Vector2 middlePoint = (closestTrackPoint + point) / 2;
    //                float distance = Vector2.Distance(mousePos, middlePoint);
    //                if (distance < closestDistance)
    //                {
    //                    closestDistance = distance;
    //                    closestPoint = middlePoint;

    //                    currentClosestPointangle = GetAngleBetweenPoints(closestTrackPoint, point);
    //                }
    //            }
    //        }
    //    }
    //    if (StationManager.Instance.StationDataMap.Count > 0)
    //    {
    //        foreach (Vector2 point in StationManager.Instance.StationDataMap.Keys)
    //        {
    //            float distance = Vector2.Distance(mousePos, point);
    //            if (distance > selectionRadius) continue;
    //            if (distance < closestDistance)
    //            {
    //                closestDistance = distance;
    //                closestPoint = point;
    //            }
    //        }
    //    }
    //    closestPointangle = (currentClosestPointangle + 180) % 360;
    //    return closestPoint;
    //}

    private float GetAngleBetweenPoints(Vector2 from, Vector2 to)
    {
        Vector2 direction = to - from;
        return Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
    }

    private void MakeFinalPath(Vector2 beginPoint, float beginrotation, Vector2 endPoint, float endrotation, bool forceBuild)
    {
        makeFinalPath = true;
        BuildTrack(beginPoint, beginrotation, endPoint, endrotation, forceBuild);
    }

    private void ShowArrow(Vector2 beginPoint, float direction)
    {
        if (beginPoint == Vector2.zero)
        {
            arrowPrefab.GetComponent<SpriteRenderer>().enabled = false;
        }
        else
        {
            arrowPrefab.GetComponent<SpriteRenderer>().enabled = true;
        }

        arrowPrefab.transform.rotation = Quaternion.Euler(0, 0, direction);

        Vector2 directionVector = new Vector2(Mathf.Cos(direction * Mathf.Deg2Rad), Mathf.Sin(direction * Mathf.Deg2Rad)).normalized;

        Vector3 placementPoint = beginPoint;

        arrowPrefab.transform.position = placementPoint;
    }

    private bool AllowedToBuild(Vector2 beginPoint, Vector2 endPoint)
    {
        // check if begin point and end point are even in gridmanager and check if they are occupied
        if (!GridManager.instance.GridDataMap.ContainsKey(GridManager.instance.grid.WorldToCell(beginPoint)) || !GridManager.instance.GridDataMap.ContainsKey(GridManager.instance.grid.WorldToCell(endPoint)) || beginPoint == Vector2.zero || endPoint == Vector2.zero)
        {
            return false;
        }else if (GridManager.instance.GridDataMap[GridManager.instance.grid.WorldToCell(endPoint)].occupied)
        {
            return false;
        }
        else
        {
            return true;
        }
    }

    void OnDrawGizmos()
    {
        if (!Active) return;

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
