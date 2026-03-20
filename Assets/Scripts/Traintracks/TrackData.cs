using System.Collections.Generic;
using UnityEngine;

public struct TrackData
{
    public List<Vector2> connections;
    public Dictionary<Vector2, SubTrackData> subTracks;
    public List<SubTrackData> endSubTracks; // most of the time 4
    public float rotation;
}

public struct SubTrackData
{
    public List<Vector2> connections;
    public float rotation;
}

public struct SelectedPoint
{
    public Vector2 position;
    public float rotation;
}
