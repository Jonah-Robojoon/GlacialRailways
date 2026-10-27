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
        //if (Keyboard.current.tKey.wasPressedThisFrame)
        //{
        //    AddTrain(0);
        //}

        //if (Keyboard.current.gKey.wasPressedThisFrame)
        //{
        //    AddTrain(1);
        //}

        MoveTrains();
    }

    public void AddTrain(int TrackID)
    {
        Debug.Log("Adding Train");
        nextTrainId++;

        TrainData newTrain = new TrainData { ID = nextTrainId };
        newTrain.currentPosition = RouteManager.instance.routes[TrackID].SubRoutes[0].waypoints[0];

        GameObject train = Instantiate(trainPrefab, newTrain.currentPosition, Quaternion.identity);
        trainObjects[nextTrainId] = train;

        newTrain.ID = nextTrainId;
        newTrain.routeID = TrackID;
        newTrain.nextWaypointIndex = 0;
        newTrain.currentSubRouteIndex = 0;
        newTrain.waitingTimeAtStation = 2f;
        newTrain.speed = 0f;


        train.name = nextTrainId.ToString();
        train.GetComponent<Storage>().AddWagons(2, 100, 260);
        newTrain.acceleration = 0.03f;
        newTrain.maxSpeed = 3f;


        trainDataMap.Add(nextTrainId, newTrain);

        RouteManager.instance.AddTrainToRoute(newTrain.ID, TrackID);
    }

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

                // Debug.Log("Train with ID: " + trainDataMap[i].ID + " is taking resources from station.");
                List<ResourceAmount> takeResources = resourceTransportManager.Instance.TakeResourceFromStation(trainDataMap[i].routeID, trainDataMap[i].ID, trainDataMap[i].currentSubRouteIndex);

                foreach (ResourceAmount resource in takeResources)
                {
                    trainObjects[i].GetComponent<Storage>().AddResource(resource);
                }
            }

            RouteManager.instance.routes.TryGetValue(trainDataMap[i].routeID, out RouteData currentRoute);

            if (currentRoute.paused) return;
            

            SubRouteData currentSubroute = currentRoute.SubRoutes[trainDataMap[i].currentSubRouteIndex];
            if (currentSubroute.waypoints[trainDataMap[i].nextWaypointIndex] != null) // then lot of problem
            {
                if (Vector2.Distance(trainDataMap[i].currentPosition, currentSubroute.waypoints[trainDataMap[i].nextWaypointIndex]) < 0.01)
                {
                    if (trainDataMap[i].nextWaypointIndex + 1 >= currentSubroute.waypoints.Count)
                    {
                        // Debug.Log("Train with ID: " + trainDataMap[i].ID + " has arrived at station and is giving resources.");
                        // give items
                        List<ResourceAmount> ResourceGiveAmount = new List<ResourceAmount>();
                        ResourceGiveAmount = trainObjects[i].GetComponent<Storage>().GetAllResources();
                        List<ResourceAmount> givenResources = resourceTransportManager.Instance.GiveResourceToStation(trainDataMap[i].routeID, trainDataMap[i].ID, ResourceGiveAmount, trainDataMap[i].currentSubRouteIndex);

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
                        trainDataMap[i].speed = 0f;
                        return;
                    }
                    trainDataMap[i].nextWaypointIndex++;
                }
                Vector2 nextWaypoint = currentSubroute.waypoints[trainDataMap[i].nextWaypointIndex]; // one a problem 
                trainDataMap[i].currentPosition = Vector2.MoveTowards(trainDataMap[i].currentPosition, nextWaypoint, trainDataMap[i].speed * Time.deltaTime);
                trainDataMap[i].speed = Mathf.Min(trainDataMap[i].speed + trainDataMap[i].acceleration * Time.deltaTime, trainDataMap[i].maxSpeed);
                trainObjects[i].transform.position = trainDataMap[i].currentPosition;
                trainObjects[i].GetComponent<TrainVisual>().SetVisualAngle(GetAngle(trainDataMap[i].currentPosition, nextWaypoint));
                //Debug.Log("Moving train with ID: " + trainDataMap[i].ID + " towards waypoint: " + nextWaypoint);
            }
            else
            {
                Debug.LogError("Next waypoint is null for train ID: " + trainDataMap[i].ID);
            }
        }
    }

    public void UpdateTrainsOnRoute(int routeID)
    {

    }

    private float GetAngle(Vector2 point1, Vector2 point2)
    {
        Vector2 direction = point2 - point1;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        if (angle < 0)
            angle += 360f;

        return angle;
    }
}
