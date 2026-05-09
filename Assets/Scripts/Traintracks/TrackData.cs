using System.Collections.Generic;
using UnityEngine;

public struct TrackData
{
    public Vector2 position;
    public List<Vector2> connections;
    public Dictionary<Vector2, SubTrackData> subTracks; // use key as position
    public Dictionary<Vector2, TrackData> tracks; // use key as startpoint
    public List<SubTrackData> endSubTracks; // most of the time 4
    public float rotation;
    public bool isStation;

    public Vector2 startStationpoint1;
    public Vector2 startStationpoint2;

    public GameObject trackObject;
}

public struct SubTrackData
{
    public Vector2 position;
    public List<Vector2> connections;
    public float rotation;
}

public struct Tacklines
{
    public List<Vector2> points;
    public Vector2 startPoint;
    public Vector2 endPoint;
    public float rotation;
}

public struct SelectedPoint
{
    public Vector2 position;
    public float rotation;
}
