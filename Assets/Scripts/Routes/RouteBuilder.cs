using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static System.Collections.Specialized.BitVector32;

public class RouteBuilder : MonoBehaviour
{
    public bool Enabled = false;
    public int currentRouteID;

    [SerializeField] private float selectionRadius = 1f;
    [SerializeField] private GameObject arrowGameObjectInput;
    [SerializeField] private GameObject arrowGameObjectOutput;

    private Vector2 debugMousePos;

    public static RouteBuilder instance;


    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if (!Enabled)
        {
            arrowGameObjectInput.GetComponent<SpriteRenderer>().enabled = false;
            arrowGameObjectOutput.GetComponent<SpriteRenderer>().enabled = false;
            return;
        }
        if (StationManager.Instance.Stations.Count == 0) return;
        Vector3 MouseScreenPos = Mouse.current.position.ReadValue();
        Vector2 MousePos = Camera.main.ScreenToWorldPoint(MouseScreenPos);
        debugMousePos = MousePos;

        float exitAngle;
        Station selectedStation = SelectStation(MousePos, out exitAngle);

        if (Mouse.current.leftButton.wasPressedThisFrame && selectedStation != null)
        {
            //RouteManager.instance.AddStationToRoute(currentRouteID, selectedStation, exitAngle);
            //RouteManager.instance.RecalculateRoute(currentRouteID);
            int StationID = RouteManager.instance.routes[currentRouteID].SubRoutes.Count + 1;
            RouteUIManager.instance.Addstation(currentRouteID, selectedStation, exitAngle, StationID);
        }
    }

    private Station SelectStation(Vector2 MousePos, out float exitAngle)
    {
        //get closest station
        Station closestStation = null;
        float closestDistance = Mathf.Infinity;
        foreach (Station station in StationManager.Instance.Stations.Values)
        {
            float distance = Vector2.Distance(MousePos, station.transform.position);
            if (distance < closestDistance && distance <= selectionRadius)
            {
                closestDistance = distance;
                closestStation = station;
            }
        }
        if (closestStation != null)
        {
            closestDistance = Mathf.Infinity;
            Vector2 closestTrackPiece = Vector2.zero;
            TrackData stationTrack = TrackManager.Instance.TrackDataMap[closestStation.transform.position];
            //foreach (Vector2 track in stationTrack.connections)
            //{
            //    float distance = Vector2.Distance(MousePos, track);
            //    if (distance < closestDistance)
            //    {
            //        closestDistance = distance;
            //        closestTrackPiece = track;
            //    }
            //}

            float angle = GetAngleBetweenPoints(closestStation.transform.position, MousePos);
            float stationAngle = GetAngleBetweenPoints(closestStation.transform.position, closestTrackPiece);

            if (Mathf.Abs(Mathf.DeltaAngle(angle, stationAngle)) > 90)
            {
                stationAngle = (stationAngle + 180) % 360;
            }
            DrawPrefabLine(closestStation.transform.position, stationAngle);
            exitAngle = stationAngle;
            return closestStation;
        }
        exitAngle = 0;
        return null;
    }

    private float GetAngleBetweenPoints(Vector2 from, Vector2 to)
    {
        Vector2 direction = to - from;
        return Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
    }

    private void DrawPrefabLine(Vector2 beginPoint, float direction)
    {
        if (beginPoint == Vector2.zero)
        {
            arrowGameObjectInput.GetComponent<SpriteRenderer>().enabled = false;
            arrowGameObjectOutput.GetComponent<SpriteRenderer>().enabled = false;
        }
        else
        {
            arrowGameObjectInput.GetComponent<SpriteRenderer>().enabled = true;
            arrowGameObjectOutput.GetComponent<SpriteRenderer>().enabled = true;
        }

        arrowGameObjectInput.transform.rotation = Quaternion.Euler(0, 0, direction);
        arrowGameObjectOutput.transform.rotation = Quaternion.Euler(0, 0, direction);

        Vector2 directionVector = new Vector2(Mathf.Cos(direction * Mathf.Deg2Rad), Mathf.Sin(direction * Mathf.Deg2Rad)).normalized;

        Vector3 inputPlacementPoint = beginPoint + (directionVector * 0.5f);
        Vector3 outputPlacementPoint = beginPoint - (directionVector * 0.5f);

        arrowGameObjectInput.transform.position = inputPlacementPoint;
        arrowGameObjectOutput.transform.position = outputPlacementPoint;
    }

    void OnDrawGizmos()
    {
        if (!Enabled) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(debugMousePos, selectionRadius);
    }
}
