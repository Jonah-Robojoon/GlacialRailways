using UnityEngine;

public class TrainData
{
    public int ID;
    public Vector2 currentPosition;
    public int routeID;

    public float speed;
    public float maxSpeed;
    public float acceleration;

    public float waitingTimeAtStation;

    int RouteIndex;
    int SubRouteIndex;
}
