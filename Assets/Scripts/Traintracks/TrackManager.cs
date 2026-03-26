using System.Collections.Generic;
using System.IO;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class TrackManager : MonoBehaviour
{
    [SerializeField] GameObject LineRendererPrefab;

    [SerializeField] GameObject StraightTrackPrefab;
    [SerializeField] GameObject CurvedTrackPrefab;
    [SerializeField] GameObject diagonalTrackPrefab;
    [SerializeField] GameObject diagonalFTrackPrefab;

    [SerializeField] float gridSize = 0.25f;

    public static TrackManager Instance;

    public Dictionary<Vector2, TrackData> TrackDataMap = new Dictionary<Vector2, TrackData>();

    private void Awake()
    {
        Instance = this;
    }

    public void AddTrack(Vector2 position, TrackData trackData, TrackCalculator.Type type, float direction, bool flippedCurve)
    {
        if (!TrackDataMap.ContainsKey(position))
        {
            TrackDataMap.Add(position, trackData);
        }
        else
        {
            TrackDataMap[position] = trackData;
        }
        AddLineSegment(position, trackData.connections[0]);

        PlaceTrackprefab(position, trackData, type, direction, flippedCurve);
    }
    public void RemoveTrack(Vector2 position)
    {
        if (TrackDataMap.ContainsKey(position))
        {
            TrackDataMap.Remove(position);
        }
    }
    public void ChangeTrack(Vector2 position, TrackData trackData)
    {
        if (TrackDataMap.ContainsKey(position))
        {
            TrackDataMap[position] = trackData;
        }
    }
    public TrackData GetTrackData(Vector2 position)
    {
        if (TrackDataMap.TryGetValue(position, out TrackData trackData))
        {
            return trackData;
        }
        return default(TrackData);
    }

    private void AddLineSegment(Vector2 start, Vector2 end)
    {
        LineRenderer lineRenderer = Instantiate(LineRendererPrefab).GetComponent<LineRenderer>();

        lineRenderer.colorGradient = new Gradient
        {
            colorKeys = new GradientColorKey[]
            {
                new GradientColorKey(Color.red, 0f),
                new GradientColorKey(Color.red, 1f)
            },
        };
        lineRenderer.positionCount = 2;
        lineRenderer.SetPosition(0, new Vector3(start.x, start.y, 0));
        lineRenderer.SetPosition(1, new Vector3(end.x, end.y, 0));
    }

    void PlaceTrackprefab(Vector2 position, TrackData trackData, TrackCalculator.Type type, float direction, bool flippedCurve)
    {
        GameObject prefabToInstantiate = null;
        switch (type)
        {
            case TrackCalculator.Type.straight:
                prefabToInstantiate = StraightTrackPrefab;
                break;
            case TrackCalculator.Type.curve:
                prefabToInstantiate = CurvedTrackPrefab;
                break;
            case TrackCalculator.Type.diagonal:
                prefabToInstantiate = diagonalTrackPrefab;
                break;
        }

        if (type == TrackCalculator.Type.curve && flippedCurve)
        {
            prefabToInstantiate = diagonalFTrackPrefab;
        }

        if (prefabToInstantiate != null)
        {
            GameObject trackObject = Instantiate(prefabToInstantiate, new Vector3(position.x, position.y, 0), Quaternion.identity);

            trackObject.transform.rotation = Quaternion.Euler(0, 0, direction);
            
            trackObject.transform.localScale = new Vector3(1, 1, 1) * gridSize;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        foreach (var kvp in TrackDataMap)
        {
            Vector2 position = kvp.Key;
            Gizmos.DrawSphere(new Vector3(position.x, position.y, 0), 0.1f);
        }

    }
}
