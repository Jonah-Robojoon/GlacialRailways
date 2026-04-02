using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class RouteManager : MonoBehaviour
{
    // testing
    [SerializeField] private List<Vector2> stationList;

    public Dictionary<int, RouteData> routes = new Dictionary<int, RouteData>();

    private int routeIDCounter = 0;


    private void Update()
    {
        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            AddRoute(stationList);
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

        for (int i = 0; i < StartionPoints.Count - 1; i++)
        {
            newRoute.SubRoutes.Add(new SubRouteData
            {
                startStation = StartionPoints[i],
                endStation = StartionPoints[i + 1],
                //waypoints = CalculateTrainPath(StartionPoints[i], StartionPoints[i + 1])
            });
        }

        routes.Add(routeIDCounter, newRoute);
    }

    //private List<Vector2> CalculateTrainPath(Vector2 startPoint, Vector2 endPoint)
    //{
    //    List<Vector2> path = new List<Vector2>();
    //    float maxTurnAngle = 90f; // Max turn angle allowed (e.g., prevents sharp 180s or 90+ degree corners)

    //    if (TrackManager.Instance.TrackDataMap.TryGetValue(startPoint, out TrackData startTrackPoint) &&
    //        TrackManager.Instance.TrackDataMap.TryGetValue(endPoint, out TrackData endTrackPoint) &&
    //        TrackManager.stationPoints.TryGetValue(endPoint, out TrackData endStationPoint))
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
    //                current.EntryAngle = endStationPoint.Angle; // Use the station's exit angle as the initial reference for turns
    //            }

    //            if (current.Position == endPoint)
    //            {
    //                endNode = current;
    //                break;
    //            }

    //            if (trackManager.trackPoints.TryGetValue(current.Position, out TrackPointData currentData))
    //            {
    //                // To replicate the original intent: bypass through nodes that are other stations
    //                if (currentData.IsStation && current.Position != startPoint && current.Position != endPoint)
    //                {
    //                    continue;
    //                }

    //                if (currentData.Connections != null)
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
}
