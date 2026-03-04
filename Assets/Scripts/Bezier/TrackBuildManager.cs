using System.Collections.Generic;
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

        if (snappingEnabled)
        {
            mouseWorldPos.x = Mathf.Round(mouseWorldPos.x);
            mouseWorldPos.y = Mathf.Round(mouseWorldPos.y);
        }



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
            float endAngle;

            List<Vector2> bezierPoints = BuildTrack(out endAngle);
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
                    trackManager.AddTrack(bezierPoints[i], bezierPoints[i + 1], endAngle);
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
        float endAngle;
        List<Vector2> bezierPoints = BuildTrack(out endAngle);

        lineRenderer.positionCount = bezierPoints.Count;
        lineRenderer.SetPositions(bezierPoints.ConvertAll(p => (Vector3)p).ToArray());
    }

    private List<Vector2> BuildTrack(out float endCalculatedAngle)
    {
        TrackPointData endTrackPointData = new TrackPointData();
        endTrackPointData.Position = mouseWorldPos;
        endTrackPointData.angle = angle;

        float endAngle;

        List<Vector2> bezierPoints = bezierCalculator.GetBezierPathPoints(trackManager.trackPoints[_selectedTrackpoint], endTrackPointData, CustomRotation, flippedTrack, out endAngle);
        endCalculatedAngle = endAngle;
        return bezierPoints;
    }

    private float GetAngleBetweenPoints(Vector2 start, Vector2 end)
    {
        Vector2 direction = (end - start).normalized;
        return Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
    }
}
