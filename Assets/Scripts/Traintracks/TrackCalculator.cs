using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class TrackCalculator : MonoBehaviour
{
    public static TrackCalculator Instance;
    public enum Type { straight, diagonal, curve}

    [Header("Track Prefabs")]
    [SerializeField] GameObject StraightTrackPrefab;
    [SerializeField] GameObject CurvedTrackPrefab;
    [SerializeField] GameObject diagonalTrackPrefab;
    [SerializeField] GameObject diagonalFTrackPrefab;

    [Header("Grid Size")]
    [SerializeField] float gridSize = 0.25f;

    private bool flippedCurve = false;
    private TrackData fromData = default;

    private void Awake()
    {
        Instance = this;
    }

    public void AddTrack(Vector2 position, TrackData trackData)
    {

        Debug.Log("Adding track at " + position + " with connections: " + string.Join(", ", trackData.connections) + " and rotation: " + trackData.rotation);

        Type type = GetTypeOfTrack(position, trackData);
        float direction = GetDirectionOfTrack(position, trackData, type);
        trackData = GetNewTrackData(position, trackData, type, direction);
        TrackManager.Instance.AddTrack(position, trackData);
    }

    Type GetTypeOfTrack(Vector2 position, TrackData trackData)
    {
        
        if (trackData.connections.Count == 2)
        {
            // check if its a curve
            if ((trackData.connections[0] - trackData.connections[1]).magnitude > 1.2f)
            {
                return Type.diagonal;

            }

            // check if its diagonal
            if ((trackData.connections[0] - trackData.connections[1]).magnitude > 1.1f)
            {
                return Type.curve;
            }

            //check if its straight
            if ((trackData.connections[0] - trackData.connections[1]).magnitude > 0.9f)
            {
                return Type.straight;
            }
            else
            {
                Debug.LogError("Track has 2 connections but they are too close together, cant determine type");
            }
        }
        else
        {
            Debug.LogError("Track has more than 2 connections, cant determine type");
        }

        return Type.straight;
    }

    float GetDirectionOfTrack(Vector2 position, TrackData trackData, Type type)
    {
        float finalDirection = 0;
        if (type != Type.curve)
        {
            finalDirection = (trackData.rotation + 90) % 360;
        }

        if (type == Type.diagonal)
        {
            finalDirection = (finalDirection + 135) % 360;
        }


        if (type == Type.curve)
        {
            TrackData straightTrack = trackData;
            Vector2 diagnalTrack = position;

            if (fromData.connections != null)
            {
                if (fromData.rotation == 0 || fromData.rotation == 90 || fromData.rotation == 180 || fromData.rotation == -180 || fromData.rotation == -90)
                {
                    straightTrack = fromData;
                    diagnalTrack = trackData.connections[1];
                }
                else
                {
                    float angle = GetAngleBetweenPoints(position, trackData.connections[1]);

                    angle = (angle + 180) % 360;

                    straightTrack = new TrackData
                    {
                        position = trackData.position,
                        rotation = angle,
                    };

                    diagnalTrack = trackData.connections[0];
                }
            }

            // check if it needs to be flipped
            float straightRotation = straightTrack.rotation;

            straightRotation = (straightRotation + -90) % 360;

            Vector2 straightPosition = straightTrack.position;

            Vector2 forward = new Vector2(Mathf.Cos(straightRotation * Mathf.Deg2Rad), Mathf.Sin(straightRotation * Mathf.Deg2Rad)).normalized;
            Vector2 toDiagnal = (diagnalTrack - straightPosition).normalized;

            float dot = Vector2.Dot(forward, toDiagnal);

            if (dot >= 0)
            {
                flippedCurve = true;
            }
            else
            {
                flippedCurve = false;
            }

            fromData = trackData;
            return (straightTrack.rotation + 270) % 360;
        }

        fromData = trackData;

        return finalDirection;
    }

    TrackData GetNewTrackData(Vector2 position, TrackData trackData, Type type, float direction)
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

        trackData = new TrackData
        {
            position = position,
            connections = trackData.connections,
            rotation = trackData.rotation,
            isStation = trackData.isStation,
            subTracks = new Dictionary<Vector2, SubTrackData>(),
        };

        if (prefabToInstantiate != null)
        {
            GameObject trackObject = Instantiate(prefabToInstantiate, new Vector3(position.x, position.y, 0), Quaternion.identity);
            trackObject.transform.rotation = Quaternion.Euler(0, 0, direction);
            trackObject.transform.localScale = new Vector3(1, 1, 1) * gridSize;

            Debug.Log("Instantiated track prefab at " + position + " with rotation " + direction);

            foreach (Transform child in trackObject.transform)
            {
                if (child.gameObject.name == "trackPoint" || child.gameObject.name == "endpoint" || child.gameObject.name == "startpoint")
                {
                    PrefabTrainPointData prefabScript = child.GetComponent<PrefabTrainPointData>();
                    Debug.Log("Adding subtrack at " + child.position + " with rotation " + child.rotation.eulerAngles.z);

                    List<Vector2> connections = new List<Vector2>();


                    foreach (var connection in prefabScript.connections)
                    {
                        connections.Add(connection.position);
                    }

                    trackData.subTracks.Add(child.position, new SubTrackData
                    {
                        connections = connections,
                        rotation = child.rotation.eulerAngles.z,
                    });
                }
            }
            Destroy(trackObject);
        }

        return trackData;
    }

    private float GetAngleBetweenPoints(Vector2 from, Vector2 to)
    {
        Vector2 direction = to - from;
        return Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
    }
}
