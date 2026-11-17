using System;
using System.Collections.Generic;
using UnityEngine;


public struct TrackData
{
    public Vector2 position;
    public List<int> connectionPoints; // List of points where entry and exit of the track is possible 
    public byte[] connections; // Array of 8 bytes representing the connections of each connectionPoint: 1 << 2, 1 << 4
    public List<SelectedPoint> placePoints;  // List Of Snaping Points on tracks    ----  !!!!could be removed if trackbuilder could avrage out the 2 positions and use the middle.
    public Dictionary<Vector2, subPointData> subPoints; // List of points needed for pathfinding for train.
    public List<TrackCalculator.Type> types; // Type of track (straight, curve, etc.)
    public List<GameObject> sprites; // List of sprites for the track, used for rendering and visual representation.

    // initialize fields
    public TrackData(Vector2 position, List<int> connectionPoints, Dictionary<Vector2, subPointData> subPoints, List<SelectedPoint> placePoints, List<TrackCalculator.Type> types, List<GameObject> sprites)
    {
        this.position = position;
        this.connectionPoints = connectionPoints;
        this.connections = new byte[8];
        this.subPoints = subPoints;
        this.placePoints = placePoints;
        this.types = types;
        this.sprites = sprites;
    }
}
public struct subPointData
{
    public Vector2 position;
    public int dirNumber;
    public List<Vector2> connections;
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
