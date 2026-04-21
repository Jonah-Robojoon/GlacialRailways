using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public struct RouteData
{
    public int ID;
    public List<SubRouteData> SubRoutes;
    public List<int> TrainIDs;
}

public struct SubRouteData
{
    public List<Vector2> waypoints;
    public Vector2 startStation;
    public Vector2 endStation;

    public float startExitAngle;
    public float endEntryAngle;
}


public struct RouteInfoData
{
    public Vector2 station;
    public float exitAngle;
}
