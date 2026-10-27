using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class TrackCalculator : MonoBehaviour
{
    public static TrackCalculator Instance;
    public enum Type { straight, straight2, diagonal, diagonal2, curve, curve2, curve3, curve4, curvef, curvef2, curvef3, curvef4, none}

    [Header("Track Prefabs")]

    [SerializeField] private List<GameObject> trackPrefabs;
    //[SerializeField] GameObject StraightTrackPrefab;
    //[SerializeField] GameObject CurvedTrackPrefab;
    //[SerializeField] GameObject diagonalTrackPrefab;
    //[SerializeField] GameObject CurvedFTrackPrefab;

    //[SerializeField] GameObject stationStraightTrackPrefab;
    //[SerializeField] GameObject stationDiagonalTrackPrefab;

    [Header("Track ART Prefabs")]
    public GameObject StraightArtTrackPrefab;
    public GameObject CurvedArtTrackPrefab;
    public GameObject diagonaArtlTrackPrefab;
    public GameObject CurvedArtFTrackPrefab;

    [Header("Grid Size")]
    public float gridSize = 0.25f;

    private bool flippedCurve = false;
    private TrackData fromData = default;

    private void Awake()
    {
        Instance = this;
    }

    public TrackData CalculateTrackData(TrackData trackData)
    {
        Type type = GetTrackType(trackData);
        trackData.types = new List<Type> { type };
        Debug.Log($"Calculated track type: {type} for track at position: {trackData.position}");
        trackData = CalculateSubPoints(trackData);

        trackData.connections = new byte[8];
        trackData = Connect(trackData.connectionPoints[0], trackData.connectionPoints[1], trackData);

        return trackData;
    }

    TrackData Connect(int a, int b, TrackData trackData)
    {
        trackData.connections[a] |= (byte)(1 << b);
        trackData.connections[b] |= (byte)(1 << a);
        return trackData;
    }

    private Type GetTrackType(TrackData trackData)
    {
        int connection1 = trackData.connectionPoints[0];
        int connection2 = trackData.connectionPoints[1];

        Debug.Log($"Calculating track type for track at position: {trackData.position} with connections: {connection1} and {connection2}");

        //701
        //6#2
        //543

        if (connection1 == 0 && connection2 == 4 || connection1 == 4 && connection2 == 0) return Type.straight;
        if (connection1 == 2 && connection2 == 6 || connection1 == 6 && connection2 == 2) return Type.straight2;

        if (connection1 == 3 && connection2 == 7 || connection1 == 7 && connection2 == 3) return Type.diagonal;
        if (connection1 == 1 && connection2 == 5 || connection1 == 5 && connection2 == 1) return Type.diagonal2;

        if (connection1 == 4 && connection2 == 7 || connection1 == 7 && connection2 == 4) return Type.curve;
        if (connection1 == 6 && connection2 == 1 || connection1 == 1 && connection2 == 6) return Type.curve2;
        if (connection1 == 0 && connection2 == 3 || connection1 == 3 && connection2 == 0) return Type.curve3;
        if (connection1 == 2 && connection2 == 5 || connection1 == 5 && connection2 == 2) return Type.curve4;

        if (connection1 == 4 && connection2 == 1 || connection1 == 1 && connection2 == 4) return Type.curvef;
        if (connection1 == 6 && connection2 == 3 || connection1 == 3 && connection2 == 6) return Type.curvef2;
        if (connection1 == 0 && connection2 == 5 || connection1 == 5 && connection2 == 0) return Type.curvef3;
        if (connection1 == 2 && connection2 == 7 || connection1 == 7 && connection2 == 2) return Type.curvef4;

        return Type.none; // No direction
    }

    private TrackData CalculateSubPoints(TrackData trackData)
    {
        //GameObject trackObject = trackPrefabs[(int)trackData.types[0]];
        GameObject trackObject = Instantiate(trackPrefabs[(int)trackData.types[0]], new Vector3(trackData.position.x, trackData.position.y, 0), Quaternion.identity);
        trackData.subPoints = new Dictionary<Vector2, subPointData>();

        if (trackObject != null)
        {
            trackObject.transform.localScale = new Vector3(1, 1, 1) * gridSize;

            foreach (Transform child in trackObject.transform)
            {
                if (child.gameObject.name == "trackPoint" || child.gameObject.name == "endpoint" || child.gameObject.name == "startpoint" || child.gameObject.name == "endpointStation" || child.gameObject.name == "startpointStation")
                {
                    PrefabTrainPointData prefabScript = child.GetComponent<PrefabTrainPointData>();

                    List<Vector2> connections = new List<Vector2>();


                    foreach (var connection in prefabScript.connections)
                    {
                        connections.Add(connection.position);
                    }

                    trackData.subPoints.Add(child.position, new subPointData
                    {
                        position = child.position,
                        connections = connections,
                        dirNumber = prefabScript.pointRotationNumber,
                    });
                }

                //if (child.gameObject.name == "startpointStation")
                //{
                //    if (trackData.startStationpoint1 == Vector2.zero)
                //    {
                //        Debug.Log("setting start station point 1 to " + child.position);
                //        trackData.startStationpoint1 = child.position;
                //    }
                //    else
                //    {
                //        Debug.Log("setting start station point 2 to " + child.position);
                //        trackData.startStationpoint2 = child.position;
                //    }
                //}

                if (child.gameObject.name == "placePoint")
                {
                    SelectedPoint point = new SelectedPoint() { position = child.position, rotation = child.rotation.eulerAngles.z };

                    if (trackData.placePoints == null)
                    {
                        trackData.placePoints = new List<SelectedPoint>();
                    }
                    trackData.placePoints.Add(point);
                }
            }
        }
        Destroy(trackObject);
        return trackData;
    }

    //Type GetTypeOfTrack(Vector2 position, TrackData trackData)
    //{

    //    if (trackData.connectionPoints.Count == 2)
    //    {
    //        // check if its a curve
    //        if ((trackData.connections[0] - trackData.connections[1]).magnitude > 1.2f)
    //        {
    //            return Type.diagonal;

    //        }

    //        // check if its diagonal
    //        if ((trackData.connections[0] - trackData.connections[1]).magnitude > 1.1f)
    //        {
    //            return Type.curve;
    //        }

    //        //check if its straight
    //        if ((trackData.connections[0] - trackData.connections[1]).magnitude > 0.9f)
    //        {
    //            return Type.straight;
    //        }
    //        else
    //        {
    //            Debug.LogError("Track has 2 connections but they are too close together, cant determine type");
    //        }
    //    }
    //    else if (trackData.connectionPoints.Count == 1)
    //    {
    //        int roundedRotation = Mathf.RoundToInt(trackData.rotation);
    //        if (roundedRotation == 45 || roundedRotation == 135 || roundedRotation == 225 || roundedRotation == 315 || roundedRotation == -45 || roundedRotation == -135 || roundedRotation == -225 || roundedRotation == -315)
    //        {
    //            return Type.diagonal;
    //        }
    //        else
    //        {
    //            Debug.Log(trackData.rotation);
    //            return Type.straight;
    //        }
    //    }
    //    else
    //    {
    //        Debug.LogError("Track has more than 2 connections, cant determine type");
    //    }

    //    return Type.straight;
    //}

    //float GetDirectionOfTrack(Vector2 position, TrackData trackData, Type type)
    //{
    //    float finalDirection = 0;
    //    if (type != Type.curve)
    //    {
    //        finalDirection = (trackData.rotation + 90) % 360;
    //    }

    //    if (type == Type.diagonal)
    //    {
    //        finalDirection = (finalDirection + 135) % 360;
    //    }


    //    if (type == Type.curve)
    //    {
    //        TrackData straightTrack = trackData;
    //        Vector2 diagnalTrack = position;

    //        if (fromData.connections != null)
    //        {
    //            if (fromData.rotation == 0 || fromData.rotation == 90 || fromData.rotation == 180 || fromData.rotation == -180 || fromData.rotation == -90)
    //            {
    //                straightTrack = fromData;
    //                diagnalTrack = trackData.connections[1];
    //            }
    //            else
    //            {
    //                float angle = GetAngleBetweenPoints(position, trackData.connections[1]);

    //                angle = (angle + 180) % 360;

    //                straightTrack = new TrackData
    //                {
    //                    position = trackData.position,
    //                    rotation = angle,
    //                };

    //                diagnalTrack = trackData.connections[0];
    //            }
    //        }

    //        // check if it needs to be flipped
    //        float straightRotation = straightTrack.rotation;

    //        straightRotation = (straightRotation + -90) % 360;

    //        Vector2 straightPosition = straightTrack.position;

    //        Vector2 forward = new Vector2(Mathf.Cos(straightRotation * Mathf.Deg2Rad), Mathf.Sin(straightRotation * Mathf.Deg2Rad)).normalized;
    //        Vector2 toDiagnal = (diagnalTrack - straightPosition).normalized;

    //        float dot = Vector2.Dot(forward, toDiagnal);

    //        if (dot >= 0)
    //        {
    //            flippedCurve = true;
    //        }
    //        else
    //        {
    //            flippedCurve = false;
    //        }

    //        fromData = trackData;
    //        return (straightTrack.rotation + 270) % 360;
    //    }

    //    fromData = trackData;

    //    return finalDirection;
    //}

    //public TrackData GetNewTrackData(Vector2 position, TrackData trackData, Type type, float direction)
    //{
    //    GameObject prefabToInstantiate = null;
    //    GameObject artPrefabToInstantiate = null;
    //    switch (type)
    //    {
    //        case TrackCalculator.Type.straight:
    //            prefabToInstantiate = StraightTrackPrefab;
    //            artPrefabToInstantiate = StraightArtTrackPrefab;
    //            break;
    //        case TrackCalculator.Type.curve:
    //            prefabToInstantiate = CurvedTrackPrefab;
    //            artPrefabToInstantiate = CurvedArtTrackPrefab;
    //            break;
    //        case TrackCalculator.Type.diagonal:
    //            prefabToInstantiate = diagonalTrackPrefab;
    //            artPrefabToInstantiate = diagonaArtlTrackPrefab;
    //            break;
    //        case TrackCalculator.Type.stationDiagnal:
    //            prefabToInstantiate = stationDiagonalTrackPrefab;
    //            artPrefabToInstantiate = CurvedArtFTrackPrefab;
    //            break;
    //        case TrackCalculator.Type.stationStraight:
    //            prefabToInstantiate = stationStraightTrackPrefab;
    //            artPrefabToInstantiate = StraightArtTrackPrefab;
    //            break;
    //    }

    //    if (type == TrackCalculator.Type.curve && flippedCurve)
    //    {
    //        prefabToInstantiate = CurvedFTrackPrefab;
    //    }

    //    trackData = new TrackData
    //    {
    //        position = position,
    //        connections = trackData.connections,
    //        rotation = trackData.rotation,
    //        isStation = trackData.isStation,
    //        subTracks = new Dictionary<Vector2, SubTrackData>(),
    //        placePoints = new List<SelectedPoint>()
    //    };

    //    if (prefabToInstantiate != null)
    //    {
    //        GameObject trackObject = Instantiate(prefabToInstantiate, new Vector3(position.x, position.y, 0), Quaternion.identity);
    //        if (artPrefabToInstantiate != null)
    //        {
    //            GameObject artTrackobject = Instantiate(artPrefabToInstantiate, new Vector3(position.x, position.y, 0), Quaternion.identity);
    //            artTrackobject.transform.rotation = Quaternion.Euler(0, 0, direction);
    //            if (type == Type.curve && flippedCurve)
    //            {
    //                artTrackobject.transform.localScale = new Vector3(-1, 1, 1) * gridSize * 2;
    //            }
    //            else
    //            {
    //                artTrackobject.transform.localScale = new Vector3(1, 1, 1) * gridSize * 2;
    //            }
    //            if (trackData.trackObjects == null)
    //            {
    //                trackData.trackObjects = new List<GameObject>();
    //            }
    //            trackData.trackObjects.Add(artTrackobject);
    //            trackData.trackTier = 0;

    //            if (trackData.trackObjectData == null)
    //            {
    //                trackData.trackObjectData = new List<TrackObjectData>();
    //            }

    //            trackData.trackObjectData.Add(new TrackObjectData
    //            {
    //                flippedCurve = flippedCurve,
    //                rotation = direction,
    //                type = type
    //            });
    //        }

    //        trackObject.transform.rotation = Quaternion.Euler(0, 0, direction);
    //        trackObject.transform.localScale = new Vector3(1, 1, 1) * gridSize;

    //        foreach (Transform child in trackObject.transform)
    //        {
    //            if (child.gameObject.name == "trackPoint" || child.gameObject.name == "endpoint" || child.gameObject.name == "startpoint" || child.gameObject.name == "endpointStation" || child.gameObject.name == "startpointStation")
    //            {
    //                PrefabTrainPointData prefabScript = child.GetComponent<PrefabTrainPointData>();

    //                List<Vector2> connections = new List<Vector2>();


    //                foreach (var connection in prefabScript.connections)
    //                {
    //                    connections.Add(connection.position);
    //                }

    //                trackData.subTracks.Add(child.position, new SubTrackData
    //                {
    //                    position = child.position,
    //                    connections = connections,
    //                    rotation = child.rotation.eulerAngles.z,
    //                });
    //            }

    //            if (child.gameObject.name == "startpointStation")
    //            {
    //                if (trackData.startStationpoint1 == Vector2.zero)
    //                {
    //                    Debug.Log("setting start station point 1 to " + child.position);
    //                    trackData.startStationpoint1 = child.position;
    //                }
    //                else
    //                {
    //                    Debug.Log("setting start station point 2 to " + child.position);
    //                    trackData.startStationpoint2 = child.position;
    //                }
    //            }

    //            if (child.gameObject.name == "placePoint")
    //            {
    //                SelectedPoint point = new SelectedPoint() { position = child.position, rotation = child.rotation.eulerAngles.z };

    //                if (trackData.placePoints == null)
    //                {
    //                    trackData.placePoints = new List<SelectedPoint>();
    //                }
    //                trackData.placePoints.Add(point);
    //            }
    //        }
    //        Destroy(trackObject);
    //    }

    //    return trackData;
    //}

    //private float GetAngleBetweenPoints(Vector2 from, Vector2 to)
    //{
    //    Vector2 direction = to - from;
    //    return Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
    //}
}
