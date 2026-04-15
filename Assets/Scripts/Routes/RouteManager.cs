using NUnit.Framework.Interfaces;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net;
using UnityEngine;
using UnityEngine.InputSystem;

public class RouteManager : MonoBehaviour
{
    // testing
    [SerializeField] private List<Transform> stationList;

    public Dictionary<int, RouteData> routes = new Dictionary<int, RouteData>();

    private int routeIDCounter = 0;

    private void Update()
    {
        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            List<Vector2> stationPoints = stationList.Select(s => (Vector2)s.position).ToList();
            AddRoute(stationPoints);
        }
    }

    public void AddRoute(List<Vector2> StartionPoints)
    {
        routeIDCounter++;

        if (StartionPoints.Count < 2)
        {
            Debug.LogError("At least two station points are required to create a route.");
            return;
        }

        RouteData newRoute = new RouteData
        {
            ID = routeIDCounter,
            SubRoutes = new List<SubRouteData>(),
        };

        float startAngle = 0f;

        for (int i = 0; i < StartionPoints.Count - 1; i++)
        {
            Vector2 start = StartionPoints[i];
            Vector2 end = StartionPoints[i + 1];

            Debug.Log($"Calculating path from {start} to {end} for route ID {routeIDCounter}...");

            float endAngle;
            List<Vector2> path = CalculateTrainPath(start, end, startAngle, out endAngle);
            startAngle = endAngle;

            newRoute.SubRoutes.Add(new SubRouteData
            {
                startStation = StartionPoints[i],
                endStation = StartionPoints[i + 1],
                waypoints = path
            });
            Debug.Log("a");
        }
        Debug.Log($"Added route with ID {routeIDCounter} connecting stations: {string.Join(" -> ", StartionPoints)}");

        routes.Add(routeIDCounter, newRoute);
    }

    // Helper node class to track previous angles and the exact path sequence
    private class PathNode
    {
        public Vector2 Position;
        public Vector2 EntryPoint;
        public float EntryAngle;
        public PathNode Parent;
    }

    //private List<Vector2> CalculaateTrainPath(Vector2 startPoint, Vector2 endPoint)
    //{
    //    List<Vector2> path = new List<Vector2>();
    //    float maxTurnAngle = 90f; // Max turn angle allowed (e.g., prevents sharp 180s or 90+ degree corners)

    //    if (TrackManager.Instance.TrackDataMap.TryGetValue(startPoint, out TrackData startTrackPoint) &&
    //        TrackManager.Instance.TrackDataMap.TryGetValue(endPoint, out TrackData endTrackPoint) &&
    //        StationManager.Instance.StationDataMap.TryGetValue(endPoint, out StationData endStationPoint))
    //    {
    //        Queue<PathNode> queue = new Queue<PathNode>();

    //        // HashSet using directed-edges to allow re-visiting simple points from safely different directions
    //        HashSet<(Vector2, Vector2)> visitedEdges = new HashSet<(Vector2, Vector2)>();

    //        // Initialize the start with NaN to symbolize the first exit. The *first* turn becomes the reference.
    //        PathNode startNode = new PathNode { Position = startPoint, EntryAngle = float.NaN, Parent = null };
    //        queue.Enqueue(startNode);

    //        PathNode endNode = null;

    //        while (queue.Count > 0)
    //        {
    //            PathNode current = queue.Dequeue();

    //            if (current.Position == startPoint)
    //            {
    //                current.EntryAngle = endStationPoint.angle; // Use the station's exit angle as the initial reference for turns
    //            }

    //            if (current.Position == endPoint)
    //            {
    //                endNode = current;
    //                break;
    //            }

    //            if (TrackManager.Instance.TrackDataMap.TryGetValue(current.Position, out TrackData currentData))
    //            {
    //                // To replicate the original intent: bypass through nodes that are other stations
    //                if (currentData.isStation && current.Position != startPoint && current.Position != endPoint)
    //                {
    //                    continue;
    //                }

    //                if (currentData.connections != null)
    //                {
    //                    foreach (TrackConnectionData connection in currentData.Connections)
    //                    {
    //                        Vector2 neighbor = connection.ConnectedPoint;

    //                        var edge = (current.Position, neighbor);
    //                        if (visitedEdges.Contains(edge))
    //                            continue;


    //                        // Calculate the absolute direction angle to the neighbor
    //                        float nextAngle = Mathf.Atan2(neighbor.y - current.Position.y, neighbor.x - current.Position.x) * Mathf.Rad2Deg;

    //                        // If we have an entering angle (meaning we aren't taking the very first move from the station)
    //                        if (!float.IsNaN(current.EntryAngle))
    //                        {
    //                            float angleDiff = Mathf.Abs(Mathf.DeltaAngle(current.EntryAngle, nextAngle));
    //                            if (angleDiff > maxTurnAngle)
    //                            {
    //                                continue; // This turn is too sharp, skip this path route branch
    //                            }
    //                        }

    //                        visitedEdges.Add(edge);

    //                        PathNode neighborNode = new PathNode
    //                        {
    //                            Position = neighbor,
    //                            EntryAngle = nextAngle, // Pass this move's angle down as the next requirement
    //                            Parent = current
    //                        };

    //                        queue.Enqueue(neighborNode);
    //                    }
    //                }
    //                else
    //                {
    //                    Debug.LogWarning($"Track point {current.Position} has no connection data.");
    //                }
    //            }
    //        }

    //        if (endNode != null)
    //        {
    //            // Reconstruct the path from end to start, then reverse it for the correct forward order
    //            PathNode step = endNode;
    //            while (step != null)
    //            {
    //                path.Add(step.Position);
    //                step = step.Parent;
    //            }
    //            path.Reverse();
    //        }
    //        else
    //        {
    //            Debug.LogWarning($"No route found from {startPoint} to {endPoint} considering a max turn angle of {maxTurnAngle}.");
    //        }
    //    }
    //    else
    //    {
    //        Debug.LogWarning($"Either the start point ({startPoint}) or end point ({endPoint}) was not found in the track network.");
    //    }

    //    return path;
    //}

    private List<Vector2> CalculateTrainPath(Vector2 startPoint, Vector2 endPoint, float startAngle, out float finalEndAngle)
    {
        float endAngle;
        List<Vector2> TilePositions = CalculateTilePath(startPoint, endPoint, startAngle, out endAngle);
        finalEndAngle = endAngle;

        float nextAngle = Mathf.Atan2(TilePositions[1].y - TilePositions[0].y, TilePositions[1].x - TilePositions[0].x) * Mathf.Rad2Deg;
        Vector2 startStationPoint = Vector2.positiveInfinity;

        Vector2 forward = new Vector2(Mathf.Cos(nextAngle * Mathf.Deg2Rad), Mathf.Sin(nextAngle * Mathf.Deg2Rad)).normalized;


        if (TrackManager.Instance.TrackDataMap.TryGetValue(TilePositions[0], out TrackData currentData))
        {
            Vector2 toStationPoint1 = (TilePositions[0] - currentData.startStationpoint1).normalized;

            float dot = Vector2.Dot(forward, toStationPoint1);

            if (dot >= 0)
            {
                Debug.Log("Chose startStationpoint2");
                startStationPoint = currentData.startStationpoint2;
            }
            else
            {
                Debug.Log("Chose startStationpoint1");
                startStationPoint = currentData.startStationpoint1;
            }
        }

        Debug.Log(startStationPoint);

        return CalculateSubPath(TilePositions, startStationPoint);
        //return TilePositions;
    }


    private List<Vector2> CalculateTilePath(Vector2 startPoint, Vector2 endPoint, float startAngle, out float finalEndAngle)
    {
        List<Vector2> path = new List<Vector2>();
        float maxTurnAngle = 90f; // Max turn angle allowed (e.g., prevents sharp 180s or 90+ degree corners)
        float endAngle = 0f; // Default value, will be updated if a path is found

        if (TrackManager.Instance.TrackDataMap.TryGetValue(startPoint, out TrackData startTrackPoint) &&
            TrackManager.Instance.TrackDataMap.TryGetValue(endPoint, out TrackData endTrackPoint) &&
            StationManager.Instance.StationDataMap.TryGetValue(endPoint, out StationData endStationPoint))
        {
            Queue<PathNode> queue = new Queue<PathNode>();

            // HashSet using directed-edges to allow re-visiting simple points from safely different directions
            HashSet<(Vector2, Vector2)> visitedEdges = new HashSet<(Vector2, Vector2)>();

            // Initialize the start with NaN to symbolize the first exit. The *first* turn becomes the reference.
            PathNode startNode = new PathNode { Position = startPoint, EntryAngle = float.NaN, Parent = null };
            queue.Enqueue(startNode);

            PathNode endNode = null;

            while (queue.Count > 0)
            {
                PathNode current = queue.Dequeue();

                if (current.Position == startPoint)
                {
                    current.EntryAngle = startAngle; // Use the provided start angle as the initial reference for turns
                }

                if (current.Position == endPoint)
                {
                    endNode = current;
                    break;
                }

                if (TrackManager.Instance.TrackDataMap.TryGetValue(current.Position, out TrackData currentData))
                {
                    // To replicate the original intent: bypass through nodes that are other stations
                    if (currentData.isStation && current.Position != startPoint && current.Position != endPoint)
                    {
                        continue;
                    }

                    if (currentData.connections != null)
                    {
                        foreach (Vector2 connection in currentData.connections)
                        {
                            Vector2 neighbor = connection;

                            var edge = (current.Position, neighbor);
                            if (visitedEdges.Contains(edge))
                                continue;


                            // Calculate the absolute direction angle to the neighbor
                            float nextAngle = Mathf.Atan2(neighbor.y - current.Position.y, neighbor.x - current.Position.x) * Mathf.Rad2Deg;

                            // If we have an entering angle (meaning we aren't taking the very first move from the station)
                            if (!float.IsNaN(current.EntryAngle))
                            {
                                float angleDiff = Mathf.Abs(Mathf.DeltaAngle(current.EntryAngle, nextAngle));
                                if (angleDiff > maxTurnAngle)
                                {
                                    continue; // This turn is too sharp, skip this path route branch
                                }
                            }

                            visitedEdges.Add(edge);

                            PathNode neighborNode = new PathNode
                            {
                                Position = neighbor,
                                EntryAngle = nextAngle, // Pass this move's angle down as the next requirement
                                Parent = current
                            };
                            endAngle = nextAngle;

                            queue.Enqueue(neighborNode);
                        }
                    }
                    else
                    {
                        Debug.LogWarning($"Track point {current.Position} has no connection data.");
                    }
                }
            }

            if (endNode != null)
            {
                // Reconstruct the path from end to start, then reverse it for the correct forward order
                PathNode step = endNode;
                while (step != null)
                {
                    path.Add(step.Position);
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
        finalEndAngle = endAngle;
        return path;
    }

    private List<Vector2> CalculateSubPath(List<Vector2> TilePositions, Vector2 startStationPoint)
    {
        Vector2 startSubTrackPoint = startStationPoint;
        List<Vector2> finalPath = new List<Vector2>();
        Debug.Log("Calculating sub path for tile positions: " + string.Join(" -> ", TilePositions) + " starting from station point: " + startStationPoint);

        for (int i = 0; i < TilePositions.Count; i++)
        {
            List<Vector2> path = new List<Vector2>();

            if (i == TilePositions.Count - 1)
            {
                // Last tile, ensure we end at the exact station point
                if (TrackManager.Instance.TrackDataMap.TryGetValue(TilePositions[i], out TrackData lastTileTrackPoint))
                {
                    if (lastTileTrackPoint.isStation)
                    {
                        if (lastTileTrackPoint.subTracks.TryGetValue(startSubTrackPoint, out SubTrackData currentData))
                        {
                            path.Add(currentData.connections[0]);
                        }
                    }
                    else
                    {
                        Debug.LogWarning($"Expected last tile {TilePositions[i]} to be a station, but it is not marked as one.");
                    }
                }
                else
                {
                    Debug.LogWarning($"Last tile position ({TilePositions[i]}) was not found in the track network.");
                }
                finalPath.AddRange(path);
                break; // Exit loop after processing the last tile
            }


            if (TrackManager.Instance.TrackDataMap.TryGetValue(TilePositions[i], out TrackData currentTileTrackPoint) &&
                TrackManager.Instance.TrackDataMap.TryGetValue(TilePositions[i+1], out TrackData nextTileTrackPoint))
            {
                Debug.Log($"Calculating sub path from {currentTileTrackPoint.position} to {nextTileTrackPoint.position} starting at {startSubTrackPoint}...");
                Queue<PathNode> queue = new Queue<PathNode>();

                // HashSet using directed-edges to allow re-visiting simple points from safely different directions
                HashSet<(Vector2, Vector2)> visitedEdges = new HashSet<(Vector2, Vector2)>();

                // Initialize the start with NaN to symbolize the first exit. The *first* turn becomes the reference.
                PathNode startNode = new PathNode { Position = startSubTrackPoint, EntryAngle = float.NaN, Parent = null };
                queue.Enqueue(startNode);

                PathNode endNode = null;

                while (queue.Count > 0)
                {
                    PathNode current = queue.Dequeue();

                    foreach(SubTrackData subData in nextTileTrackPoint.subTracks.Values)
                    {
                        float distance = Vector2.Distance(current.Position, subData.position);
                        if (distance < 0.05f)
                        {
                            Debug.Log(current.Position + " == " + subData.position);
                            endNode = current;
                            startSubTrackPoint = subData.position;
                            break;
                        }
                    }

                    if (currentTileTrackPoint.subTracks.TryGetValue(current.Position, out SubTrackData currentData))
                    {
                        if (currentData.connections != null)
                        {
                            foreach (Vector2 connection in currentData.connections)
                            {
                                Debug.Log("Current: " + current.Position + " Connection: " + connection);
                                Vector2 neighbor = connection;

                                var edge = (current.Position, neighbor);
                                if (visitedEdges.Contains(edge))
                                    continue;

                                visitedEdges.Add(edge);

                                PathNode neighborNode = new PathNode
                                {
                                    Position = neighbor,
                                    Parent = current
                                };

                                queue.Enqueue(neighborNode);
                            }
                        }
                        else
                        {
                            Debug.LogWarning($"Track point {current.Position} has no connection data.");
                        }
                    }
                }

                if (endNode != null)
                {
                    // Reconstruct the path from end to start, then reverse it for the correct forward order
                    PathNode step = endNode;
                    while (step != null)
                    {
                        path.Add(step.Position);
                        step = step.Parent;
                    }
                    path.Reverse();
                }
                else
                {
                    Debug.LogWarning($"No sub route found from {currentTileTrackPoint.position} to {nextTileTrackPoint.position}");
                }
            }
            else
            {
                Debug.LogWarning($"Either the start point ({TilePositions[i]}) or end point ({TilePositions[i+1]}) was not found in the track network.");
            }

            finalPath.AddRange(path);
        }
        return finalPath;
    }


    private void OnDrawGizmos()
    {
        if (routes != null)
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
