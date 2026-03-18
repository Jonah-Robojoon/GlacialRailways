using NUnit;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEditor.MemoryProfiler;
using UnityEngine;

public class TrackManager : MonoBehaviour
{
    [SerializeField] private LineRenderer lineRendererPrefab;
    private List<LineRenderer> lineRenderers = new List<LineRenderer>();
    private int stationCounter = 0;

    static public TrackManager instance;

    private BezierCalculator bezierCalculator;


    public Dictionary<Vector2, TrackPointData> trackPoints = new Dictionary<Vector2, TrackPointData>();
    public Dictionary<Vector2, StationPointData> stationPoints = new Dictionary<Vector2, StationPointData>();

    void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        bezierCalculator = BezierCalculator.instance;

        TrackPointData testStart = new TrackPointData
        {
            Position = new Vector2(-1.9f, -2),
            Connections = new List<TrackConnectionData>(),
            IsStation = true,
        };

        TrackPointData testEnd = new TrackPointData
        {
            Position = new Vector2(0.3f, 0),
            Connections = new List<TrackConnectionData>(),
            IsStation = true,
        };

        AddStation(testStart.Position, "Station A");
        AddStation(testEnd.Position, "Station B");
    }

    public void AddTrack(TrackPointData start, TrackPointData end)
    {
        // Add the end point to the Dictionary if it doesn't exist
        if (!trackPoints.ContainsKey(end.Position))
        {
            trackPoints.Add(end.Position, end);
        }
        else
        {
            trackPoints[end.Position].Connections.Add(new TrackConnectionData { ConnectedPoint = start.Position, Angle = 0f});
        }

        // Add the start point to the Dictionary if it doesn't exist
        if (!trackPoints.ContainsKey(start.Position))
        {
            Debug.LogWarning("Start point does not exist in trackPoints dictionary. Will spawn start for now");
            trackPoints.Add(start.Position, start);
        }
        else
        {
            trackPoints[start.Position].Connections.Add(new TrackConnectionData { ConnectedPoint = end.Position, Angle = 0f});
        }
        UpdateTrackLines();
    }

    public void AddStation(Vector2 position, string stationName)
    {
        if (!stationPoints.ContainsKey(position))
        {
            stationCounter++;
            StationPointData data = new StationPointData();
            data.Position = position;
            data.StationID = stationCounter;
            data.Angle = 0f; // Default angle, can be set based on track direction later
            stationPoints.Add(position, data);


            TrackPointData trackData = new TrackPointData();
            trackData.Position = position;
            trackData.Connections = new List<TrackConnectionData>();
            trackData.IsStation = true;
            trackPoints.Add(position, trackData);
        }
    }

    private void UpdateTrackLines()
    {
        // Clear previous line renderers
        foreach (var lr in lineRenderers)
        {
            if (lr != null) Destroy(lr.gameObject);
        }
        lineRenderers.Clear();

        // Draw each connection as a separate line
        foreach (var trackPoint in trackPoints)
        {
            Vector2 position = trackPoint.Key;
            foreach (var connection in trackPoint.Value.Connections)
            {
                // Instantiate a new LineRenderer for each connection
                LineRenderer lr = Instantiate(lineRendererPrefab, transform);
                lr.positionCount = 2;
                lr.SetPosition(0, new Vector3(position.x, position.y, 0));
                lr.SetPosition(1, new Vector3(connection.ConnectedPoint.x, connection.ConnectedPoint.y, 0));
                lineRenderers.Add(lr);
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        foreach (var trackPoint in trackPoints)
        {
            if (trackPoint.Value.IsStation)
            {
                Gizmos.color = Color.blue;
            }
            else
            {
                Gizmos.color = Color.red;
            }


            Vector2 position = trackPoint.Key;
            Gizmos.DrawSphere(position, 0.1f);
            foreach (var connection in trackPoint.Value.Connections)
            {
                Gizmos.DrawLine(position, connection.ConnectedPoint);
            }
        }
    }
}
