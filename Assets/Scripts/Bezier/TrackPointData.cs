using System.Collections.Generic;
using UnityEngine;

public struct TrackPointData
{
    public Vector2 Position;
    public List<TrackConnectionData> Connections;
    public bool IsStation;
}

public struct TrackConnectionData
{
    public Vector2 ConnectedPoint;
    public float Angle;
}
