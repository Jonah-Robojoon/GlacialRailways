using System.Collections.Generic;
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

    [SerializeField] private float circleRadius = 0.2f;
    [SerializeField] private float segmentLength = 0.5f;

    private TrackManager trackManager;
    private BezierCalculator bezierCalculator;

    private Vector2 _selectedTrackpoint;
    private bool _selectedTrackpointSet = false;

    private float angle = 0f;
    private bool CustomRotation = false;
    [SerializeField] private bool flippedTrack = false;
    private bool snappingEnabled = false;

    private Vector2 mouseWorldPos;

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
            List<Vector2> bezierPoints = BuildTrack();
            for (int i = 0; i < bezierPoints.Count; i++)
            {
                float pointAngle = GetAngleBetweenPoints(_selectedTrackpoint, bezierPoints[i]);

                if (i == 0)
                {
                    trackManager.AddTrack(_selectedTrackpoint, bezierPoints[i], pointAngle);
                }

                pointAngle = GetAngleBetweenPoints(bezierPoints[Mathf.Max(0, i - 1)], bezierPoints[i]);
                if (i == bezierPoints.Count - 2)
                {
                    trackManager.AddTrack(bezierPoints[i], bezierPoints[i + 1], 0f);
                    _selectedTrackpoint = mouseWorldPos;
                    flippedTrack = false;
                    return;
                }
                trackManager.AddTrack(bezierPoints[i], bezierPoints[i + 1], pointAngle);
            }
            
            _selectedTrackpoint = mouseWorldPos;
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
        _selectedTrackpointSet = true;
        Debug.Log("Selected track point: " + closestPoint);
        return;
    }

    void DrawTrackLine()
    {
        List<Vector2> bezierPoints = BuildTrack();

        lineRenderer.positionCount = bezierPoints.Count;
        lineRenderer.SetPositions(bezierPoints.ConvertAll(p => (Vector3)p).ToArray());
    }

    private List<Vector2> BuildTrack()
    {
        TrackPointData endTrackPointData = new TrackPointData();
        endTrackPointData.Position = mouseWorldPos;
        endTrackPointData.angle = angle;

        List<Vector2> bezierPoints = GenerateArc(_selectedTrackpoint, mouseWorldPos, trackManager.trackPoints[_selectedTrackpoint].angle);
        return bezierPoints;
    }

    private float GetAngleBetweenPoints(Vector2 start, Vector2 end)
    {
        Vector2 direction = (end - start).normalized;
        return Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
    }

    private void MouseSnapping()
    {
        if (snappingEnabled && _selectedTrackpointSet)
        {
            // Calculate vector from selected point to mouse
            Vector2 from = _selectedTrackpoint;
            Vector2 to = mouseWorldPos;
            Vector2 direction = (to - from);
            float distance = direction.magnitude;

            if (distance > 0.0001f)
            {
                float rawAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                float snappedAngle = SnapAngleToIncrement(rawAngle, 15f);

                // Convert snapped angle back to direction
                float rad = snappedAngle * Mathf.Deg2Rad;
                Vector2 snappedDirection = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));

                // Set mouseWorldPos to snapped position
                mouseWorldPos = from + snappedDirection * distance;
            }
        }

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
            mouseWorldPos = closestPoint;
        }
    }

    private float SnapAngleToIncrement(float angle, float increment)
    {
        // Normalize angle to [0, 360)
        angle = (angle % 360f + 360f) % 360f;
        // Snap to nearest increment
        return Mathf.Round(angle / increment) * increment;
    }

    public List<Vector2> GenerateArc(Vector2 startpoint, Vector2 endPoint, float angle)
    {
        Debug.Log("Generating arc from " + startpoint + " to " + endPoint + " with angle " + angle);

        Vector2 angleToCenter = Quaternion.Euler(0, 0, angle) * Vector2.down;

        Vector2 targetDir = startpoint - endPoint;
        Vector2 angleVector = Quaternion.Euler(0, 0, angle) * Vector2.right;

        float mouseAngle = Vector2.SignedAngle(targetDir, angleVector);
        Debug.Log("Mouse angle: " + mouseAngle);


        Vector2 center;
        if (mouseAngle > 0)
        {
            center = startpoint - angleToCenter * circleRadius;
        }
        else
        {
            center = startpoint + angleToCenter * circleRadius;
        }

            List<Vector2> circlePoints = new List<Vector2>();

        Vector3 prevPoint = startpoint;
        for (int i = 1; i <= 20; i++)
        {
            float t = i / 20f;
            Vector3 pointOnCurve = GetCirclePoint(startpoint, endPoint, center, t);
            circlePoints.Add(pointOnCurve);
            prevPoint = pointOnCurve;
        }
        return circlePoints;
    }

    public Vector2 GetCirclePoint(Vector2 p0, Vector2 p1, Vector2 c, float t)
    {
        float angle = Mathf.Atan2(p1.y - c.y, p1.x - c.x) * Mathf.Rad2Deg;
        angle += 180f * t;
        float rad = angle * Mathf.Deg2Rad;
        return new Vector2(c.x + circleRadius * Mathf.Cos(rad), c.y + circleRadius * Mathf.Sin(rad));
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(mouseWorldPos, 0.1f);

        if (_selectedTrackpointSet)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(_selectedTrackpoint, 0.1f);
        }
    }
}
