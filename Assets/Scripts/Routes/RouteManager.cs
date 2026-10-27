using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class RouteManager : MonoBehaviour
{
    // testing

    [System.Serializable]

    
    public struct RouteInfoData
    {
        public Vector2 station;
        public float exitAngle;
    }

    [SerializeField] private List<RouteInfoData> stationList;
    
    [SerializeField] bool DebugMode = false;

    public Dictionary<int, RouteData> routes = new Dictionary<int, RouteData>();
    public static RouteManager instance;

    private int routeIDCounter = -1;

    private void Awake()
    {
        instance = this;
    }

    private float timer = 0;
    private void Update()
    {
        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            foreach (RouteData route in routes.Values)
            {
                for (int i = 0; i < route.SubRoutes.Count; i++)
                {
                    List<string> takeStrings = new List<string>();
                    List<string> giveStrings = new List<string>();
                    foreach (var item in route.SubRoutes[i].resourceTake)
                    {
                        takeStrings.Add(item.resource.name);
                    }
                    foreach (var item in route.SubRoutes[i].resourceGive)
                    {
                        giveStrings.Add(item.resource.name);
                    }

                    Debug.Log($"Route ID: {route.ID}, SubRoute {i}: Start Station: {route.SubRoutes[i].startStation} - with items to take: {string.Join(", ", takeStrings)}, End Station: {route.SubRoutes[i].endStation} - with items to give: {string.Join(", ", giveStrings)}, Waypoints: {string.Join(", ", route.SubRoutes[i].waypoints)}");
                }
            }
        }

        timer += Time.deltaTime;
        if (timer >= 2f)
        {
            for (int i = 0; i < routes.Values.Count; i++)
            {
                RouteData route = routes[i];
                if (route.paused)
                {
                    RecalculateRoute(route.ID);
                }
            }
            timer = 0;
        }
    }

    public SubRouteData AddStationToRoute(int routeID, Station station, float exitAngle)
    {
        SubRouteData subRouteData = new SubRouteData();

        subRouteData = (new SubRouteData
        {
            startStation = station.transform.position,
            endStation = station.transform.position,
            waypoints = new List<Vector2> { station.transform.position },
            startExitAngle = exitAngle,
            endEntryAngle = exitAngle
        });
        
        return subRouteData;
    }

    public void RecalculateRoute(int routeID)
    {
        List<RouteInfoData> StationPoints = new List<RouteInfoData>();
        //StationPoints.AddRange(inputStationPoints);

        RouteData route = routes[routeID];
        foreach (var subRoute in route.SubRoutes)
        {
            StationPoints.Add(new RouteInfoData
            {
                station = subRoute.startStation,
                exitAngle = subRoute.startExitAngle,
            });
        }

        if (StationPoints.Count < 2) return; // Need at least 2 stations to form a route
        if (!routes.ContainsKey(routeID)) return; // Need station to alreaddy exist


        RouteInfoData firstStation = new RouteInfoData
        {
            station = StationPoints[0].station,
            exitAngle = StationPoints[0].exitAngle
        };

        StationPoints.Add(firstStation);



        RouteData newRoute = new RouteData
        {
            ID = routeID,
            SubRoutes = new List<SubRouteData>(),
            TrainIDs = new List<int>()
        };

        bool isPathValid = true;
        for (int i = 0; i < StationPoints.Count - 1; i++)
        {
            Vector2 start = StationPoints[i].station;
            Vector2 end = StationPoints[i + 1].station;

            float startAngle = StationPoints[i].exitAngle;
            float endAngle = StationPoints[i + 1].exitAngle;

            List<ResourceAmount> resourceGive = new List<ResourceAmount>();
            List<ResourceAmount> resourceTake = new List<ResourceAmount>();

            if (route.SubRoutes[i].resourceGive != null) resourceGive = new List<ResourceAmount>(route.SubRoutes[i].resourceGive);
            if (route.SubRoutes[i].resourceTake != null) resourceTake = new List<ResourceAmount>(route.SubRoutes[i].resourceTake);

            Debug.Log($"Calculating path from {start} - exitAngle: {startAngle} to {end} - entryAngle: {endAngle} for route ID {routeIDCounter}...");

            List<Vector2> path = CalculateTrainPath(start, end, startAngle, endAngle);

            if (path == null || path.Count <= 0)
            {
                isPathValid = false;
            }

            Debug.Log(i);
            newRoute.SubRoutes.Add(new SubRouteData
            {
                startStation = start,
                endStation = end,
                waypoints = path,

                startExitAngle = startAngle,
                endEntryAngle = endAngle,

                resourceGive = new List<ResourceAmount>(resourceGive),
                resourceTake = new List<ResourceAmount>(resourceTake)
            });
            Debug.Log("a");
        }
        Debug.Log($"Added route with ID {routeIDCounter} connecting stations: {string.Join(" -> ", StationPoints)}");

        newRoute.paused = !isPathValid;
        routes[routeID] = newRoute;
        TrainManager.instance.UpdateTrainsOnRoute(routeID);
    }

    public int AddRoute()
    {
        routeIDCounter++;

        RouteData newRoute = new RouteData
        {
            ID = routeIDCounter,
            SubRoutes = new List<SubRouteData>(),
            TrainIDs = new List<int>(),
            StorageCapacity = 520,
            amountOfTrains = 0,
        };

        routes.Add(routeIDCounter, newRoute);
        return routeIDCounter;
    } 

    // Helper node class to track previous angles and the exact path sequence
    private class PathNode
    {
        public Vector2 Position;
        public Vector2 EntryPoint;
        public float EntryAngle;
        public PathNode Parent;
        public List<Vector2> subPathPoints;
        public Vector2 subPathEntryPoint;
    }

    private List<Vector2> CalculateTrainPath(Vector2 startPoint, Vector2 endPoint, float startAngle, float endAngle)
    {
        List<Vector2> subTrackPositions = CalculateTilePath(startPoint, endPoint, startAngle, endAngle);

        Debug.Log($"Calculated sub-track positions from {startPoint} to {endPoint}: {string.Join(" -> ", subTrackPositions)}");
        return subTrackPositions;
    }

    private List<Vector2> CalculateTilePath(Vector2 startPoint, Vector2 endPoint, float startAngle, float endAngle)
    {
        Debug.Log($"Calculating tile path from {startPoint} to {endPoint} with start angle {startAngle} and end angle {endAngle}...");
        List<Vector2> path = new List<Vector2>();
        float maxTurnAngle = 46f; // Max turn angle allowed (e.g., prevents sharp 180s or 90+ degree corners)

        if (TrackManager.Instance.TrackDataMap.TryGetValue(startPoint, out TrackData startTrackPoint) &&
            TrackManager.Instance.TrackDataMap.TryGetValue(endPoint, out TrackData endTrackPoint) &&
            StationManager.Instance.StationDataMap.TryGetValue(endPoint, out StationData endStationPoint))
        {
            Queue<PathNode> queue = new Queue<PathNode>();

            // HashSet using directed-edges to allow re-visiting simple points from safely different directions
            HashSet<(Vector2, Vector2)> visitedEdges = new HashSet<(Vector2, Vector2)>();

            // Initialize the start with NaN to symbolize the first exit. The *first* turn becomes the reference.
            PathNode startNode = new PathNode { Position = startPoint, EntryAngle = float.NaN, Parent = null};
            queue.Enqueue(startNode);

            PathNode endNode = null;

            while (queue.Count > 0)
            {
                PathNode current = queue.Dequeue();

                if (current.Position == startPoint)
                {
                    current.EntryAngle = startAngle; // Use the provided start angle as the initial reference for turns
                }

                if (TrackManager.Instance.TrackDataMap.TryGetValue(current.Position, out TrackData currentData))
                {
                    //// To replicate the original intent: bypass through nodes that are other stations
                    //if (currentData.isStation && current.Position != startPoint && current.Position != endPoint)
                    //{
                    //    continue;
                    //}

                    //if (currentData.connections != null)
                    //{
                    //    foreach (Vector2 connection in currentData.connections)
                    //    {
                    //        Debug.Log("end angle: " + endAngle);
                    //        Vector2 neighbor = connection;

                    //        var edge = (current.Position, neighbor);
                    //        if (visitedEdges.Contains(edge))
                    //            continue;


                    //        // Calculate the absolute direction angle to the neighbor
                    //        float nextAngle = Mathf.Atan2(neighbor.y - current.Position.y, neighbor.x - current.Position.x) * Mathf.Rad2Deg;

                    //        if (neighbor == endPoint)
                    //        {
                    //            Debug.Log($"Reached end point {endPoint}. Using provided end angle {endAngle} for final turn evaluation.");
                    //            nextAngle = endAngle;
                    //        }

                    //        // If we have an entering angle (meaning we aren't taking the very first move from the station)
                    //        if (!float.IsNaN(current.EntryAngle))
                    //        {
                    //            float angleDiff = Mathf.Abs(Mathf.DeltaAngle(current.EntryAngle, nextAngle));
                    //            Debug.Log($"Evaluating turn from {current.Position} to {neighbor}: current entry angle = {current.EntryAngle}, next angle = {nextAngle}, angle difference = {angleDiff}");
                    //            if (angleDiff > maxTurnAngle)
                    //            {
                    //                continue; // This turn is too sharp, skip this path route branch
                    //            }
                    //        }

                    //        bool isPathValid;
                    //        Vector2 exitPoint;
                    //        List<Vector2> subPathPoints = CalculateSubPathInTile(startPoint, currentData, current.EntryPoint, neighbor, out isPathValid, out exitPoint);

                            
                    //        if (!isPathValid)
                    //        {
                    //            Debug.LogWarning($"Sub-path from {current.Position} to {neighbor} is invalid. Skipping this path branch.");
                    //            continue;
                    //        }

                    //        Debug.Log($"Calculated sub-path within tile from {current.Position} to {neighbor}: {string.Join(" -> ", subPathPoints)}. Path valid: {isPathValid}, exit point: {exitPoint}");

                    //        PathNode Parent = new PathNode
                    //        {
                    //            Position = current.Position,
                    //            EntryAngle = current.EntryAngle,
                    //            Parent = current.Parent,
                    //            subPathPoints = subPathPoints,
                    //            subPathEntryPoint = current.subPathEntryPoint
                    //        };

                    //        if (current.Position == endPoint)
                    //        {
                    //            endNode = Parent;
                    //            break;
                    //        }


                    //        visitedEdges.Add(edge);

                    //        PathNode neighborNode = new PathNode
                    //        {
                    //            Position = neighbor,
                    //            EntryAngle = nextAngle, // Pass this move's angle down as the next requirement
                    //            Parent = Parent,

                    //            EntryPoint = exitPoint
                    //        };

                    //        queue.Enqueue(neighborNode);
                    //    }
                    //}
                    //else
                    //{
                    //    Debug.LogWarning($"Track point {current.Position} has no connection data.");
                    //}

                    //if (current.Position == endPoint)
                    //{
                    //    break;
                    //}
                }
            }

            if (endNode != null)
            {
                // Reconstruct the path from end to start, then reverse it for the correct forward order
                PathNode step = endNode;
                while (step != null)
                {
                    if (step.subPathPoints != null)
                    {
                        foreach (var subPoint in step.subPathPoints)
                        {
                            if (!path.Contains(subPoint))
                            {
                                path.Add(subPoint);
                            }
                        }
                    }
                    else
                    {
                        Debug.LogWarning("step.subPathPoints is null for node at position: " + step.Position);
                    }
                    step = step.Parent;
                }
                path.Reverse();
            }
            else
            {
                Debug.LogWarning($"No route found from {startPoint} to {endPoint} considering a max turn angle of {maxTurnAngle}.");
            }
        }
        else
        {
            Debug.LogWarning($"Either the start point ({startPoint}) or end point ({endPoint}) was not found in the track network.");
        }
        Debug.Log($"Calculated tile path from {startPoint} to {endPoint}: {string.Join(" -> ", path)}");
        return path;
    }

    private List<Vector2> CalculateSubPathInTile(Vector2 startPoint, TrackData currentTileData, Vector2 beginSubPoint, Vector2 neighborPos, out bool isPathValid, out Vector2 exitPoint)
    {
        Vector2 startStationPoint = beginSubPoint;
        bool isEndStation = false;


        if (StationManager.Instance.StationDataMap.TryGetValue(currentTileData.position, out StationData neighborStationData))
        {
            if (currentTileData.position == startPoint)
            {
                float nextAngle = Mathf.Atan2(neighborPos.y - currentTileData.position.y, neighborPos.x - currentTileData.position.x) * Mathf.Rad2Deg;

                Vector2 forward = new Vector2(Mathf.Cos(nextAngle * Mathf.Deg2Rad), Mathf.Sin(nextAngle * Mathf.Deg2Rad)).normalized;
                Vector2 right = new Vector2(-forward.y, forward.x);

                // train start point \/
                startStationPoint = currentTileData.position + right * 0.2f;

                if (TrackManager.Instance.TrackDataMap.TryGetValue(currentTileData.position, out TrackData currentData))
                {
                    Vector2 closestPoint = Vector2.zero;
                    //float closestDistance = Mathf.Infinity;
                    //foreach (SubTrackData point in currentData.subTracks.Values)
                    //{
                    //    float distance = Vector2.Distance(point.position, currentData.position);
                    //    if (distance < closestDistance)
                    //    {
                    //        //check if the angle to the connected point is close enough the the angle we want

                    //        float angleToPoint = Mathf.Atan2(point.position.y - point.connections.FirstOrDefault().y, point.position.x - point.connections.FirstOrDefault().x) * Mathf.Rad2Deg;
                    //        float angleDiff = Mathf.Abs(Mathf.DeltaAngle(nextAngle, angleToPoint));
                    //        if (angleDiff < 20) continue;


                    //        closestDistance = distance;
                    //        closestPoint = point.position;
                    //    }
                    //}
                    //startStationPoint = closestPoint;
                }

                Debug.Log($"Calculated start station point for tile at {currentTileData.position}: {startStationPoint} based on next angle {nextAngle} and forward vector {forward}");

                //if (TrackManager.Instance.TrackDataMap.TryGetValue(currentTileData.position, out TrackData currentData))
                //{
                //    Vector2 toStationPoint1 = (currentTileData.position - currentData.startStationpoint1).normalized;

                //    float dot = Vector2.Dot(forward, toStationPoint1);

                //    if (dot >= 0)
                //    {
                //        startStationPoint = currentData.startStationpoint2;
                //    }
                //    else
                //    {
                //        startStationPoint = currentData.startStationpoint1;
                //    }
                //}
            }
            else
            {
                isEndStation = true;
            }
        }

        List<Vector2> path = new List<Vector2>();
        Vector2 goalPoint = Vector2.zero;

        if (TrackManager.Instance.TrackDataMap.TryGetValue(neighborPos, out TrackData neighborTileData))
        {
            Queue<PathNode> queue = new Queue<PathNode>();

            // HashSet using directed-edges to allow re-visiting simple points from safely different directions
            HashSet<(Vector2, Vector2)> visitedEdges = new HashSet<(Vector2, Vector2)>();

            // Initialize the start with NaN to symbolize the first exit. The *first* turn becomes the reference.
            PathNode startNode = new PathNode { Position = startStationPoint, EntryAngle = float.NaN, Parent = null };
            queue.Enqueue(startNode);

            PathNode endNode = null;
            PathNode latestNode = null;

            while (queue.Count > 0)
            {
                PathNode current = queue.Dequeue();

                //foreach (SubTrackData subData in neighborTileData.subTracks.Values)
                //{

                //    float distance = Vector2.Distance(current.Position, subData.position);

                //    if (distance < 0.01f)
                //    {
                //        endNode = current;
                //        goalPoint = subData.position;
                //        break;
                //    }
                //}

                //if (currentTileData.subTracks.TryGetValue(current.Position, out SubTrackData currentData))
                //{
                //    latestNode = current;

                //    if (currentData.connections != null)
                //    {
                //        foreach (Vector2 connection in currentData.connections)
                //        {
                //            Vector2 neighbor = connection;

                //            var edge = (current.Position, neighbor);
                //            if (visitedEdges.Contains(edge))
                //                continue;

                //            visitedEdges.Add(edge);

                //            PathNode neighborNode = new PathNode
                //            {
                //                Position = neighbor,
                //                Parent = current
                //            };

                //            queue.Enqueue(neighborNode);
                //        }
                //    }
                //    else
                //    {
                //        Debug.LogWarning($"Track point {current.Position} has no connection data.");
                //    }
                //}
            }

            if (endNode != null || isEndStation)
            {
                if (endNode == null) endNode = latestNode;

                // Reconstruct the path from end to start, then reverse it for the correct forward order
                PathNode step = endNode;
                while (step != null)
                {
                    path.Add(step.Position);
                    step = step.Parent;
                }
                //path.Reverse();
            }
            else
            {
                Debug.LogWarning($"No sub route found from {currentTileData.position} to {neighborTileData.position}");
                isPathValid = false;
                exitPoint = Vector2.zero;
                return null;
            }
        }
        else
        {
            Debug.LogWarning($"end point ({neighborPos}) was not found in the track network.");
            isPathValid = false;
            exitPoint = Vector2.zero;
            return null;
        }

        isPathValid = true;
        exitPoint = goalPoint;
        return path;
    }

    public void AddTrainToRoute(int TrainID, int RouteID)
    {
        Debug.Log($"Adding Train ID {TrainID} to Route ID {RouteID}");
        if (routes.TryGetValue(RouteID, out RouteData route))
        {
            if (!route.TrainIDs.Contains(TrainID))
            {
                route.TrainIDs.Add(TrainID);
                routes[RouteID] = route; // Update the route data in the dictionary
                Debug.Log($"Train ID {TrainID} added to Route ID {RouteID}");
            }
            else
            {
                Debug.LogWarning($"Train ID {TrainID} is already assigned to Route ID {RouteID}");
            }
        }
        else
        {
            Debug.LogError($"Route ID {RouteID} not found. Cannot add Train ID {TrainID}.");
        }
    }

    public string GetRouteName(int ID)
    {
        if (routes.TryGetValue(ID, out RouteData route))
        {
            return route.name;
        }
        else
        {
            return "Route" + ID;
        }
    }

    public List<SubRouteData> GetRouteForTrain(int RouteID)
    {
        return routes[RouteID].SubRoutes;
    }
    private void OnDrawGizmos()
    {

        if (routes != null && DebugMode == true)
        {
            foreach (var route in routes.Values)
            {
                foreach (var subRoute in route.SubRoutes)
                {
                    for (int i = 0; i < subRoute.waypoints.Count - 1; i++)
                    {
                        Gizmos.DrawLine(new Vector3(subRoute.waypoints[i].x, subRoute.waypoints[i].y, 0), new Vector3(subRoute.waypoints[i + 1].x, subRoute.waypoints[i + 1].y, 0));
                    }
                }
            }
        }
    }
}
