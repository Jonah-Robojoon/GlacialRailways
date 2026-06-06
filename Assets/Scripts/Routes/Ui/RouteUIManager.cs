using NUnit.Framework;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using UnityEditor.Analytics;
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
        UpdateStationContainer();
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
        RouteStationEdit stationToAdd = new RouteStationEdit { Station = selectedStation, ExitAngle = exitAngle, isAdding = true , ID = stationID};
        pendingEdits[currentRouteID].Add(stationToAdd);
    }

    public void RemoveStation(int stationID)
    {
        if (pendingEdits.TryGetValue(currentSelectedRouteID, out List<RouteStationEdit> stations))
        {
            foreach (RouteStationEdit station in stations)
            {
                if (station.ID == stationID)
                {
                    pendingEdits.Remove(station.ID);
                    return;
                }
            }
        }
        RouteStationEdit stationToRemove = new RouteStationEdit {isAdding = false, ID = stationID };
        pendingEdits[currentSelectedRouteID].Add(stationToRemove);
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
        UpdateStationContainer();
    }


    public void UpdateStationContainer()
    {
        //clear station container
        foreach (Transform child in stationContainer.transform)
        {
            Destroy(child.gameObject);
        }

        if (RouteManager.instance.routes.TryGetValue(currentSelectedRouteID, out RouteData route))
        {
            foreach (SubRouteData SubRoutes in route.SubRoutes)
            {
                if (pendingEdits.TryGetValue(currentSelectedRouteID, out List<RouteStationEdit> stations))
                {
                    foreach (RouteStationEdit editStation in stations)
                    {
                        if (SubRoutes.targetStationID == editStation.ID)
                        {
                            if (!editStation.isAdding) continue;
                        }
                    }
                }

                StationData station = StationManager.Instance.StationDataMap[SubRoutes.startStation];

                GameObject newItemButton = Instantiate(stationButtonPrefab, routePlannerUI.transform);
                newItemButton.transform.SetParent(stationContainer.transform);
                newItemButton.GetComponent<StationButton>().UpdateData(SubRoutes.startStation, station.StationName);
                newItemButton.GetComponent<StationButton>().stationPos = SubRoutes.startStation;
            }
        }
    }

    public void UpdateItemContainer()
    {
        //clear item container
        foreach (Transform child in itemContainer.transform)
        {
            Destroy(child.gameObject);
        }

        if (RouteManager.instance.routes.TryGetValue(currentSelectedRouteID, out RouteData route))
        {
            foreach (SubRouteData SubRoute in route.SubRoutes)
            {
                if (SubRoute.endStation == currentSelectedStationPos)
                {
                    foreach (ResourceAmount Resource in SubRoute.resourceTake)
                    {
                        GameObject newItemButton = Instantiate(itemButtonPrefab, transform);
                        newItemButton.transform.SetParent(itemContainer.transform);
                        newItemButton.GetComponent<ItemButton>().UpdateData(Resource, false);
                    }
                }
            }

            foreach (SubRouteData SubRoute in route.SubRoutes)
            {
                if (SubRoute.endStation == currentSelectedStationPos)
                {
                    foreach (ResourceAmount Resource in SubRoute.resourceTake)
                    {
                        GameObject newItemButton = Instantiate(itemButtonPrefab, transform);
                        newItemButton.transform.SetParent(itemContainer.transform);
                        newItemButton.GetComponent<ItemButton>().UpdateData(Resource, true);
                    }
                }
            }
        }
    }

    public void AddItem()
    {
        GameObject newItemButton = Instantiate(itemButtonPrefab, itemContainer.transform);
        newItemButton.transform.SetParent(routeContainer);
        //newItemButton.GetComponent<ItemButton>().UpdateData(routeID);
    }

    private void ApplyEdits()
    {
        if (pendingEdits.TryGetValue(currentSelectedRouteID, out List<RouteStationEdit> StationsToEdit))
        {
            foreach (var station in StationsToEdit)
            {
                if (!station.isAdding)
                {
                    // delete station
                }
                else
                {
                    foreach (var resource in station.resourceGive)
                    {
                        if (!resource.isAdding)
                        {
                            // remove item
                        }
                        else
                        {
                            // overide item
                        }
                    }
                }
            }
        }
    }
}
