using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Tilemaps;

public class TrackBuilder : MonoBehaviour
{
    [SerializeField] private GameObject targetPosition;
    [SerializeField] private Vector2 MousePos;
    Vector3[] path;

    void Update()
    {
        Vector3 MouseScreenPos = Mouse.current.position.ReadValue();
        MousePos = Camera.main.ScreenToWorldPoint(MouseScreenPos);
        Debug.Log("Mouse Position: " + MousePos);
        TileData tileData = GridManager.instance.GetTileData(GridManager.instance.grid.WorldToCell(MousePos));
        if (tileData == null)
        {
            return;
        }
        if (!tileData.occupied)
        {
            PathRequestManager.RequestPath(transform.position, MousePos, OnPathFound);
        }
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
