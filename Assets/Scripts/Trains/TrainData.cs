using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public class TrainData
{
    public int ID;
    public Vector2 currentPosition;
    public Vector2 currentDestination;
    public Queue<Vector2> currentsubTrackQueue;
    public Queue<stationPath> currentstationQueue;
    public Queue<stationPath> stationQueue;
    public int routeID;

    public float speed;
    public float maxSpeed;
    public float acceleration;

    public float waitingTimeAtStation;
}

public class stationPath
{
    public Vector2 startStation;
    public Vector2 endStation;
    public Queue<Vector2> subTrackQueue;
}
