using System;
using System.Collections.Generic;
using UnityEngine;

public struct TrackData
{
    public Vector2 position;
    public List<Vector2> connections;
    public List<SelectedPoint> placePoints;
    public Dictionary<Vector2, SubTrackData> subTracks; // use key as position
    public float rotation;
    public bool isStation;

    public Vector2 startStationpoint1;
    public Vector2 startStationpoint2;

    public List<GameObject> trackObjects;
    public List<TrackObjectData> trackObjectData;

    public TrackVariant trackVariant;
    public int trackTier;
}

public enum TrackVariant
{
    blueprint,
    normal,
    bridge,
    tunnel,
}

public struct SubTrackData
{
    public Vector2 position;
    public List<Vector2> connections;
    public float rotation;
}
public struct TrackObjectData
{
    public bool flippedCurve;
    public float rotation;
    public TrackCalculator.Type type;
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
