using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public struct RouteData
{
    public string name;
    public int ID;
    public List<SubRouteData> SubRoutes;
    public List<int> TrainIDs;

    Dictionary<int, Transportorder> TransportOrder;
}

public struct SubRouteData
{
    public List<Vector2> waypoints;
    public Vector2 startStation;
    public Vector2 endStation;

    //public int targetStationID;

    public List<ResourceAmount> resourceTake;
    public List<ResourceAmount> resourceGive;

    public float startExitAngle;
    public float endEntryAngle;
}
public class Transportorder
{

}