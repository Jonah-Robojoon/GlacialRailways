using Mono.Cecil;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEditorInternal.Profiling.Memory.Experimental;
using UnityEngine;

public class RouteUIManager : MonoBehaviour
{
    [SerializeField] private GameObject routeButtonPrefab;
    [SerializeField] private GameObject stationButtonPrefab;
    [SerializeField] private GameObject itemButtonPrefab;
    [SerializeField] private GameObject TrainSelectPrefab;

    [SerializeField] private GameObject TrainSelectWindow;

    [SerializeField] private Transform trainContainer;
    [SerializeField] private Transform routeContainer;
    [SerializeField] private GameObject stationContainer;
    [SerializeField] private GameObject itemContainer;

    [SerializeField] private GameObject routeBuilderUI;
    [SerializeField] private GameObject routePlannerUI;

    [SerializeField] private ResourceScript startitem;

    public List<Locomotive> Trains = new List<Locomotive>();

    private List<GameObject> TrainSelectObjects = new List<GameObject>();

    public Locomotive SelectedLocomotive;

    public int currentSelectedRouteID;
    public int currentSelectedStationIndex;
    private int currentSelectedGiveStationIndex;

    public static RouteUIManager instance;

    private RouteData currentEdditedRouteData;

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
    public void SpawnTrainSelect()
    {
        foreach (GameObject a in TrainSelectObjects)
        {
            Destroy(a);
        }
        TrainSelectWindow.SetActive(true);
        {
            foreach (Locomotive Train in Trains)
            {
                GameObject t = Instantiate(TrainSelectPrefab, trainContainer);
                TrainSelect select = t.GetComponent<TrainSelect>();
                select.Instantiate(Train);
                TrainSelectObjects.Add(t);
            }
        }
    }
    public void CloseTrainSelect()
    {
        TrainSelectWindow.SetActive(false);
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
                resourceTake = subRoute.resourceTake != null ? new List<ResourceAmount>(subRoute.resourceTake) : new List<ResourceAmount>(),
                resourceGive = subRoute.resourceGive != null ? new List<ResourceAmount>(subRoute.resourceGive) : new List<ResourceAmount>(),
                startExitAngle = subRoute.startExitAngle,
                endEntryAngle = subRoute.endEntryAngle
            };

            newRoute.SubRoutes.Add(newsuprouteData);
        }

        currentEdditedRouteData = newRoute;

        UpdateStationContainer();
        SelectStation(0);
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
            StationData station = StationManager.Instance.StationDataMap[SubRoutes.endStation];

            GameObject newStationButton = Instantiate(stationButtonPrefab, routePlannerUI.transform);
            newStationButton.transform.SetParent(stationContainer.transform);
            newStationButton.GetComponent<StationButton>().UpdateData(SubRoutes.endStation, station.StationName);
            newStationButton.GetComponent<StationButton>().stationPos = SubRoutes.endStation;
            newStationButton.GetComponent<StationButton>().orderID = orderID;

            orderID++;
        }
    }

    public void DiscardChanges()
    {
        SlelectRoute(currentSelectedRouteID);
    }




    //For the selected station instates the Button for the items to take and give
    public void UpdateItemContainer()
    {
        Debug.Log("Updating item container for station " + currentSelectedStationIndex + " in route " + currentSelectedRouteID);
        //clear item container
        foreach (Transform child in itemContainer.transform)
        {
            Destroy(child.gameObject);
        }

        SubRouteData subroute = currentEdditedRouteData.SubRoutes[currentSelectedStationIndex];

        // Get the DispersePoint and the totalTakeItems and totalGiveItems lists
        DispersePoint dispersePoint = StationManager.Instance.Stations[subroute.startStation].gameObject.GetComponent<DispersePoint>();
        List<ResourceScript> takeItems = dispersePoint.totalTakeItems;
        List<ResourceScript> giveItems = dispersePoint.totalGiveItems;

        if (currentEdditedRouteData.SubRoutes[currentSelectedGiveStationIndex].resourceGive != null)
        {
            // Debug.Log("Updating item container for station " + currentSelectedGiveStationIndex + " with " + currentEdditedRouteData.SubRoutes[currentSelectedGiveStationIndex].resourceGive.Count + " items to give.");
            foreach (var itemGive in currentEdditedRouteData.SubRoutes[currentSelectedGiveStationIndex].resourceGive)
            {
                GameObject newItemButton = Instantiate(itemButtonPrefab, itemContainer.transform);
                newItemButton.transform.SetParent(itemContainer.transform);
                newItemButton.GetComponent<ItemButton>().UpdateData(itemGive, true, giveItems);
                newItemButton.GetComponent<ItemButton>().AllowChanged = true;
            }
        }

        if (currentEdditedRouteData.SubRoutes[currentSelectedStationIndex].resourceTake != null)
        {
            // Debug.Log("Updating item container for station " + currentSelectedStationIndex + " with " + currentEdditedRouteData.SubRoutes[currentSelectedStationIndex].resourceTake.Count + " items to take.");
            foreach (var itemTake in currentEdditedRouteData.SubRoutes[currentSelectedStationIndex].resourceTake)
            {
                GameObject newItemButton = Instantiate(itemButtonPrefab, itemContainer.transform);
                newItemButton.transform.SetParent(itemContainer.transform);
                newItemButton.GetComponent<ItemButton>().UpdateData(itemTake, false, takeItems);
                newItemButton.GetComponent<ItemButton>().AllowChanged = true;
            }
        }

    }

    public void AddItem()
    {
        SubRouteData subroute = currentEdditedRouteData.SubRoutes[currentSelectedStationIndex];

        DispersePoint dispersePoint = StationManager.Instance.Stations[subroute.startStation].gameObject.GetComponent<DispersePoint>();

        ResourceScript startitem = dispersePoint.totalTakeItems.FirstOrDefault();

        ResourceAmount StartResource = new ResourceAmount
        {
            amount = 0,
            resource = startitem
        };

        if (subroute.resourceTake == null)
        {
            subroute.resourceTake = new List<ResourceAmount>();
        }

        subroute.resourceTake.Add(StartResource);

        currentEdditedRouteData.SubRoutes[currentSelectedStationIndex] = subroute;

        UpdateItemContainer();
    }

    public void ApplyEdits()
    {
        RouteManager.instance.routes[currentSelectedRouteID] = currentEdditedRouteData;
        RouteManager.instance.RecalculateRoute(currentSelectedRouteID);
    }

    public void SelectStation(int StationOrderID)
    {
        currentSelectedStationIndex = StationOrderID;

        currentSelectedGiveStationIndex = currentSelectedStationIndex;
        if (currentSelectedStationIndex == 0 && currentEdditedRouteData.SubRoutes.Count > 1) { currentSelectedGiveStationIndex = currentEdditedRouteData.SubRoutes.Count - 1; }
        else { currentSelectedGiveStationIndex = currentSelectedStationIndex - 1; }

        if (currentEdditedRouteData.SubRoutes.Count == 1) { currentSelectedGiveStationIndex = currentSelectedStationIndex; }

        UpdateItemContainer();
    }

    public void AddTrainToRoute()
    {
        TrainManager.instance.AddTrain(currentSelectedRouteID);
    }

    public void UpdateItem(ResourceAmount resourceAmount, ResourceAmount newResourceAmount, bool give, bool changeGiveTake)
    {
        SubRouteData takeSubroute = currentEdditedRouteData.SubRoutes[currentSelectedStationIndex];
        SubRouteData giveSubroute = currentEdditedRouteData.SubRoutes[currentSelectedGiveStationIndex];
        Debug.Log("Updating item " + "Change?: " + changeGiveTake + " is the new one giving?: " + give + "  || old resource: " + resourceAmount.resource.name + " with amount " + resourceAmount.amount + " to new resource: " + newResourceAmount.resource.name + " with amount " + newResourceAmount.amount + " || current Take startStation:  " + takeSubroute.startStation + " current Give startStation: " + giveSubroute.startStation + " ||  in route " + currentSelectedRouteID);

        if (changeGiveTake)
        {
            if (give)
            {
                // Debug.Log("set item to Give");
                // REMOVE
                Debug.Log("removing item " + resourceAmount.resource.name + " with amount " + resourceAmount.amount + " from take list of station " + currentSelectedStationIndex);
                takeSubroute.resourceTake.Remove(resourceAmount);

                // ADD

                SubRouteData subroute = currentEdditedRouteData.SubRoutes[currentSelectedStationIndex];

                DispersePoint dispersePoint = StationManager.Instance.Stations[subroute.startStation].gameObject.GetComponent<DispersePoint>();
                ResourceScript newItem = dispersePoint.totalGiveItems.FirstOrDefault(); ;

                newResourceAmount.resource = newItem;

                Debug.Log("Adding item " + newResourceAmount.resource.name + " with amount " + newResourceAmount.amount + " to give list of station " + currentSelectedGiveStationIndex);

                if (giveSubroute.resourceGive == null) giveSubroute.resourceGive = new List<ResourceAmount>();
                giveSubroute.resourceGive.Add(newResourceAmount);
            }
            else
            {
                // Debug.Log("set item to Take");
                // REMOVE
                giveSubroute.resourceGive.Remove(resourceAmount);

                // ADD

                SubRouteData subroute = currentEdditedRouteData.SubRoutes[currentSelectedStationIndex];

                DispersePoint dispersePoint = StationManager.Instance.Stations[subroute.startStation].gameObject.GetComponent<DispersePoint>();
                ResourceScript newItem = dispersePoint.totalTakeItems.FirstOrDefault(); ;

                newResourceAmount.resource = newItem;

                Debug.Log("Adding item " + newResourceAmount.resource.name + " with amount " + newResourceAmount.amount + " to take list of station " + currentSelectedStationIndex);


                if (takeSubroute.resourceTake == null) takeSubroute.resourceTake = new List<ResourceAmount>();
                takeSubroute.resourceTake.Add(newResourceAmount);
            }
        }
        else
        {
            if (give)
            {
                giveSubroute.resourceGive.Remove(resourceAmount);
                giveSubroute.resourceGive.Add(newResourceAmount);
            }
            else
            {
                takeSubroute.resourceTake.Remove(resourceAmount);
                takeSubroute.resourceTake.Add(newResourceAmount);
            }
        }

        // APPLY
        currentEdditedRouteData.SubRoutes[currentSelectedGiveStationIndex] = giveSubroute;
        currentEdditedRouteData.SubRoutes[currentSelectedStationIndex] = takeSubroute;

        UpdateItemContainer();
    }
}
