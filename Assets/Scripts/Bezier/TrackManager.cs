using Unity.VisualScripting;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TrackManager : MonoBehaviour
{
    static public TrackManager instance;


    public Dictionary<Vector2, TrackPointData> trackPoints = new Dictionary<Vector2, TrackPointData>();

    void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        AddTrack(new Vector2(0, 0), new Vector2(5, 0), 0f, false , false);
    }

    public void AddTrack(Vector2 start, Vector2 end, float angle, bool CustomRotation, bool flippedTrack)
    {
        Debug.Log($"Adding track from {start} to {end} with angle {angle}, CustomRotation: {CustomRotation}, flippedTrack: {flippedTrack}");

        // Add the end point to the Dictionary if it doesn't exist
        if (!trackPoints.ContainsKey(end))
        {
            TrackPointData data = new TrackPointData();
            data.connections = new List<Vector2>();
            data.connections.Add(start);
            data.CustomRotation = CustomRotation;
            data.flippedTrack = flippedTrack;
            data.Position = end;
            trackPoints.Add(end, data);
        }
        else
        {
            trackPoints[end].connections.Add(start);
        }

        // Add the start point to the Dictionary if it doesn't exist
        if (!trackPoints.ContainsKey(start))
        {
            TrackPointData data = new TrackPointData();
            data.connections = new List<Vector2>();
            data.Position = start;
            data.angle = 0f;
            data.CustomRotation = false;
            data.flippedTrack = false;
            trackPoints.Add(start, data);
        }
        else
        {
            trackPoints[start].connections.Add(end);
        }

    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        foreach (var trackPoint in trackPoints)
        {
            Vector2 position = trackPoint.Key;
            Gizmos.DrawSphere(position, 0.1f);
            foreach (var connection in trackPoint.Value.connections)
            {
                Gizmos.DrawLine(position, connection);
            }
        }
    }
}
