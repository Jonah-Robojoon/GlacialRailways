using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public struct RouteData
{
    public Vector2 StartStation;
    public Vector2 EndStation;

    public List<TrainData> Trains;
    public List<PathData> Routeways;
}

public struct TrainData
{
    public int TrainID;
    public float Speed;
    public Vector2 CurrentPosition;
    public List<PathData> RouteStations;

    public Vector2 NextStationPosition;
    public List<Vector2> CurrentPathPointsLeft;
}

public struct PathData
{
    public Vector2 StartStation;
    public Vector2 EndStation;
    public List<Vector2> PathPoints;
}
