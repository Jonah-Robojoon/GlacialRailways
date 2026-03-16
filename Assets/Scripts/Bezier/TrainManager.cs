using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class TrainManager : MonoBehaviour
{
    public Dictionary<int, RouteData> RouteData = new Dictionary<int, RouteData>();

    private TrackManager trackManager;
    private RouteData testRoute;
    private int routeIDCounter = 0;
    private int trainIDCounter = 0;


    void Start()
    {
        trackManager = TrackManager.instance;
    }

    void Update()
    {
        if (Keyboard.current.tKey.wasPressedThisFrame)
        {
            for (int i = 0; i < 100; i++)
            {
                TrainData newTrain = new TrainData
                {
                    TrainID = trainIDCounter++,
                    CurrentPosition = new Vector2(-1.9f, -2), // Starting at Station A
                    Speed = 2f
                };

                AddTrainToRoute(1, newTrain);
            }
        }


            if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            AddRoute(new List<Vector2>
            {
                new Vector2(-1.9f, -2), // Station A
                new Vector2(0.3f, 0),    // Station B
                new Vector2(-1.9f, -2) // Station A return please
            });


            TrainData newTrain = new TrainData
            {
                TrainID = trainIDCounter++,
                CurrentPosition = new Vector2(-1.9f, -2), // Starting at Station A
                Speed = 3f
            };

            AddTrainToRoute(1, newTrain);
        }

        MoveTrainsAlongRoute();
        //DebugLogRoute();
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
            StartStation = StartionPoints[0],
            EndStation = StartionPoints[StartionPoints.Count - 1],

            Trains = new List<TrainData>(),
            Routeways = new List<PathData>()
        };

        for (int i = 0; i < StartionPoints.Count - 1; i++)
        {
            newRoute.Routeways.Add(new PathData
            {
                StartStation = StartionPoints[i],
                EndStation = StartionPoints[i + 1],
                PathPoints = CalculateTrainPath(StartionPoints[i], StartionPoints[i + 1])
            });
        }

        RouteData.Add(routeIDCounter, newRoute);
    }

    void AddTrainToRoute(int routeID, TrainData train)
    {
        // Initialize the train's path points based on the first routeway
        if (RouteData[routeID].Routeways.Count > 0)
        {
            train.NextStationPosition = RouteData[routeID].Routeways[0].EndStation;
            train.CurrentPathPointsLeft = new List<Vector2>(RouteData[routeID].Routeways[0].PathPoints);
        }
        RouteData[routeID].Trains.Add(train);
    }

    private List<Vector2> CalculateTrainPath(Vector2 startPoint, Vector2 endPoint)
    {
        List<Vector2> path = new List<Vector2>();

        if (trackManager.trackPoints.TryGetValue(startPoint, out TrackPointData startTrackPoint) &&
            trackManager.trackPoints.TryGetValue(endPoint, out TrackPointData endTrackPoint))
        {

            Queue<Vector2> queue = new Queue<Vector2>();
            HashSet<Vector2> visited = new HashSet<Vector2>();
            Dictionary<Vector2, Vector2> cameFrom = new Dictionary<Vector2, Vector2>();

            queue.Enqueue(startPoint);
            visited.Add(startPoint);

            bool found = false;

            while (queue.Count > 0)
            {
                Vector2 current = queue.Dequeue();

                if (current == endPoint)
                {
                    found = true;
                    break;
                }

                if (trackManager.trackPoints.TryGetValue(current, out TrackPointData currentData))
                {
                    // To replicate the original intent: bypass through nodes that are other stations
                    if (currentData.IsStation && current != startPoint && current != endPoint)
                    {
                        continue;
                    }

                    if (currentData.Connections != null)
                    {
                        foreach (TrackConnectionData connection in currentData.Connections)
                        {
                            Vector2 neighbor = connection.ConnectedPoint;

                            if (visited.Contains(neighbor))
                                continue;

                            queue.Enqueue(neighbor);
                            visited.Add(neighbor);
                            cameFrom[neighbor] = current;
                        }
                    }
                    else
                    {
                        Debug.LogWarning($"Track point {current} has no connection data.");
                    }
                }
            }

            if (found)
            {
                // Reconstruct the path from end to start, then reverse it for the correct forward order
                Vector2 step = endPoint;
                while (step != startPoint)
                {
                    path.Add(step);
                    step = cameFrom[step];
                }
                path.Add(startPoint);
                path.Reverse();
            }
            else
            {
                Debug.LogWarning($"No route found from {startPoint} to {endPoint}.");
            }
        }
        else
        {
            Debug.LogWarning($"Either the start point ({startPoint}) or end point ({endPoint}) was not found in the track network.");
        }

        return path;
    }

    void MoveTrainsAlongRoute()
    {
        if (RouteData.Count == 0)
        {
            Debug.LogWarning("No routes available for trains to move along.");
        }


        foreach (var route in RouteData)
        {
            if (route.Value.Trains.Count == 0)
            {
                Debug.LogWarning($"Route {route.Key} has no trains to move.");
                continue;
            }

            for (int i = 0; i < route.Value.Trains.Count; i++)
            {
                var train = route.Value.Trains[i];

                if (train.CurrentPosition == train.NextStationPosition)
                {

                    for (int a = 0; a < route.Value.Routeways.Count; a++)
                    {
                        if (route.Value.Routeways[a].StartStation == train.NextStationPosition)
                        {

                            if (train.CurrentPosition == route.Value.EndStation)
                            {
                                // loop back to the first station
                                train.NextStationPosition = route.Value.Routeways[0].EndStation;
                                train.CurrentPathPointsLeft = new List<Vector2>(route.Value.Routeways[0].PathPoints);
                                route.Value.Trains[i] = train;
                            }
                            else
                            {
                                train.NextStationPosition = route.Value.Routeways[a].EndStation;
                                train.CurrentPathPointsLeft = new List<Vector2>(route.Value.Routeways[a].PathPoints);
                                route.Value.Trains[i] = train;
                            }
                        }
                    }
                }
                else if (train.CurrentPathPointsLeft != null && train.CurrentPathPointsLeft.Count > 0)
                {

                    Vector2 nextPoint = train.CurrentPathPointsLeft[0];
                    Vector2 direction = (nextPoint - train.CurrentPosition).normalized;
                    float step = train.Speed * Time.deltaTime;
                    if (Vector2.Distance(train.CurrentPosition, nextPoint) <= step)
                    {
                        train.CurrentPosition = nextPoint;
                        train.CurrentPathPointsLeft.RemoveAt(0);
                    }
                    else
                    {
                        train.CurrentPosition += direction * step;
                    }
                } else
                {
                    Debug.LogWarning($"Train {train.TrainID} has no path points left to move towards {train.NextStationPosition}.");
                }

                route.Value.Trains[i] = train;
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        foreach (var route in RouteData)
        {
            for (int i = 0; i < route.Value.Trains.Count; i++)
            {
                var train = route.Value.Trains[i];
                Gizmos.DrawSphere(train.CurrentPosition, 0.1f);
            }
        }
    }
}
