using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class TrackManager : MonoBehaviour
{
    [SerializeField] bool Debugmode = false;

    [SerializeField] GameObject LineRendererPrefab;

    [SerializeField] GameObject StraightTrackPrefab;
    [SerializeField] GameObject CurvedTrackPrefab;

    [SerializeField] bool DebugMode = false;

    public static TrackManager Instance;

    public Dictionary<Vector2, TrackData> TrackDataMap = new Dictionary<Vector2, TrackData>();

    private void Awake()
    {
        Instance = this;
    }

    public void AddTrack(Vector2 position, TrackData trackData)
    {
        if (StationManager.Instance.StationDataMap.ContainsKey(position) || TrackDataMap.ContainsKey(position) && TrackDataMap[position].isStation)
        {
            TrackDataMap[position].connections.AddRange(trackData.connections);
            TrackDataMap[position].trackObjects.AddRange(trackData.trackObjects);

            if (trackData.connections.Count != 0)
            {
                AddLineSegment(position, trackData.connections[0], 0.03f);
            }
            return;
        }

        if (!TrackDataMap.ContainsKey(position))
        {
            TrackDataMap.Add(position, trackData);
        }
        else
        {
            TrackData newTrackdata = TrackDataMap[position];
            newTrackdata.connections.AddRange(trackData.connections);
            foreach (var subtrack in trackData.subTracks)
            {
                if (!newTrackdata.subTracks.ContainsKey(subtrack.Key))
                {
                    newTrackdata.subTracks.Add(subtrack.Key, subtrack.Value);
                }
                else
                {
                    var existingSubTrack = newTrackdata.subTracks[subtrack.Key];
                    existingSubTrack.connections.AddRange(subtrack.Value.connections);
                    newTrackdata.subTracks[subtrack.Key] = existingSubTrack;
                }
            }

            // check for objects
            bool alreaddyIn = false;
            foreach (TrackObjectData objectData in TrackDataMap[position].trackObjectData)
            {
                if (objectData.flippedCurve == trackData.trackObjectData[0].flippedCurve)
                {
                    if (objectData.rotation == trackData.trackObjectData[0].rotation)
                    {
                        if (objectData.type == trackData.trackObjectData[0].type)
                        {
                            alreaddyIn = true;
                            break;
                        }
                    }
                }
            }
            if (alreaddyIn)
            {
                Destroy(trackData.trackObjects.LastOrDefault());
            }
            else
            {
                newTrackdata.trackObjects.AddRange(trackData.trackObjects);
                newTrackdata.trackObjectData.AddRange(trackData.trackObjectData);
            }

            TrackDataMap[position] = newTrackdata;
        }

        if (trackData.connections.Count != 0)
        {
            AddLineSegment(position, trackData.connections[0], 0.03f);
        }

        foreach (var subTrack in trackData.subTracks)
        {
            foreach (var connection in subTrack.Value.connections)
            {
                AddLineSegment(subTrack.Key, connection, 0.01f);
            }
        }
    }
    public void ConnectTracks(Vector2 position1, Vector2 position2)
    {
        if (TrackDataMap.ContainsKey(position1) && TrackDataMap.ContainsKey(position2))
        {
            TrackDataMap[position1].connections.Add(position2);
            TrackDataMap[position2].connections.Add(position1);
            AddLineSegment(position1, position2, 0.03f);
        }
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

    private void AddLineSegment(Vector2 start, Vector2 end, float lineThickness)
    {
        if (!Debugmode) return;
        LineRenderer lineRenderer = Instantiate(LineRendererPrefab).GetComponent<LineRenderer>();
        lineRenderer.startWidth = lineThickness;

        lineRenderer.colorGradient = new Gradient
        {
            colorKeys = new GradientColorKey[]
            {
                new GradientColorKey(Color.blue, 0f),
                new GradientColorKey(Color.red, 1f)
            },
        };
        lineRenderer.positionCount = 2;
        lineRenderer.SetPosition(0, new Vector3(start.x, start.y, 0));
        lineRenderer.SetPosition(1, new Vector3(end.x, end.y, 0));
    }

    private void OnDrawGizmos()
    {
        if (!DebugMode) return;
        Gizmos.color = Color.red;
        foreach (var kvp in TrackDataMap)
        {
            Vector2 position = kvp.Key;
            Gizmos.DrawSphere(new Vector3(position.x, position.y, 0), 0.02f);

            foreach (var connection in kvp.Value.connections)
            {
                Gizmos.DrawLine(new Vector3(position.x, position.y, 0), new Vector3(connection.x, connection.y, 0));
            }

            foreach (var subTrack in kvp.Value.subTracks)
            {
                foreach (var connection in subTrack.Value.connections)
                {
                    Gizmos.DrawLine(new Vector3(subTrack.Key.x, subTrack.Key.y, 0), new Vector3(connection.x, connection.y, 0));
                }
            }

            foreach (var point in kvp.Value.placePoints)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawSphere(new Vector3(point.position.x, point.position.y, 0), 0.02f);
            }
        }

    }
}
