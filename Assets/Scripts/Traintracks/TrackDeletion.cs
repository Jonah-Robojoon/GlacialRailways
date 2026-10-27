using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class TrackDeletion : MonoBehaviour
{
    //private void Update()
    //{
    //    if (!Building.instance._destroyDone)
    //    {
    //        Vector2 Mouseworldpos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
    //        if (Mouseworldpos != null)
    //        {

    //            Vector3Int Tilepos = GridManager.instance.grid.WorldToCell(Mouseworldpos);
    //            Vector3 worldTilePos = GridManager.instance.grid.GetCellCenterWorld(Tilepos);
    //            if (Mouse.current.leftButton.isPressed)
    //            {
    //                DeleteTrack(worldTilePos);
    //            }
    //        }
    //    }
    //}
    //public void DeleteTrack(Vector2 position)
    //{
    //    if (TrackManager.Instance.TrackDataMap.ContainsKey(position))
    //    {
    //        TrackData trackData = TrackManager.Instance.TrackDataMap[position];
    //        // Remove connections from connected tracks
    //        foreach (Vector2 connection in trackData.connections)
    //        {
    //            if (TrackManager.Instance.TrackDataMap.ContainsKey(connection))
    //            {
    //                TrackData connectedTrack = TrackManager.Instance.TrackDataMap[connection];
    //                connectedTrack.connections.Remove(position);
    //                TrackManager.Instance.TrackDataMap[connection] = connectedTrack;
    //            }
    //        }
    //        // Remove subtracks
    //        foreach (var subTrack in trackData.subTracks)
    //        {
    //            Vector2 subTrackPosition = subTrack.Key;
    //            if (TrackManager.Instance.TrackDataMap.ContainsKey(subTrackPosition))
    //            {
    //                TrackManager.Instance.TrackDataMap.Remove(subTrackPosition);
    //            }
    //        }

    //        // check route manager for any routes that have this track then make trains stand still  || VERRY INEFFICIENT WAY OF DOING THIS, BUT IT WORKS FOR NOW
    //        for (int i = 0; i < RouteManager.instance.routes.Values.Count; i++)
    //        {
    //            RouteData route = RouteManager.instance.routes[i];
    //            bool foundRoute = false;
    //            foreach (SubRouteData subroute in route.SubRoutes)
    //            {
    //                foreach (Vector2 waypoint in subroute.waypoints)
    //                {
    //                    foreach (Vector2 subpoint in trackData.subTracks.Keys)
    //                    {
    //                        if (subpoint == waypoint)
    //                        {
    //                            foundRoute = true;
    //                            Debug.Log("Found route: " + route.name + " with ID: " + route.ID + " that has this track piece in it.");
    //                            // route has this track piece in him
    //                            pauseRoute(route.ID);
    //                            break;
    //                        }
    //                    }
    //                    if (foundRoute) break;
    //                }
    //                if (foundRoute) break;
    //            }
    //        }

    //        // Finally, remove the track itself
    //        TrackManager.Instance.TrackDataMap.Remove(position);
    //        foreach (GameObject trackObject in trackData.trackObjects)
    //        {
    //            Destroy(trackObject);
    //        }
    //    }
    //}

    //private void pauseRoute(int routeID)
    //{
    //    Debug.Log("Pausing route with ID: " + routeID);
    //    RouteManager.instance.routes.TryGetValue(routeID, out RouteData currentRoute);
    //    currentRoute.paused = true;
    //    RouteManager.instance.routes[routeID] = currentRoute;
    //}
}
