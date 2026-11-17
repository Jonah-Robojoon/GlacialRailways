using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class TrackManager : MonoBehaviour
{
    [SerializeField] bool Debugmode = false;
    [SerializeField] private GameObject trackArtPrefab;

    [SerializeField] private List<Sprite> trackArtBase;
    [SerializeField] private List<Sprite> trackArtRail;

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

    public void AddTrackPiece(Vector2 position, TrackData trackData)
    {
        trackData = TrackCalculator.Instance.CalculateTrackData(trackData);
        bool alreadyExists = false;

        if (TrackDataMap.ContainsKey(position))
        {
            TrackData newTrackdata = TrackDataMap[position];

            foreach (int dirNumber in trackData.connectionPoints)
            {
                if (!newTrackdata.connectionPoints.Contains(dirNumber))
                {
                    newTrackdata.connectionPoints.Add(dirNumber);
                }
            }

            foreach (var subPoint in trackData.subPoints)
            {
                Debug.Log($"Processing subPoint at {subPoint.Key} with connections: {string.Join(", ", subPoint.Value.connections)}");

                float distance = Vector2.Distance(subPoint.Key, newTrackdata.position);

                if (!newTrackdata.subPoints.ContainsKey(subPoint.Key))
                {
                    newTrackdata.subPoints.Add(subPoint.Key, subPoint.Value);
                    Debug.Log($"Adding new subPoint at {subPoint.Key} with connections: {string.Join(", ", subPoint.Value.connections)}");
                }
                else
                {
                    Debug.Log($"SubPoint at {subPoint.Key} already exists. Merging connections.");
                    alreadyExists = false;
                    foreach (Vector2 connection in newTrackdata.subPoints[subPoint.Key].connections)
                    {
                        if (connection == subPoint.Value.connections[0])
                        {
                            alreadyExists = true;
                            break;
                        }
                    }
                    if (!alreadyExists)
                    {
                        newTrackdata.subPoints[subPoint.Key].connections.AddRange(subPoint.Value.connections);
                    }
                }
            }

            if (!TrackDataMap[position].types.Contains(trackData.types[0]))
            {
                GameObject trackObject = Instantiate(trackArtPrefab, new Vector3(trackData.position.x, trackData.position.y, 0), Quaternion.identity);
                trackObject.transform.Find("Base").GetComponent<SpriteRenderer>().sprite = trackArtBase[(int)trackData.types[0]];
                trackObject.transform.Find("Rail").GetComponent<SpriteRenderer>().sprite = trackArtRail[(int)trackData.types[0]];
                newTrackdata.sprites.Add(trackObject);
            }

            TrackDataMap[position] = newTrackdata;
        }
        else
        {
            GridManager.instance.GetTileData(GridManager.instance.grid.WorldToCell(trackData.position)).trackOccupied = true;
            RemoveCityVuilding(GridManager.instance.grid.WorldToCell(trackData.position));

            GameObject trackObject = Instantiate(trackArtPrefab, new Vector3(trackData.position.x, trackData.position.y, 0), Quaternion.identity);
            trackObject.transform.Find("Base").GetComponent<SpriteRenderer>().sprite = trackArtBase[(int)trackData.types[0]];
            trackObject.transform.Find("Rail").GetComponent<SpriteRenderer>().sprite = trackArtRail[(int)trackData.types[0]];
            trackData.sprites = new List<GameObject>();
            trackData.sprites.Add(trackObject);
            TrackDataMap.Add(position, trackData);
        }
    }

    private void RemoveCityVuilding(Vector3Int tilePosition0)
    {
        CityManager.instance.RemoveBuildingTile(tilePosition0);
    }

    public void AddTrack(Vector2 position, TrackData trackData)
    {
        //if (StationManager.Instance.StationDataMap.ContainsKey(position) || TrackDataMap.ContainsKey(position) && TrackDataMap[position].isStation)
        //{
        //    TrackDataMap[position].connections.AddRange(trackData.connections);
        //    TrackDataMap[position].trackObjects.AddRange(trackData.trackObjects);

        //    if (trackData.connections.Count != 0)
        //    {
        //        AddLineSegment(position, trackData.connections[0], 0.03f);
        //    }
        //    return;
        //}

        //if (!TrackDataMap.ContainsKey(position))
        //{
        //    TrackDataMap.Add(position, trackData);
        //}
        //else
        //{
        //    TrackData newTrackdata = TrackDataMap[position];
        //    newTrackdata.connections.AddRange(trackData.connections);
        //    foreach (var subtrack in trackData.subTracks)
        //    {
        //        if (!newTrackdata.subTracks.ContainsKey(subtrack.Key))
        //        {
        //            newTrackdata.subTracks.Add(subtrack.Key, subtrack.Value);
        //        }
        //        else
        //        {
        //            var existingSubTrack = newTrackdata.subTracks[subtrack.Key];
        //            existingSubTrack.connections.AddRange(subtrack.Value.connections);
        //            newTrackdata.subTracks[subtrack.Key] = existingSubTrack;
        //        }
        //    }

        //    // check for objects
        //    bool alreaddyIn = false;
        //    foreach (TrackObjectData objectData in TrackDataMap[position].trackObjectData)
        //    {
        //        if (objectData.flippedCurve == trackData.trackObjectData[0].flippedCurve)
        //        {
        //            if (objectData.rotation == trackData.trackObjectData[0].rotation)
        //            {
        //                if (objectData.type == trackData.trackObjectData[0].type)
        //                {
        //                    alreaddyIn = true;
        //                    break;
        //                }
        //            }
        //        }
        //    }
        //    if (alreaddyIn)
        //    {
        //        Destroy(trackData.trackObjects.LastOrDefault());
        //    }
        //    else
        //    {
        //        newTrackdata.trackObjects.AddRange(trackData.trackObjects);
        //        newTrackdata.trackObjectData.AddRange(trackData.trackObjectData);
        //    }

        //    TrackDataMap[position] = newTrackdata;
        //}

        //if (trackData.connections.Count != 0)
        //{
        //    AddLineSegment(position, trackData.connections[0], 0.03f);
        //}

        //foreach (var subTrack in trackData.subTracks)
        //{
        //    foreach (var connection in subTrack.Value.connections)
        //    {
        //        AddLineSegment(subTrack.Key, connection, 0.01f);
        //    }
        //}
    }
    public void ConnectTracks(Vector2 position1, Vector2 position2)
    {
        //if (TrackDataMap.ContainsKey(position1) && TrackDataMap.ContainsKey(position2))
        //{
        //    TrackDataMap[position1].connections.Add(position2);
        //    TrackDataMap[position2].connections.Add(position1);
        //    AddLineSegment(position1, position2, 0.03f);
        //}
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

    public Vector2 DirNumberToTilePos(Vector2 pos, int number)
    {
        return pos + DirNumberToDir(number) * 0.5f;
    }
    public Vector2 DirNumberToDir(int number)
    {
        switch (number)
        {
            case 0:
                return Vector2.up;
            case 1:
                return new Vector2(1f, 1);
            case 2:
                return Vector2.right;
            case 3:
                return new Vector2(1f, -1f);
            case 4:
                return Vector2.down;
            case 5:
                return new Vector2(-1f, -1f);
            case 6:
                return Vector2.left;
            case 7:
                return new Vector2(-1f, 1f);
            default:
                return Vector2.zero;
        }
    }

    private void OnDrawGizmos()
    {
        if (!DebugMode) return;
        Gizmos.color = Color.red;
        foreach (var kvp in TrackDataMap)
        {
            Gizmos.color = Color.red;
            Vector2 position = kvp.Key;
            Gizmos.DrawSphere(new Vector3(position.x, position.y, 0), 0.02f);

            // draw connections between subpoints
            Gizmos.color = Color.purple;
            foreach (var subPoints in kvp.Value.subPoints)
            {
                foreach (var connection in subPoints.Value.connections)
                {
                    Gizmos.DrawLine(new Vector3(subPoints.Key.x, subPoints.Key.y, 0), new Vector3(connection.x, connection.y, 0));
                }
            }

            // draw connections between tiles
            Gizmos.color = Color.red;

            //for (int i = 0; i < kvp.Value.connections.Length; i++)
            //{
            //    int fromConnectionIndex = kvp.Value.connections[i];
            //    Vector2 fromConnectionDir = DirNumberToNormalizedDir(fromConnectionIndex);
            //    for (int j = 0; j < 8; j++)
            //    {
            //        if ((kvp.Value.connections[i] & (1 << j)) != 0)
            //        {
            //            Vector2 toConnectionDir = DirNumberToNormalizedDir(i);
            //            Gizmos.DrawLine(new Vector3(fromConnectionDir.x, fromConnectionDir.y, 0), new Vector3(toConnectionDir.x, toConnectionDir.y, 0));
            //        }
            //    }
            //}
        }

    }
}
