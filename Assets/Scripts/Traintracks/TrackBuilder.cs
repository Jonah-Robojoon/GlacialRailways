using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class TrackBuilder : MonoBehaviour
{
    [SerializeField] private float speed = 1.25f;
    [SerializeField] private GameObject targetPosition;
    Vector3[] path;

    void Update()
    {
        PathRequestManager.RequestPath(transform.position,targetPosition.transform.position, OnPathFound);
    }

    public void OnPathFound(Vector3[] newPath, bool pathSuccessful)
    {
        if (pathSuccessful && newPath != null && newPath.Length > 0)
        {
            Debug.Log("Path found with " + newPath.Length + " waypoints.");
            path = newPath;
            UpdatePathLine();
        }
    }

    void UpdatePathLine()
    {
        LineRenderer lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = path.Length;
        lineRenderer.SetPositions(path);
    }
}
