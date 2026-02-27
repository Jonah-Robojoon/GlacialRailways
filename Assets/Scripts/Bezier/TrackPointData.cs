using System.Collections.Generic;
using UnityEngine;

public struct TrackPointData
{
    public Vector2 Position;
    public List<Vector2> connections;
    public float angle;
    public bool flippedTrack;
    public bool CustomRotation;
}
