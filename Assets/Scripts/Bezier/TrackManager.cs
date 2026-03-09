using Unity.VisualScripting;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TrackManager : MonoBehaviour
{
    [SerializeField] private LineRenderer lineRendererPrefab;
    private List<LineRenderer> lineRenderers = new List<LineRenderer>();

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
            Position = new Vector2(0, 0),
            Connections = new List<TrackConnectionData>(),
            IsStation = false,
        };
        testStart.Connections.Add(new TrackConnectionData
        {
            ConnectedPoint = new Vector2(2, 0),
            Angle = 0f,
        });

        TrackPointData testEnd = new TrackPointData
        {
            Position = new Vector2(2, 0),
            Connections = new List<TrackConnectionData>(),
            IsStation = false,
        };
        testEnd.Connections.Add(new TrackConnectionData
        {
            ConnectedPoint = new Vector2(0, 0),
            Angle = 0f,
        });


        AddTrack(testStart, testEnd);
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

    private void AddStation(Vector2 position, string stationName)
    {
        if (!stationPoints.ContainsKey(position))
        {
            StationPointData data = new StationPointData();
            data.Position = position;
            stationPoints.Add(position, data);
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
            Vector2 position = trackPoint.Key;
            Gizmos.DrawSphere(position, 0.1f);
            foreach (var connection in trackPoint.Value.Connections)
            {
                Gizmos.DrawLine(position, connection.ConnectedPoint);
            }
        }
    }
}
