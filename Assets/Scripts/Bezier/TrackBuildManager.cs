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
    private TrackManager trackManager;
    private BezierCalculator bezierCalculator;

    private Vector2 _selectedTrackpoint;
    private bool _selectedTrackpointSet = false;

    private float angle = 0f;
    private bool CustomRotation = false;
    private bool flippedTrack = false;

    void OnEnable()
    {
        leftClickAction.Enable();
        rightClickAction.Enable();
    }
    void OnDisable()
    {
        leftClickAction.Disable();
        rightClickAction.Disable();
    }

    void Start()
    {
        trackManager = TrackManager.instance;
        bezierCalculator = BezierCalculator.instance;
    }

    void Update()
    {
        if (leftClickAction.WasPressedThisFrame())
        {
            SelectTrackPoint();
        }
        if (rightClickAction.WasPressedThisFrame())
        {
            Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(new Vector3(mouseScreenPos.x, mouseScreenPos.y, Camera.main.nearClipPlane));

            trackManager.AddTrack(_selectedTrackpoint, mouseWorldPos, 0f, false, false);
            _selectedTrackpoint = mouseWorldPos;
        }

        if (_selectedTrackpointSet)
        {
            DrawTrackLine();
        }
    }

    void SelectTrackPoint()
    {
        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(new Vector3(mouseScreenPos.x, mouseScreenPos.y, Camera.main.nearClipPlane));

        foreach (var trackPoint in trackManager.trackPoints.Keys)
        {
            if (Vector2.Distance(mouseWorldPos, trackPoint) < 5f)
            {
                _selectedTrackpoint = trackPoint;
                _selectedTrackpointSet = true;
                Debug.Log("Selected track point: " + trackPoint);
                return;
            }
        }
    }

    void DrawTrackLine()
    {
        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(new Vector3(mouseScreenPos.x, mouseScreenPos.y, Camera.main.nearClipPlane));

        TrackPointData endTrackPointData = new TrackPointData();
        endTrackPointData.Position = mouseWorldPos;
        endTrackPointData.angle = angle;
        endTrackPointData.CustomRotation = CustomRotation;
        endTrackPointData.flippedTrack = flippedTrack;

        List<Vector2> bezierPoints = bezierCalculator.GetBezierPathPoints(trackManager.trackPoints[_selectedTrackpoint], endTrackPointData);

        lineRenderer.positionCount = bezierPoints.Count;
        lineRenderer.SetPositions(bezierPoints.ConvertAll(p => (Vector3)p).ToArray());
    }
}
