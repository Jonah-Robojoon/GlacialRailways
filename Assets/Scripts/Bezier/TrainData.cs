using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public struct RouteData
{
    public List<TrainData> Trains;
    public List<RouteData> Routeways;
}

public struct TrainData
{
    public int TrainID;
    public float Speed;
    public List<PathData> RouteStations;
}

public struct PathData
{
    public Vector2 StartStation;
    public Vector2 EndStation;
    public List<Vector2> PathPoints;
}
