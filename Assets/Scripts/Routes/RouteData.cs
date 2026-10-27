using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public struct RouteData
{
    public string name;

    public int StorageCapacity;
    public int amountOfTrains;

    public int ID;
    public List<SubRouteData> SubRoutes;
    public List<int> TrainIDs;
    public bool paused;
}

public struct SubRouteData
{
    public List<Vector2> waypoints;
    public Vector2 startStation;
    public Vector2 endStation;

    //public int targetStationID;

    public List<ResourceAmount> resourceTake; // start Startion
    public List<ResourceAmount> resourceGive; // end Station

    public float startExitAngle;
    public float endEntryAngle;
}