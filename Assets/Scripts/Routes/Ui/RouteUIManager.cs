using Mono.Cecil;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEditorInternal.Profiling.Memory.Experimental;
using UnityEngine;
using UnityEngine.UI;

public class RouteUIManager : MonoBehaviour
{
    [SerializeField] private GameObject routeButtonPrefab;
    [SerializeField] private GameObject stationButtonPrefab;
    [SerializeField] private GameObject itemButtonPrefab;
    [SerializeField] private GameObject TrainSelectPrefab;

    [SerializeField] private TechTreeLineRendere lineRendere;

    [SerializeField] private GameObject TrainSelectWindow;

    [SerializeField] private Transform trainContainer;
    [SerializeField] private Transform routeContainer;
    [SerializeField] private GameObject stationContainer;

    [SerializeField] private GameObject ImportContainer;
    [SerializeField] private GameObject ExportContainer;

    [SerializeField] private GameObject routeBuilderUI;
    [SerializeField] private GameObject routePlannerUI;

    [SerializeField] private GameObject ExportAdd;
    [SerializeField] private GameObject ImportAdd;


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

        GameObject newRouteButton = Instantiate(routeButtonPrefab, routeContainer);
        newRouteButton.transform.SetAsFirstSibling();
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
        RectTransform container = stationContainer.GetComponent<RectTransform>();

        float StationPlacePosY= container.rect.height / 4;

        float CurrentStationPosX = container.localPosition.x - (container.rect.width / 2) + 10;

        //clear station container
        foreach (Transform child in stationContainer.transform)
        {
            Destroy(child.gameObject);
        }

        Transform PreviousTransform = null;

        int orderID = 0;
        foreach (SubRouteData SubRoutes in currentEdditedRouteData.SubRoutes)
        {
            bool BottomPos = orderID % 2 == 0;
            StationData station = StationManager.Instance.StationDataMap[SubRoutes.endStation];

            GameObject newStationButton = Instantiate(stationButtonPrefab, stationContainer.transform);

            StationButton stationButton = newStationButton.GetComponent<StationButton>();


            HorizontalLayoutGroup layout =
            stationContainer.GetComponent<HorizontalLayoutGroup>();

            RectTransform parentRect =
            stationContainer.GetComponent<RectTransform>();

            float availableHeight =
                parentRect.rect.height
                - layout.padding.top
                - layout.padding.bottom;

            stationButton.UpdateData(station.StationName, BottomPos, availableHeight);
            stationButton.stationPos = SubRoutes.endStation;
            stationButton.orderID = orderID;

            Transform stationTransform = stationButton.Realstation;

            if (PreviousTransform != null)
            {
                lineRendere.TechTreeLine.Add(new TechTreeLineData
                {
                    BeginPoint = PreviousTransform,
                    PointsToGoTo = new List<Transform> { stationTransform }
                });
            }

            PreviousTransform = stationTransform;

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
        foreach (Transform child in ExportContainer.transform)
        {
            Destroy(child.gameObject);
        }
        foreach (Transform child in ImportContainer.transform)
        {
            Destroy(child.gameObject);
        }

        GameObject newImportAdd = Instantiate(ImportAdd, ImportContainer.transform);
        newImportAdd.GetComponent<Button>().onClick.AddListener(ImportAddItem);
        GameObject newExportAdd = Instantiate(ExportAdd, ExportContainer.transform);
        newExportAdd.GetComponent<Button>().onClick.AddListener(ExportAddItem);

        SubRouteData subroute = currentEdditedRouteData.SubRoutes[currentSelectedStationIndex];

        // Get the DispersePoint and the totalTakeItems and totalGiveItems lists
        DispersePoint dispersePoint = StationManager.Instance.Stations[subroute.startStation].gameObject.GetComponent<DispersePoint>();
        List<ResourceScript> takeItems = dispersePoint.totalTakeItems;
        List<ResourceScript> giveItems = dispersePoint.totalGiveItems;

       foreach (var item in takeItems)
        {
            Debug.LogWarning("Station " + currentSelectedStationIndex + " has item to take: " + item.resourceName);
        }
       foreach (var item in giveItems)
            {
            Debug.LogWarning("Station " + currentSelectedGiveStationIndex + " has item to give: " + item.resourceName);
        }

        if (currentEdditedRouteData.SubRoutes[currentSelectedGiveStationIndex].resourceGive != null)
        {
            // Debug.Log("Updating item container for station " + currentSelectedGiveStationIndex + " with " + currentEdditedRouteData.SubRoutes[currentSelectedGiveStationIndex].resourceGive.Count + " items to give.");
            foreach (var itemGive in currentEdditedRouteData.SubRoutes[currentSelectedGiveStationIndex].resourceGive)
            {
                GameObject newItemButton = Instantiate(itemButtonPrefab, ExportContainer.transform);

                newItemButton.GetComponent<ItemButton>().UpdateData(itemGive, true, giveItems);
                newItemButton.GetComponent<ItemButton>().AllowChanged = true;
                newItemButton.GetComponent<ItemButton>().Import = true;
            }
        }

        if (currentEdditedRouteData.SubRoutes[currentSelectedStationIndex].resourceTake != null)
        {
            // Debug.Log("Updating item container for station " + currentSelectedStationIndex + " with " + currentEdditedRouteData.SubRoutes[currentSelectedStationIndex].resourceTake.Count + " items to take.");
            foreach (var itemTake in currentEdditedRouteData.SubRoutes[currentSelectedStationIndex].resourceTake)
            {
                GameObject newItemButton = Instantiate(itemButtonPrefab, ImportContainer.transform);

                newItemButton.GetComponent<ItemButton>().UpdateData(itemTake, false, takeItems);
                newItemButton.GetComponent<ItemButton>().AllowChanged = true;
                newItemButton.GetComponent<ItemButton>().Import = false;
            }
        }

    }

    public void ExportAddItem()
    {
        SubRouteData subroute = currentEdditedRouteData.SubRoutes[currentSelectedGiveStationIndex];

        DispersePoint dispersePoint = StationManager.Instance.Stations[subroute.startStation].gameObject.GetComponent<DispersePoint>();

        ResourceScript startitem = dispersePoint.totalGiveItems.FirstOrDefault();

        ResourceAmount StartResource = new ResourceAmount
        {
            amount = 0,
            resource = startitem
        };

        if (subroute.resourceGive == null)
        {
            subroute.resourceGive = new List<ResourceAmount>();
        }

        subroute.resourceGive.Add(StartResource);

        currentEdditedRouteData.SubRoutes[currentSelectedGiveStationIndex] = subroute;

        UpdateItemContainer();
    }
    public void ImportAddItem()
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


        // APPLY
        currentEdditedRouteData.SubRoutes[currentSelectedGiveStationIndex] = giveSubroute;
        currentEdditedRouteData.SubRoutes[currentSelectedStationIndex] = takeSubroute;

        UpdateItemContainer();
    }
}
