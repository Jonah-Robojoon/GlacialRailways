using NUnit;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR.Haptics;
using UnityEngine.Rendering;

public class TrackBuildManager : MonoBehaviour
{
    [SerializeField] private LineRenderer lineRenderer;

    [SerializeField] private InputAction leftClickAction;
    [SerializeField] private InputAction rightClickAction;
    [SerializeField] private InputAction FAction;
    [SerializeField] private InputAction ShiftAction;

    [SerializeField] private float lineSize = 3f;
    [SerializeField] private float maxAngleChange = 10f;

    private TrackManager trackManager;
    private BezierCalculator bezierCalculator;

    private Vector2 _selectedTrackpoint;
    private float _selectedTrackpointAngle;
    private bool _selectedTrackpointSet = false;
    private float _endSelectedTrackpointAngle;
    private bool _allowedTrack = false;
    private bool _mouseIsAllowed = false;

    private float angle = 0f;
    private bool CustomRotation = false;
    [SerializeField] private bool flippedTrack = false;
    private bool snappingEnabled = false;

    private Vector2 mouseWorldPos;
    private Vector2 actualMouseWorldPos;
    private bool isConnected = false;

    void OnEnable()
    {
        leftClickAction.Enable();
        rightClickAction.Enable();
        FAction.Enable();
        ShiftAction.Enable();
    }
    void OnDisable()
    {
        leftClickAction.Disable();
        rightClickAction.Disable();
        FAction.Disable();
        ShiftAction.Disable();
    }

    void Start()
    {
        trackManager = TrackManager.instance;
        bezierCalculator = BezierCalculator.instance;
    }

    void Update()
    {
        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        mouseWorldPos = Camera.main.ScreenToWorldPoint(new Vector2(mouseScreenPos.x, mouseScreenPos.y));
        actualMouseWorldPos = Camera.main.ScreenToWorldPoint(new Vector2(mouseScreenPos.x, mouseScreenPos.y));

        MouseSnapping();

        if (FAction.WasPressedThisFrame())
        {
            flippedTrack = !flippedTrack;
        }

        if (ShiftAction.WasPressedThisFrame())
        {
            snappingEnabled = true;
        }
        if (ShiftAction.WasReleasedThisFrame())
        {
            snappingEnabled = false;
        }

        if (leftClickAction.WasPressedThisFrame())
        {
            SelectTrackPoint();
        }
        if (rightClickAction.WasPressedThisFrame())
        {
            if (!_selectedTrackpointSet)
            {
                return;
            }

            List<TrackPointData> pathPoints = BuildTrack();
            for (int i = 0; i < pathPoints.Count; i++)
            {
                if (i == 0)
                {
                    trackManager.AddTrack(trackManager.trackPoints[_selectedTrackpoint], pathPoints[i]);
                }
                else
                {
                    trackManager.AddTrack(pathPoints[i - 1], pathPoints[i]);
                    _mouseIsAllowed = false;
                }
            }
            
            _selectedTrackpoint = mouseWorldPos;
            if (trackManager.trackPoints[_selectedTrackpoint].IsStation)
            {
                _selectedTrackpointAngle = trackManager.stationPoints[_selectedTrackpoint].Angle;
            }else
            {
                _selectedTrackpointAngle = GetAngleBetweenPoints(pathPoints[pathPoints.Count - 2].Position, pathPoints[pathPoints.Count - 1].Position);
            }
            flippedTrack = false;
        }

        if (_selectedTrackpointSet)
        {
            DrawTrackLine();
        }
    }

    void SelectTrackPoint()
    {
        Vector2 closestPoint = Vector2.zero;
        Vector2 closestPointAngle = Vector2.zero;

        foreach (var trackPoint in trackManager.trackPoints.Keys)
        {
            if (Vector2.Distance(mouseWorldPos, trackPoint) < 1f)
            {
                if (closestPoint == Vector2.zero)
                {
                    closestPoint = trackPoint;
                }
                else if (Vector2.Distance(mouseWorldPos, trackPoint) < Vector2.Distance(mouseWorldPos, closestPoint))
                {
                    closestPoint = trackPoint;
                }
            }
        }
        _selectedTrackpoint = closestPoint;
        TrackPointData closestPointData = trackManager.trackPoints[closestPoint];
        _selectedTrackpointAngle = CalculateClosestAngle(closestPointData, true);


        _selectedTrackpointSet = true;
        Debug.Log("Selected track point: " + closestPoint);
        return;
    }

    void DrawTrackLine()
    {
        List<TrackPointData> bezierPoints = BuildTrack();

        if (_allowedTrack)
        {
            lineRenderer.startColor = Color.green;
            lineRenderer.endColor = Color.green;
        }
        else
        {
            lineRenderer.startColor = Color.red;
            lineRenderer.endColor = Color.red;
        }

        lineRenderer.positionCount = bezierPoints.Count;
        for (int i = 0; i < bezierPoints.Count; i++)
        {
            lineRenderer.SetPosition(i, bezierPoints[i].Position);
        }
    }

    private List<TrackPointData> BuildTrack()
    {
        //Debug.Log("Building track from " + _selectedTrackpoint + " to " + mouseWorldPos);
        List<TrackPointData> pathPoints;
        if (isConnected)
        {
            pathPoints = GenerateLinePathMouse(trackManager.trackPoints[_selectedTrackpoint], mouseWorldPos);
            Debug.Log(_mouseIsAllowed);
            if (!_mouseIsAllowed)
            {
                pathPoints = GenerateLinePathConnected(trackManager.trackPoints[_selectedTrackpoint], mouseWorldPos);
            }
        }
        else
        {
            pathPoints = GenerateLinePathMouse(trackManager.trackPoints[_selectedTrackpoint], mouseWorldPos);
        }
        return pathPoints;
    }

    private float GetAngleBetweenPoints(Vector2 start, Vector2 end)
    {
        Vector2 direction = (end - start).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        return Mathf.DeltaAngle(0f, angle);
    }

    private void MouseSnapping()
    {

        Vector2 closestPoint = Vector2.zero;

        foreach (var trackPoint in trackManager.trackPoints.Keys)
        {
            if (Vector2.Distance(mouseWorldPos, trackPoint) < 1f)
            {
                if (closestPoint == Vector2.zero)
                {
                    closestPoint = trackPoint;
                }
                else if (Vector2.Distance(mouseWorldPos, trackPoint) < Vector2.Distance(mouseWorldPos, closestPoint))
                {
                    closestPoint = trackPoint;
                }
            }
        }
        if (closestPoint != Vector2.zero)
        {
            isConnected = true;
            mouseWorldPos = closestPoint;
        }
        else
        {
            isConnected = false;
        }
    }

    private float SnapAngleToIncrement(float angle, float increment)
    {
        // Normalize angle to [0, 360)
        angle = (angle % 360f + 360f) % 360f;
        // Snap to nearest increment
        return Mathf.Round(angle / increment) * increment;
    }

    private List<TrackPointData> GenerateLinePathMouse(TrackPointData beginPoint,Vector2 endPoint)
    {
        _allowedTrack = true;

        bool pathCompleted = false;
        float trackPointAngle = _selectedTrackpointAngle;
        float trackPointAngleEnd = _endSelectedTrackpointAngle;
        List<TrackPointData> pathPoints = new List<TrackPointData>();
        TrackPointData startPointData = new TrackPointData
        {
            Position = beginPoint.Position,
            Connections = new List<TrackConnectionData>(),
            IsStation = false,
        };

        pathPoints.Add(startPointData);

        int iterationCount = 0;

        while (!pathCompleted)
        {


            Vector2 direction = endPoint - startPointData.Position;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            angle = Mathf.DeltaAngle(trackPointAngle, angle);
            float cappedAngle = Mathf.Clamp(angle, -maxAngleChange, maxAngleChange);

            float distance = direction.magnitude;

            if (distance < lineSize)
            {
                pathCompleted = true;

                Vector2 endDirection = startPointData.Position - endPoint;
                float endAngle = Mathf.Atan2(endDirection.y, endDirection.x) * Mathf.Rad2Deg;
                angle = Mathf.DeltaAngle(trackPointAngleEnd, endAngle);

                if (endAngle > maxAngleChange || endAngle < -maxAngleChange)
                {
                    _mouseIsAllowed = false;
                }
                else
                {
                    _mouseIsAllowed = true;
                }

                TrackPointData trackPoint = new TrackPointData
                {
                    Position = endPoint,
                    Connections = new List<TrackConnectionData>(),
                    IsStation = false,
                };
                trackPoint.Connections.Add(new TrackConnectionData
                {
                    ConnectedPoint = startPointData.Position,
                    Angle = cappedAngle,
                });

                pathPoints.Add(trackPoint);
                return pathPoints;
            }
            else
            {
                Vector2 newPosition = startPointData.Position + new Vector2(Mathf.Cos((trackPointAngle + cappedAngle) * Mathf.Deg2Rad), Mathf.Sin((trackPointAngle + cappedAngle) * Mathf.Deg2Rad)) * lineSize;

                TrackPointData trackPoint = new TrackPointData
                {
                    Position = newPosition,
                    Connections = new List<TrackConnectionData>(),
                    IsStation = false,
                };
                trackPoint.Connections.Add(new TrackConnectionData
                {
                    ConnectedPoint = startPointData.Position,
                    Angle = cappedAngle,
                });

                pathPoints.Add(trackPoint);
                trackPointAngle += cappedAngle;

                startPointData = new TrackPointData
                {
                    Position = newPosition,
                    Connections = new List<TrackConnectionData>(),
                    IsStation = false,
                };
            }
            iterationCount++;
            if (iterationCount > 100)
            {
                Debug.LogError("Path generation exceeded maximum iterations. Possible infinite loop.");
                break;
            }
        }
        return pathPoints;
    }

    private List<TrackPointData> GenerateLinePathConnected(TrackPointData beginPoint, Vector2 endPoint)
    {
        if (trackManager.trackPoints[endPoint].IsStation)
        {
            _endSelectedTrackpointAngle = trackManager.stationPoints[endPoint].Angle;
        }
        else
        {
            _endSelectedTrackpointAngle = CalculateClosestAngle(trackManager.trackPoints[endPoint], true);
        }

        bool pathCompleted = false;
        float trackPointAngleStart = _selectedTrackpointAngle;
        float trackPointAngleEnd = _endSelectedTrackpointAngle;
        List<TrackPointData> startPathPoints = new List<TrackPointData>();
        List<TrackPointData> endPathPoints = new List<TrackPointData>();
        List<TrackPointData> pathPoints = new List<TrackPointData>();


        // put start node in list
        TrackPointData startPointData = new TrackPointData
        {
            Position = beginPoint.Position,
            Connections = new List<TrackConnectionData>(),
            IsStation = false,
        };


        // Put end node in list
        Vector2 directionStart = startPointData.Position - endPoint;
        angle = Mathf.Atan2(directionStart.y, directionStart.x) * Mathf.Rad2Deg;
        angle = Mathf.DeltaAngle(trackPointAngleEnd, angle);
        float cappedAngleEnd = Mathf.Clamp(angle, -maxAngleChange, maxAngleChange);

        TrackPointData endPointData = new TrackPointData
        {
            Position = endPoint,
            Connections = new List<TrackConnectionData>(),
            IsStation = false,
        };

        endPathPoints.Add(endPointData);

        startPathPoints.Add(startPointData);

        int iterationCount = 0;

        while (!pathCompleted)
        {
            Vector2 directionEnd = endPointData.Position - startPointData.Position;
            float angle = Mathf.Atan2(directionEnd.y, directionEnd.x) * Mathf.Rad2Deg;
            angle = Mathf.DeltaAngle(trackPointAngleStart, angle);
            float cappedAngleStart = Mathf.Clamp(angle, -maxAngleChange, maxAngleChange);

            directionStart = endPointData.Position - startPointData.Position;
            angle = Mathf.Atan2(directionStart.y, directionStart.x) * Mathf.Rad2Deg;
            angle = Mathf.DeltaAngle(trackPointAngleEnd, angle);
            cappedAngleEnd = Mathf.Clamp(angle, -maxAngleChange, maxAngleChange);

            float distance = directionEnd.magnitude;

            if (distance < lineSize * 2)
            {
                pathCompleted = true;

                directionEnd = endPointData.Position - startPointData.Position;
                float angleStart = Mathf.Atan2(directionEnd.y, directionEnd.x) * Mathf.Rad2Deg;
                angleStart = Mathf.DeltaAngle(trackPointAngleStart, angleStart);

                //Debug.Log("Final angle start: " + angleStart + " Final angle end: " + angle);

                if (angle > maxAngleChange || angle < -maxAngleChange || angleStart > maxAngleChange || angleStart < -maxAngleChange)
                {
                    _allowedTrack = false;
                }
                else
                {
                    _allowedTrack = true;
                }

                endPointData.Connections.Add(new TrackConnectionData
                {
                    ConnectedPoint = startPointData.Position,
                    Angle = cappedAngleEnd,
                });
                startPointData.Connections.Add(new TrackConnectionData
                {
                    ConnectedPoint = endPointData.Position,
                    Angle = cappedAngleStart,
                });
                pathPoints.AddRange(startPathPoints);
                endPathPoints.Reverse();
                pathPoints.AddRange(endPathPoints);
                return pathPoints;
            }
            else
            {
                // from start calcualte next point
                Vector2 newPosition = startPointData.Position + new Vector2(Mathf.Cos((trackPointAngleStart + cappedAngleStart) * Mathf.Deg2Rad), Mathf.Sin((trackPointAngleStart + cappedAngleStart) * Mathf.Deg2Rad)) * lineSize;

                TrackPointData trackPoint = new TrackPointData
                {
                    Position = newPosition,
                    Connections = new List<TrackConnectionData>(),
                    IsStation = false,
                };
                trackPoint.Connections.Add(new TrackConnectionData
                {
                    ConnectedPoint = startPointData.Position,
                    Angle = cappedAngleStart,
                });

                startPathPoints.Add(trackPoint);
                trackPointAngleStart += cappedAngleStart;

                startPointData = new TrackPointData
                {
                    Position = newPosition,
                    Connections = new List<TrackConnectionData>(),
                    IsStation = false,
                };

                if (iterationCount > -1)
                {
                    // from end calculate next point
                    Vector2 newPositionEnd = endPointData.Position - new Vector2(Mathf.Cos((trackPointAngleEnd + cappedAngleEnd) * Mathf.Deg2Rad), Mathf.Sin((trackPointAngleEnd + cappedAngleEnd) * Mathf.Deg2Rad)) * lineSize;

                    TrackPointData trackPointEnd = new TrackPointData
                    {
                        Position = newPositionEnd,
                        Connections = new List<TrackConnectionData>(),
                        IsStation = false,
                    };
                    trackPointEnd.Connections.Add(new TrackConnectionData
                    {
                        ConnectedPoint = endPointData.Position,
                        Angle = cappedAngleEnd,
                    });

                    endPathPoints.Add(trackPointEnd);
                    trackPointAngleEnd += cappedAngleEnd;

                    endPointData = new TrackPointData
                    {
                        Position = newPositionEnd,
                        Connections = new List<TrackConnectionData>(),
                        IsStation = false,
                    };
                }

            }
            iterationCount++;
            if (iterationCount > 100)
            {
                Debug.LogError("Path generation exceeded maximum iterations. Possible infinite loop.");
                break;
            }
        }
        pathPoints.AddRange(startPathPoints);
        endPathPoints.Reverse();
        pathPoints.AddRange(endPathPoints);
        return pathPoints;
    }

    private float CalculateClosestAngle(TrackPointData PointData, bool flipped)
    {
        Vector2 closestPointAngle = Vector2.zero;

        if (PointData.Connections.Count == 1)
        {
            closestPointAngle = PointData.Connections[0].ConnectedPoint;
            if (flipped)
            {
                return (GetAngleBetweenPoints(closestPointAngle, PointData.Position));
            }
            return (GetAngleBetweenPoints(closestPointAngle, PointData.Position) + 180f) % 360f;
        }

        foreach (var trackPointAngle in trackManager.trackPoints[PointData.Position].Connections)
        {
            if (closestPointAngle == Vector2.zero)
            {
                closestPointAngle = trackPointAngle.ConnectedPoint;
            }
            else if (Vector2.Distance(actualMouseWorldPos, trackPointAngle.ConnectedPoint) < Vector2.Distance(actualMouseWorldPos, closestPointAngle))
            {
                closestPointAngle = trackPointAngle.ConnectedPoint;
            }
        }
        Debug.Log("angle: " + GetAngleBetweenPoints(closestPointAngle, PointData.Position) + "closestPos: " + closestPointAngle);
        if (flipped)
        {
            return (GetAngleBetweenPoints(closestPointAngle, PointData.Position) + 180f) % 360f;
        }
        return (GetAngleBetweenPoints(closestPointAngle, PointData.Position));
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(mouseWorldPos, 0.1f);

        if (_selectedTrackpointSet)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(_selectedTrackpoint, 0.1f);

            List<TrackPointData> bezierPoints = BuildTrack();

            foreach (var point in bezierPoints)
            {
                Gizmos.color = Color.blue;
                Gizmos.DrawSphere(point.Position, 0.1f);
            }
        }
    }
}
