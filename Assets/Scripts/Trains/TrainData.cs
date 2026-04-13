using System.Collections.Generic;
using UnityEngine;

public struct TrainData
{
    public int ID;
    public Vector2 currentPosition;
    public List<Vector2> currentRoute;
    public List<SubRouteData> SubRoutes;
}
