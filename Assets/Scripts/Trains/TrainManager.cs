using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using Unity.VisualScripting;
using System.Linq;

public class TrainManager : MonoBehaviour
{
    public Dictionary<int, TrainData> trainDataMap = new Dictionary<int, TrainData>();

    [SerializeField] private int nextTrainId = -1;

    private void Update()
    {
        if (Keyboard.current.tKey.wasPressedThisFrame)
        {
            for (int i = 0; i < 100; i++)
            {
                AddTrain();
            }   
        }

        MoveTrains();
    }

    private void AddTrain()
    {
        Debug.Log("Adding Train");
        nextTrainId ++;
        TrainData newTrain = new TrainData {ID = nextTrainId};
        List<SubRouteData> SubRoutes = RouteManager.instance.GetRouteForTrain(1);
        Debug.Log($"Retrieved {SubRoutes.Count} sub-routes for new train with ID {newTrain.ID}");
        newTrain.stationQueue = new Queue<stationPath>();
        newTrain.currentstationQueue = new Queue<stationPath>();

        foreach (var subRoute in SubRoutes)
        {
            Queue<Vector2> subTrackQueue = new Queue<Vector2>();
            foreach (var subPoint in subRoute.waypoints)
            {
                subTrackQueue.Enqueue(subPoint);
            }

            stationPath newStationPath = new stationPath
            {
                startStation = subRoute.startStation,
                endStation = subRoute.endStation,
                subTrackQueue = subTrackQueue
            };

            newTrain.stationQueue.Enqueue(newStationPath);
        }

        newTrain.currentPosition = newTrain.stationQueue.Peek().startStation;
        newTrain.currentDestination = newTrain.stationQueue.Peek().startStation;
        newTrain.currentsubTrackQueue = new Queue<Vector2>();
        newTrain.speed = 2f;

        trainDataMap.Add(nextTrainId, newTrain);

        if (trainDataMap.TryGetValue(nextTrainId, out TrainData traindata))
        {
            Debug.Log("made new train with stationQueueCount: " + traindata.stationQueue.Count + "  and subTrackQueue:" + traindata.stationQueue.Peek().subTrackQueue.Count);
        }

        RouteManager.instance.AddTrainToRoute(newTrain.ID, 1);
    }

    private void MoveTrains()
    {
        for (int i = 0; i < trainDataMap.Count; i++)
        {
            if (trainDataMap.TryGetValue(i, out TrainData trainData))
            {
                    if (Vector2.Distance(trainDataMap[i].currentPosition, trainDataMap[i].currentDestination) < 0.05f)
                    {
                        if (trainDataMap[i].currentsubTrackQueue.Count == 0)
                        {
                            if (trainDataMap[i].currentstationQueue.Count == 0)
                            {
                            trainDataMap[i].currentstationQueue = new Queue<stationPath>(
                            trainDataMap[i].stationQueue.Select(sp => new stationPath
                            {
                                startStation = sp.startStation,
                                endStation = sp.endStation,
                                subTrackQueue = new Queue<Vector2>(sp.subTrackQueue)
                            })
                            );
                            }

                            trainDataMap[i].currentsubTrackQueue = trainDataMap[i].currentstationQueue.Dequeue().subTrackQueue;
                        }
                        trainDataMap[i].currentDestination = trainDataMap[i].currentsubTrackQueue.Dequeue();
                    }
                    else if(trainDataMap[i].currentDestination != null)
                    {
                        trainDataMap[i].currentPosition = Vector2.MoveTowards(trainDataMap[i].currentPosition, trainDataMap[i].currentDestination, trainDataMap[i].speed * Time.deltaTime);
                    }
            }
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        foreach (var trainData in trainDataMap.Values)
        {
            Gizmos.DrawSphere(trainData.currentPosition, 0.2f);
        }
    }
}
