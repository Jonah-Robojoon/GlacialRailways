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
        AddTrack(new Vector2(0, 0), new Vector2(5, 0), 0f);
    }

    public void AddTrack(Vector2 start, Vector2 end, float angle)
    {

        // Add the end point to the Dictionary if it doesn't exist
        if (!trackPoints.ContainsKey(end))
        {
                TrackPointData data = new TrackPointData();
                data.connections = new List<Vector2>();
                data.connections.Add(start);
                data.Position = end;
                data.angle = angle;
                data.isStation = false;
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
            data.connections.Add(end);
            data.Position = start;
            data.angle = 0f;
            data.isStation = false;
            trackPoints.Add(start, data);
        }
        else
        {
            trackPoints[start].connections.Add(end);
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
            foreach (var connection in trackPoint.Value.connections)
            {
                // Instantiate a new LineRenderer for each connection
                LineRenderer lr = Instantiate(lineRendererPrefab, transform);
                lr.positionCount = 2;
                lr.SetPosition(0, new Vector3(position.x, position.y, 0));
                lr.SetPosition(1, new Vector3(connection.x, connection.y, 0));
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
            foreach (var connection in trackPoint.Value.connections)
            {
                Gizmos.DrawLine(position, connection);
            }
        }
    }
}
