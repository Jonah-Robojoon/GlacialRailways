using Mono.Cecil;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class TrainManager : MonoBehaviour
{
    public Dictionary<int, TrainData> trainDataMap = new Dictionary<int, TrainData>();
    public Dictionary<int, GameObject> trainObjects = new Dictionary<int, GameObject>();

    [SerializeField] private int nextTrainId = -1;
    [SerializeField] private GameObject trainPrefab;

    public static TrainManager instance;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if (Keyboard.current.tKey.wasPressedThisFrame)
        {
            AddTrain(0);
        }

        if (Keyboard.current.gKey.wasPressedThisFrame)
        {
            AddTrain(1);
        }

        MoveTrains();
    }

    private void AddTrain(int TrackID)
    {
        Debug.Log("Adding Train");
        nextTrainId++;

        TrainData newTrain = new TrainData { ID = nextTrainId };
        GameObject train = Instantiate(trainPrefab, newTrain.currentPosition, Quaternion.identity);
        train.GetComponent<Storage>().AddWagons(3,100,260);
        train.name = nextTrainId.ToString();
        trainObjects[nextTrainId] = train;

        newTrain.maxSpeed = 2f;
        newTrain.ID = nextTrainId;
        newTrain.routeID = TrackID;
        newTrain.acceleration = 0.3f;
        newTrain.nextWaypointIndex = 0;
        newTrain.currentSubRouteIndex = 0;
        newTrain.waitingTimeAtStation = 2f;
        newTrain.currentPosition = RouteManager.instance.routes[TrackID].SubRoutes[0].waypoints[0];
        newTrain.speed = 0.7f;

        trainDataMap.Add(nextTrainId, newTrain);

        RouteManager.instance.AddTrainToRoute(newTrain.ID, TrackID);
    }

    //private float GetRemainingDistanceToStation(TrainData trainData)
    //{
    //    float distance = Vector2.Distance(trainData.currentPosition, trainData.nextWaypointIndex);

    //    if (trainData.currentsubTrackQueue != null && trainData.currentsubTrackQueue.Count > 0)
    //    {
    //        Vector2 previousPoint = trainData.currentDestination;
    //        foreach (var point in trainData.currentsubTrackQueue)
    //        {
    //            distance += Vector2.Distance(previousPoint, point);
    //            previousPoint = point;
    //        }
    //    }
    //    return distance;
    //}

    //private void MoveTraaaaaains()
    //{
    //    for (int i = 0; i < trainDataMap.Count; i++)
    //    {
    //        if (trainDataMap.TryGetValue(i, out TrainData trainData))
    //        {
    //            if (trainData.waitingTimeAtStation > 0)
    //            {
    //                trainData.waitingTimeAtStation -= Time.deltaTime;
    //                continue;
    //            }
    //            else
    //            {
    //                trainData.waitingTimeAtStation = -20f;
    //            }

    //            if (trainData.waitingTimeAtStation == -20)
    //            {
    //                // leaving station
    //            }

    //            float brakingDistance = 3.0f;
    //            float remainingDistance = GetRemainingDistanceToStation(trainDataMap[i]);

    //            if (remainingDistance < brakingDistance)
    //            {
    //                float targetSpeed = Mathf.Max(0.2f, trainDataMap[i].maxSpeed * (remainingDistance / brakingDistance));

    //                if (trainDataMap[i].speed > targetSpeed)
    //                {
    //                    trainDataMap[i].speed -= trainDataMap[i].acceleration * Time.deltaTime;
    //                    trainDataMap[i].speed = Mathf.Max(trainDataMap[i].speed, targetSpeed);
    //                }
    //            }
    //            else if (trainDataMap[i].speed < trainDataMap[i].maxSpeed)
    //            {
    //                float speedRatio = trainDataMap[i].speed / trainDataMap[i].maxSpeed;
    //                float rampUpFactor = Mathf.Lerp(0.1f, 1.0f, speedRatio);
    //                float dynamicAcceleration = trainDataMap[i].acceleration * rampUpFactor;

    //                trainDataMap[i].speed += dynamicAcceleration * Time.deltaTime;

    //                trainDataMap[i].speed = Mathf.Min(trainDataMap[i].speed, trainDataMap[i].maxSpeed);
    //            }
    //            else
    //            {
    //                trainDataMap[i].speed = trainDataMap[i].maxSpeed;
    //            }

    //            Debug.Log("Moving train with ID: " + trainData.ID + "  and route IF: " + trainData.routeID);

    //            if (Vector2.Distance(trainDataMap[i].currentPosition, trainDataMap[i].currentDestination) < 0.05f)
    //            {
    //                if (trainDataMap[i].currentsubTrackQueue.Count == 0)
    //                {
    //                    trainDataMap[i].waitingTimeAtStation = 3f;
    //                    trainDataMap[i].speed = 0f;

    //                    // arrived at station!

    //                    TakeItemsFromStation(i);


    //                    if (trainDataMap[i].currentstationQueue.Count == 0)
    //                    {
    //                        trainDataMap[i].currentstationQueue = new Queue<stationPath>(
    //                        trainDataMap[i].stationQueue.Select(sp => new stationPath
    //                        {
    //                            startStation = sp.startStation,
    //                            endStation = sp.endStation,
    //                            subTrackQueue = new Queue<Vector2>(sp.subTrackQueue)
    //                        })
    //                        );

    //                        // take from ghost storage
    //                        List<ResourceAmount> ResourceTakeAmount = new List<ResourceAmount>();
    //                        ResourceTakeAmount = RouteManager.instance.GetResourceToTake(trainDataMap[i].routeID, trainDataMap[i].stationQueue.Peek().endStation);

    //                        List<ResourceAmount> ResourceGetAmount = new List<ResourceAmount>();
    //                        ResourceGetAmount = RouteManager.instance.GetResourceToGive(trainDataMap[i].routeID, trainDataMap[i].stationQueue.Peek().endStation);

    //                        foreach (var resource in ResourceTakeAmount)
    //                        {
    //                            TakeGhostItemsfromStation(i, resource.resource, resource.amount);
    //                        }

    //                        foreach (var resource in ResourceGetAmount)
    //                        {
    //                            GiveGhostItemsToStation(i, resource.resource, resource.amount);
    //                        }
    //                    }

    //                    trainDataMap[i].currentsubTrackQueue = trainDataMap[i].currentstationQueue.Dequeue().subTrackQueue;
    //                }
    //                trainDataMap[i].currentDestination = trainDataMap[i].currentsubTrackQueue.Dequeue();
    //            }
    //            else if (trainDataMap[i].currentDestination != null)
    //            {
    //                trainDataMap[i].currentPosition = Vector2.MoveTowards(trainDataMap[i].currentPosition, trainDataMap[i].currentDestination, trainDataMap[i].speed * Time.deltaTime);
    //                trainObjects[i].transform.position = trainDataMap[i].currentPosition;
    //            }
    //        }
    //    }
    //}

    private void MoveTrains()
    {
        for (int i = 0; i < trainDataMap.Count; i++)
        {
            if (trainDataMap[i].waitingTimeAtStation > 0)
            {
                trainDataMap[i].waitingTimeAtStation -= Time.deltaTime;
                continue;
            } else if (trainDataMap[i].waitingTimeAtStation != -70f)
            {
                trainDataMap[i].waitingTimeAtStation = -20f;
            }

            if (trainDataMap[i].waitingTimeAtStation == -20f)
            {
                trainDataMap[i].waitingTimeAtStation = -70f;
                // take from station

                Debug.Log("Train with ID: " + trainDataMap[i].ID + " is taking resources from station.");
                List<ResourceAmount> takeResources = resourceTransportManager.Instance.TakeResourceFromStation(trainDataMap[i].routeID, trainDataMap[i].ID, trainDataMap[i].currentSubRouteIndex);

                //foreach (ResourceAmount resource in takeResources)
                //{
                //    trainObjects[i].GetComponent<Storage>().AddResource(resource);
                //}
            }

            RouteManager.instance.routes.TryGetValue(trainDataMap[i].routeID, out RouteData currentRoute);
            SubRouteData currentSubroute = currentRoute.SubRoutes[trainDataMap[i].currentSubRouteIndex];
            if (currentSubroute.waypoints[trainDataMap[i].nextWaypointIndex] != null) // then lot of problem
            {
                if (Vector2.Distance(trainDataMap[i].currentPosition, currentSubroute.waypoints[trainDataMap[i].nextWaypointIndex]) < 0.01)
                {
                    if (trainDataMap[i].nextWaypointIndex + 1 >= currentSubroute.waypoints.Count)
                    {
                        Debug.Log("Train with ID: " + trainDataMap[i].ID + " has arrived at station and is giving resources.");
                        // give items
                        List<ResourceAmount> ResourceGiveAmount = new List<ResourceAmount>();
                        ResourceGiveAmount = trainObjects[i].GetComponent<Storage>().GetAllResources();
                        List<ResourceAmount> givenResources = resourceTransportManager.Instance.GiveResourceToStation(trainDataMap[i].routeID, ResourceGiveAmount, trainDataMap[i].currentSubRouteIndex);

                        foreach (ResourceAmount resource in givenResources)
                        {
                            trainObjects[i].GetComponent<Storage>().RemoveResource(resource);
                        }
                        // next subrouteGetAllResources
                        if (trainDataMap[i].currentSubRouteIndex + 1 >= currentRoute.SubRoutes.Count)
                        {
                            trainDataMap[i].currentSubRouteIndex = 0;
                        }
                        else
                        {
                            trainDataMap[i].currentSubRouteIndex++;
                        }
                        trainDataMap[i].nextWaypointIndex = 0;
                        trainDataMap[i].waitingTimeAtStation = 3f;
                        return;
                    }
                    trainDataMap[i].nextWaypointIndex++;
                }
                Vector2 nextWaypoint = currentSubroute.waypoints[trainDataMap[i].nextWaypointIndex]; // one a problem 
                trainDataMap[i].currentPosition = Vector2.MoveTowards(trainDataMap[i].currentPosition, nextWaypoint, trainDataMap[i].speed * Time.deltaTime);
                trainObjects[i].transform.position = trainDataMap[i].currentPosition;
                Debug.Log("Moving train with ID: " + trainDataMap[i].ID + " towards waypoint: " + nextWaypoint);
            }
            else
            {
                Debug.LogError("Next waypoint is null for train ID: " + trainDataMap[i].ID);
            }
        }
    }

    public void UpdateTrainsOnRoute(int routeID)
    {
        //// Use .ToList() to create a copy of the values to safely iterate while modifying the dictionary
        //foreach (var trainData in trainDataMap.Values.ToList())
        //{
        //    Debug.Log("Checking train with ID: " + trainData.ID + "  and route IF: " + trainData.routeID);
        //    if (trainData.routeID == routeID)
        //    {
        //        UpdateTrainPath(trainData.ID, routeID);
        //    }
        //}
    }

    //void OnDrawGizmos()
    //{
    //    Gizmos.color = Color.red;
    //    foreach (var trainData in trainDataMap.Values)
    //    {
    //        Gizmos.DrawSphere(trainData.currentPosition, 0.1f);
    //    }
    //}
}
