using Mono.Cecil;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class TrainManager : MonoBehaviour
{
    public Dictionary<int, TrainData> trainDataMap = new Dictionary<int, TrainData>();
    private Dictionary<int, GameObject> trainObjects = new Dictionary<int, GameObject>();

    [SerializeField] private int nextTrainId = -1;
    [SerializeField] private GameObject trainPrefab;

    public static TrainManager instance;

    //void Awake()
    //{
    //    if (instance == null)
    //    {
    //        instance = this;
    //    }
    //    else
    //    {
    //        Destroy(gameObject);
    //    }
    //}

    //private void Update()
    //{
    //    if (Keyboard.current.tKey.wasPressedThisFrame)
    //    {
    //        AddTrain(0);
    //    }

    //    if (Keyboard.current.gKey.wasPressedThisFrame)
    //    {
    //        AddTrain(1);
    //    }

    //    MoveTrains();
    //}

    //private void AddTrain(int TrackID)
    //{
    //    Debug.Log("Adding Train");
    //    nextTrainId++;

    //    TrainData newTrain = new TrainData { ID = nextTrainId };
    //    GameObject train = Instantiate(trainPrefab, newTrain.currentPosition, Quaternion.identity);
    //    train.GetComponent<Storage>().addResourceSlots(5);
    //    train.name = nextTrainId.ToString();
    //    trainObjects[nextTrainId] = train;

    //    newTrain.maxSpeed = 2f;
    //    newTrain.ID = nextTrainId;
    //    newTrain.routeID = TrackID;
    //    newTrain.acceleration = 0.3f;

    //    trainDataMap.Add(nextTrainId, newTrain);

    //    UpdateTrainPath(nextTrainId, TrackID);

    //    RouteManager.instance.AddTrainToRoute(newTrain.ID, TrackID);
    //}

    //private float GetRemainingDistanceToStation(TrainData trainData)
    //{
    //    float distance = Vector2.Distance(trainData.currentPosition, trainData.currentDestination);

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

    //private void MoveTrains()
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

    //private void UpdateTrainPath(int trainID, int routeID)
    //{
    //    Debug.Log("Adding Train with ID: " + trainID + "  and route IF: " + routeID);
    //    TrainData existingTrain = trainDataMap[trainID];
    //    TrainData newTrain = new TrainData { ID = trainID };
    //    List<SubRouteData> SubRoutes = RouteManager.instance.GetRouteForTrain(routeID);
    //    newTrain.stationQueue = new Queue<stationPath>();
    //    newTrain.currentstationQueue = new Queue<stationPath>();

    //    foreach (var subRoute in SubRoutes)
    //    {
    //        Queue<Vector2> subTrackQueue = new Queue<Vector2>();
    //        foreach (var subPoint in subRoute.waypoints)
    //        {
    //            subTrackQueue.Enqueue(subPoint);
    //        }

    //        stationPath newStationPath = new stationPath
    //        {
    //            startStation = subRoute.startStation,
    //            endStation = subRoute.endStation,
    //            subTrackQueue = subTrackQueue
    //        };

    //        newTrain.stationQueue.Enqueue(newStationPath);
    //    }

    //    newTrain.currentPosition = newTrain.stationQueue.Peek().startStation;
    //    newTrain.currentDestination = newTrain.stationQueue.Peek().startStation;
    //    newTrain.currentsubTrackQueue = new Queue<Vector2>();
    //    newTrain.maxSpeed = existingTrain.maxSpeed;
    //    newTrain.ID = existingTrain.ID;
    //    newTrain.routeID = routeID;
    //    newTrain.acceleration = existingTrain.acceleration;

    //    trainDataMap[trainID] = newTrain;

    //    if (trainDataMap.TryGetValue(nextTrainId, out TrainData traindata))
    //    {
    //        Debug.Log("made new train with stationQueueCount: " + traindata.stationQueue.Count + "  and subTrackQueue:" + traindata.stationQueue.Peek().subTrackQueue.Count);
    //    }
    //}

    public void UpdateTrainsOnRoute(int routeID)
    {
        // Use .ToList() to create a copy of the values to safely iterate while modifying the dictionary
        foreach (var trainData in trainDataMap.Values.ToList())
        {
            Debug.Log("Checking train with ID: " + trainData.ID + "  and route IF: " + trainData.routeID);
            if (trainData.routeID == routeID)
            {
                //UpdateTrainPath(trainData.ID, routeID);
            }
        }
    }

    //void OnDrawGizmos()
    //{
    //    Gizmos.color = Color.red;
    //    foreach (var trainData in trainDataMap.Values)
    //    {
    //        Gizmos.DrawSphere(trainData.currentPosition, 0.1f);
    //    }
    //}

    //void TakeItemsFromStation(int i)
    //{
    //    int currentStationIndex = trainDataMap[i].stationQueue.Count - trainDataMap[i].currentstationQueue.Count;
    //    List<ResourceAmount> ResourceTakeAmount = RouteManager.instance.GetResourceToTake(trainDataMap[i].routeID, currentStationIndex);

    //    Vector2 arrivedStation = trainDataMap[i].stationQueue.Peek().endStation;
    //    StationManager.Instance.Stations.TryGetValue(arrivedStation, out Station stationData);
    //    StationProcesser stationScript = stationData.gameObject.GetComponent<StationProcesser>();

    //    foreach (ResourceAmount resource in ResourceTakeAmount)
    //    {
    //        int Take = 0;
    //        int maxTake = 0;

    //        RouteManager.instance.routes.TryGetValue(trainDataMap[i].routeID, out RouteData route);
    //        foreach (SubRouteData subRoute in route.SubRoutes)
    //        {
    //            foreach (ResourceAmount newResourece in subRoute.resourceTake)
    //            {
    //                if (newResourece.resource == resource.resource)
    //                {
    //                    maxTake += newResourece.amount;
    //                    int gave = GiveGhostItemsToStation(resource, subRoute.endStation);
    //                    Take += gave;
    //                }
    //            }
    //        }
    //    }
    //}

    //void GiveItemsFromStation(int i)
    //{

    //}

    //int GiveGhostItemsToStation(ResourceAmount ResourceGiveAmount, Vector2 station)
    //{
    //    StationManager.Instance.Stations.TryGetValue(station, out Station stationData);
    //    StationProcesser stationScript = stationData.gameObject.GetComponent<StationProcesser>();

    //    int amount = stationScript._ghostStorage.HasEmptySpace(ResourceGiveAmount.resource);
    //    stationScript._ghostStorage.AddResource(ResourceGiveAmount.resource, Mathf.Min(amount, ResourceGiveAmount.amount));
    //}

    //void TakeGhostItemsfromStation(int i)
    //{
    //    int currentStationIndex = trainDataMap[i].stationQueue.Count - trainDataMap[i].currentstationQueue.Count;
    //    List<ResourceAmount> ResourceTakeAmount = RouteManager.instance.GetResourceToTake(trainDataMap[i].routeID, currentStationIndex);

    //    Vector2 arrivedStation = trainDataMap[i].stationQueue.Peek().endStation;
    //    StationManager.Instance.Stations.TryGetValue(arrivedStation, out Station stationData);
    //    StationProcesser stationScript = stationData.gameObject.GetComponent<StationProcesser>();

    //    foreach (var resource in ResourceTakeAmount)
    //    {
    //        int amount = stationScript._ghostStorage.GetResourceAmount(resource.resource);
    //        stationScript._ghostStorage.RemoveTrainResource(resource.resource, Mathf.Min(amount, resource.amount));
    //    }
    //}

}
