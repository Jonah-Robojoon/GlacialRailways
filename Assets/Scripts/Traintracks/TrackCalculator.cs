using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEditor.FilePathAttribute;

public class TrackCalculator : MonoBehaviour
{
    public static TrackCalculator Instance;
    public enum Type { straight, diagonal, curve}
    public enum Direction { North, East, South, West }

    private bool flippedCurve = false;

    private void Awake()
    {
        Instance = this;
    }

    public void AddTrack(Vector2 position, TrackData trackData)
    {
        Type type = GetTypeOfTrack(position, trackData);
        float direction = GetDirectionOfTrack(position, trackData, type);
        TrackManager.Instance.AddTrack(position, trackData, type, direction, flippedCurve);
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
        Debug.Log("Track at " + position + " has rotation " + trackData.rotation + " and type " + type + " so direction is " + finalDirection);


        if (type == Type.curve)
        {
            TrackData straightTrack = trackData;
            Vector2 diagnalTrack = position;
            foreach (var connection in trackData.connections)
            {
                TrackData fromData;
                if (TrackManager.Instance.TrackDataMap.TryGetValue(connection, out fromData))
                {
                    if (fromData.rotation == 0 || fromData.rotation == 90 || fromData.rotation == 180 || fromData.rotation == 270)
                    {
                        straightTrack = fromData;
                    }
                    else
                    {
                        straightTrack = TrackManager.Instance.TrackDataMap[trackData.connections[1]];
                    }
                }
            }

            // check if it needs to be flipped
            float straightRotation = straightTrack.rotation;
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

            return (straightTrack.rotation + 270) % 360;
        }


        return finalDirection;
    }
}
