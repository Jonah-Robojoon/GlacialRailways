using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class RouteUIManager : MonoBehaviour
{
    [SerializeField] private GameObject routeButtonPrefab;
    [SerializeField] private GameObject stationButtonPrefab;
    [SerializeField] private GameObject itemButtonPrefab;

    [SerializeField] private Transform routeContainer;
    [SerializeField] private GameObject stationContainer;
    [SerializeField] private GameObject itemContainer;

    [SerializeField] private GameObject routeBuilderUI;
    [SerializeField] private GameObject routePlannerUI;

    private Dictionary<int, List<RouteStationEdit>> pendingEdits = new Dictionary<int, List<RouteStationEdit>>();

    public int currentSelectedRouteID;
    public Vector2 currentSelectedStationPos;

    public static RouteUIManager instance;

    private RouteData currentEdditedRouteData;

    private class RouteStationEdit
    {
        public Vector2 StationPos;
        public int ID;
        public Station Station;
        public float ExitAngle;
        public bool isAdding;

        public List<ResourceEdit> resourceTake;
        public List<ResourceEdit> resourceGive;
    }

    public class ResourceEdit
    {
        public List<ResourceAmount> resource;
        public bool isAdding;
    }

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

    public void DisableUI()
    {
        routePlannerUI.gameObject.SetActive(false);
    }
    public void EnableUI()
    {
        routePlannerUI.gameObject.SetActive(true);
    }
    public void AddRoute()
    {
        int routeID = RouteManager.instance.AddRoute();


        GameObject newRouteButton = Instantiate(routeButtonPrefab, routePlannerUI.transform);
        newRouteButton.transform.SetParent(routeContainer);
        newRouteButton.GetComponent<RouteButton>().UpdateData(routeID);

        currentSelectedRouteID = routeID;
        SlelectRoute(routeID);
    }

    public void OpenStationEditor()
    {
        routePlannerUI.gameObject.SetActive(false);
        RouteBuilder.instance.currentRouteID = currentSelectedRouteID;
        RouteBuilder.instance.Enabled = true;
        routeBuilderUI.SetActive(true);
    }

    public void Addstation(int currentRouteID, Station selectedStation, float exitAngle, int stationID)
    {
        SubRouteData subRouteData = RouteManager.instance.AddStationToRoute(currentRouteID, selectedStation, exitAngle);
        currentEdditedRouteData.SubRoutes.Add(subRouteData);
        UpdateStationContainer();
    }

    public void RemoveStation(int targetOrderID)
    {
        currentEdditedRouteData.SubRoutes.RemoveAt(targetOrderID);
        UpdateStationContainer();
    }

    public void StopStationsAdding()
    {
        RouteBuilder.instance.Enabled = false;
        routeBuilderUI.SetActive(false);
        routePlannerUI.gameObject.SetActive(true);
        UpdateStationContainer();
    }

    public void SlelectRoute(int routeID)
    {
        currentSelectedRouteID = routeID;

        // put RouteManager.instance.routes[currentSelectedRouteID]; in currentEdditedRouteData NOT AS SHALLOW COPY
        RouteData routeToCopy = RouteManager.instance.routes[currentSelectedRouteID];

        RouteData newRoute = new RouteData
        {
            name = routeToCopy.name,
            ID = routeToCopy.ID,
            SubRoutes = new List<SubRouteData>(),
            TrainIDs = routeToCopy.TrainIDs != null ? new List<int>(routeToCopy.TrainIDs) : new List<int>()
        };

        foreach (SubRouteData subRoute in routeToCopy.SubRoutes)
        {
            SubRouteData newsuprouteData = new SubRouteData
            {
                waypoints = subRoute.waypoints != null ? new List<Vector2>(subRoute.waypoints) : new List<Vector2>(),
                startStation = subRoute.startStation,
                endStation = subRoute.endStation,
                targetStationID = subRoute.targetStationID,
                resourceTake = subRoute.resourceTake != null ? new List<ResourceAmount>(subRoute.resourceTake) : new List<ResourceAmount>(),
                resourceGive = subRoute.resourceGive != null ? new List<ResourceAmount>(subRoute.resourceGive) : new List<ResourceAmount>(),
                startExitAngle = subRoute.startExitAngle,
                endEntryAngle = subRoute.endEntryAngle
            };

            newRoute.SubRoutes.Add(newsuprouteData);
        }

        currentEdditedRouteData = newRoute;

        UpdateStationContainer();
    }


    public void UpdateStationContainer()
    {
        //clear station container
        foreach (Transform child in stationContainer.transform)
        {
            Destroy(child.gameObject);
        }


        int orderID = 0;
        foreach (SubRouteData SubRoutes in currentEdditedRouteData.SubRoutes)
        {
            StationData station = StationManager.Instance.StationDataMap[SubRoutes.startStation];

            GameObject newStationButton = Instantiate(stationButtonPrefab, routePlannerUI.transform);
            newStationButton.transform.SetParent(stationContainer.transform);
            newStationButton.GetComponent<StationButton>().UpdateData(SubRoutes.startStation, station.StationName);
            newStationButton.GetComponent<StationButton>().stationPos = SubRoutes.startStation;
            newStationButton.GetComponent<StationButton>().orderID = orderID;

            orderID++;
        }
    }

    public void DiscardChanges()
    {
        SlelectRoute(currentSelectedRouteID);
    }

    public void UpdateItemContainer()
    {
        ////clear item container
        //foreach (Transform child in itemContainer.transform)
        //{
        //    Destroy(child.gameObject);
        //}

        //if (RouteManager.instance.routes.TryGetValue(currentSelectedRouteID, out RouteData route))
        //{
        //    foreach (SubRouteData SubRoute in route.SubRoutes)
        //    {
        //        if (SubRoute.endStation == currentSelectedStationPos)
        //        {
        //            foreach (ResourceAmount Resource in SubRoute.resourceTake)
        //            {
        //                GameObject newItemButton = Instantiate(itemButtonPrefab, transform);
        //                newItemButton.transform.SetParent(itemContainer.transform);
        //                newItemButton.GetComponent<ItemButton>().UpdateData(Resource, false);
        //            }
        //        }
        //    }

        //    foreach (SubRouteData SubRoute in route.SubRoutes)
        //    {
        //        if (SubRoute.endStation == currentSelectedStationPos)
        //        {
        //            foreach (ResourceAmount Resource in SubRoute.resourceTake)
        //            {
        //                GameObject newItemButton = Instantiate(itemButtonPrefab, transform);
        //                newItemButton.transform.SetParent(itemContainer.transform);
        //                newItemButton.GetComponent<ItemButton>().UpdateData(Resource, true);
        //            }
        //        }
        //    }
        //}
    }

    public void AddItem()
    {
        GameObject newItemButton = Instantiate(itemButtonPrefab, itemContainer.transform);
        newItemButton.transform.SetParent(routeContainer);
        //newItemButton.GetComponent<ItemButton>().UpdateData(routeID);
    }

    public void ApplyEdits()
    {
        RouteManager.instance.routes[currentSelectedRouteID] = currentEdditedRouteData;
        RouteManager.instance.RecalculateRoute(currentSelectedRouteID);
    }
}
