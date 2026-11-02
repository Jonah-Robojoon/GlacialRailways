using Mono.Cecil;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEditorInternal.Profiling.Memory.Experimental;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using NUnit.Framework.Constraints;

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

    [SerializeField] private TextMeshProUGUI StorageUsedText;
    [SerializeField] private TextMeshProUGUI StationName;
    [SerializeField] private TextMeshProUGUI AmountOfStations;
    [SerializeField] private TextMeshProUGUI StorageCapacityText;
    [SerializeField] private TextMeshProUGUI TrainCountText;

    [SerializeField] private List<GameObject> Stage1;
    [SerializeField] private List<GameObject> Stage2;

    [SerializeField]private GameObject Stage1Button;
    [SerializeField] private GameObject Stage2Button;

    [SerializeField] private SelectRouteWindow RouteWindow;
    [SerializeField] private TrainAddWindow TrainWindow;


    private bool isStage1Active = false;
    private bool isStage2Active = false;

    [SerializeField] private Slider StorageUsedSlider;

    [SerializeField] private ResourceScript startitem;

    public List<Locomotive> Trains = new List<Locomotive>();

    private List<GameObject> TrainSelectObjects = new List<GameObject>();

    public Locomotive SelectedLocomotive;

    public int currentSelectedRouteID;
    public int currentSelectedStationIndex;
    private int currentSelectedGiveStationIndex;

    private int currentUsedStorage = 0;

    private List<ResourceAmount> currentResourcesinTrain = new List<ResourceAmount>();

    public static RouteUIManager instance;

    bool FirstRoute= true;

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
    void Start()
    {
        ActivateStages();
    }

    private void UpdateUIContent()
    {
        if (isStage2Active == false)
        {
            return;
        }

        StorageUsedText.text = currentUsedStorage.ToString();
        Station station = StationManager.Instance.Stations[currentEdditedRouteData.SubRoutes[currentSelectedStationIndex].startStation];
        StationName.text = station.name;

        if (currentEdditedRouteData.SubRoutes != null)
        {
            AmountOfStations.text = currentEdditedRouteData.SubRoutes.Count.ToString();
        }
        StorageCapacityText.text = 520.ToString();
        TrainCountText.text = currentEdditedRouteData.amountOfTrains.ToString();
        // change later
        StorageUsedSlider.value = 0.2f;
    }
    private bool IsSaved()
    {

        if (FirstRoute == true)
        {
            FirstRoute = false;
            Debug.LogWarning("First route is being saved for the first time.");
            return true;
        }

        RouteData SavedData = RouteManager.instance.routes[currentSelectedRouteID];
        RouteData EditedData = currentEdditedRouteData;

        if (SavedData.name != EditedData.name)
        {
            Debug.LogWarning(SavedData.name + "+" + EditedData.name);
            return false;
        }

        if (SavedData.amountOfTrains != EditedData.amountOfTrains)
        {
            Debug.LogWarning(SavedData.amountOfTrains + "+" + EditedData.amountOfTrains);
            return false;
        }
        if (SavedData.ID != EditedData.ID)
        {
            Debug.LogWarning(SavedData.ID + "+" + EditedData.ID);
            return false;
        }
        if (SavedData.SubRoutes.Count != EditedData.SubRoutes.Count)
        {
            Debug.LogWarning(SavedData.SubRoutes.Count + "+" + EditedData.SubRoutes.Count);
            return false;
        }
        if (SavedData.TrainIDs.Count != EditedData.TrainIDs.Count)
        {
            Debug.LogWarning(SavedData.TrainIDs.Count + "+" + EditedData.TrainIDs.Count);
            return false;
        }




        for (int i = 0; i < EditedData.SubRoutes.Count; i++)
        {
            SubRouteData edited = EditedData.SubRoutes[i];
            SubRouteData saved = SavedData.SubRoutes[i];

            if (edited.startStation != saved.startStation ||
                edited.startExitAngle != saved.startExitAngle ||
                edited.endEntryAngle != saved.endEntryAngle)
            {
                Debug.LogWarning(
                    $"Mismatch at {i}: " +
                    $"StartStation: {edited.startStation} / {saved.startStation}, " +
                    $"ExitAngle: {edited.startExitAngle} / {saved.startExitAngle}, " +
                    $"EntryAngle: {edited.endEntryAngle} / {saved.endEntryAngle}"
);
                return false;
            }

            if (!ResourceListsMatch(saved.resourceTake, edited.resourceTake))
            {
                Debug.LogWarning("ResourceTake mismatch at index " + i);
                return false;
            }

            if (!ResourceListsMatch(saved.resourceGive, edited.resourceGive))
            {
                Debug.LogWarning("ResourceGive mismatch at index " + i);
                return false;
            }
        }
        for (int i  = 0; i < EditedData.TrainIDs.Count; i++)
        {
            if (EditedData.TrainIDs[i] != SavedData.TrainIDs[i])
            {
                Debug.LogWarning("TrainID mismatch at index " + i);
                return false;
            }
        }

        Debug.LogWarning("Route is saved. No changes detected.");
        return true;
    }
    private bool ResourceListsMatch(List<ResourceAmount> saved, List<ResourceAmount> edited)
    {
        int savedCount = saved?.Count ?? 0;
        int editedCount = edited?.Count ?? 0;

        if (savedCount != editedCount)
            return false;

        bool[] matched = new bool[savedCount];

        foreach (ResourceAmount editedResource in edited ?? new List<ResourceAmount>())
        {
            bool found = false;

            for (int i = 0; i < savedCount; i++)
            {
                if (!matched[i] &&
                    saved[i].resource == editedResource.resource &&
                    saved[i].amount == editedResource.amount)
                {
                    matched[i] = true;
                    found = true;
                    break;
                }
            }

            if (!found)
                return false;
        }

        return true;
    }
    private void ActivateStages()
    {
        if (isStage1Active == false)
        {
            foreach (GameObject stage in Stage1)
            {
                stage.SetActive(false);
            }
            Stage1Button.SetActive(false);
        }
        if (isStage2Active == false)
        {
            foreach (GameObject stage in Stage2)
            {
                stage.SetActive(false);
            }
            Stage2Button.SetActive(false);
        }
        if (isStage1Active == true)
        {
            foreach (GameObject stage in Stage1)
            {
                stage.SetActive(true);
            }
            Stage1Button.SetActive(true);
        }
        if (isStage2Active == true)
        {
            foreach (GameObject stage in Stage2)
            {
                stage.SetActive(true);
            }
            Stage1Button.SetActive(false);
            Stage2Button.SetActive(true);
        }
    }


    public void DisableUI()
    {
        routePlannerUI.gameObject.SetActive(false);
        MainUI.instance.EnableMainUI();
    }
    public void EnableUI()
    {
        routePlannerUI.gameObject.SetActive(true);
    }
    public void AddRoute()
    {
        int routeID = RouteManager.instance.AddRoute();

        if (FirstRoute == true)
        {
            currentSelectedRouteID = routeID;
            SlelectRoute(currentSelectedRouteID);
        }
        else
        {
            RouteWindow.OpenWindow(routeID);
        }

            GameObject newRouteButton = Instantiate(routeButtonPrefab, routeContainer);
        //newRouteButton.transform.SetAsLastSibling();
        newRouteButton.GetComponent<RouteButton>().UpdateData(routeID);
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
        if (currentEdditedRouteData.SubRoutes != null)
        {
            if (currentEdditedRouteData.SubRoutes.Count > 0)
            {
                Debug.LogWarning("Stage 2 is now active because there are subroutes.");
                isStage2Active = true;
            }
        }
        ActivateStages();
        UpdateStationContainer();
        UpdateUIContent();
    }


    private void CalculateTrainStorage()
    {
        currentUsedStorage = 0;
        currentResourcesinTrain.Clear();
        for (int i = 0; i < currentEdditedRouteData.SubRoutes.Count; i++)
        {
            if (currentEdditedRouteData.SubRoutes[i].resourceTake != null)
            {
                if (currentEdditedRouteData.SubRoutes[i].resourceTake.Count > 0)
                {
                    foreach (ResourceAmount resourcestatiom in currentEdditedRouteData.SubRoutes[i].resourceTake)
                    {
                        int totalAmount = resourcestatiom.amount;
                        currentUsedStorage += totalAmount;
                        if (totalAmount > 0)
                        {
                            bool resourceExistsInTrain = false;
                            foreach (ResourceAmount resourceAmount in currentResourcesinTrain)
                            {
                                if (resourceAmount.resource == resourcestatiom.resource)
                                {
                                    resourceAmount.amount += totalAmount;
                                    resourceExistsInTrain = true;
                                    break;
                                }
                            }
                            if (!resourceExistsInTrain)
                            {
                                ResourceAmount newResourceAmount = new ResourceAmount
                                {
                                    resource = resourcestatiom.resource,
                                    amount = totalAmount
                                };
                                currentResourcesinTrain.Add(newResourceAmount);
                            }
                        }
                    }
                }
            }

            if (currentEdditedRouteData.SubRoutes[i].resourceGive != null)
            {
                if (currentEdditedRouteData.SubRoutes[i].resourceGive.Count > 0)
                {
                    foreach (ResourceAmount resourcegive in currentEdditedRouteData.SubRoutes[i].resourceGive)
                    {
                        int totalAmount = resourcegive.amount;
                        if (totalAmount > 0)
                        {
                            foreach (ResourceAmount resourceAmount in currentResourcesinTrain)
                            {
                                if (resourceAmount.resource == resourcegive.resource)
                                {
                                    int ResourceAmountInTrain = resourceAmount.amount;

                                    if (ResourceAmountInTrain <= totalAmount)
                                    {
                                        totalAmount -= ResourceAmountInTrain;
                                        currentUsedStorage -= ResourceAmountInTrain;
                                        currentResourcesinTrain.Remove(resourceAmount);
                                    }
                                    if (ResourceAmountInTrain > totalAmount)
                                    {
                                        resourceAmount.amount -= totalAmount;
                                        currentUsedStorage -= totalAmount;
                                        totalAmount = 0;
                                        break;
                                    }
                                    if (totalAmount <= 0)
                                    {
                                        break;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            if (i == currentSelectedStationIndex)
            {
                Debug.LogWarning(i + ", " + currentSelectedStationIndex);
                UpdateUIContent();
                return;
            }

        }
        UpdateUIContent();
    }

    public void RemoveStation(int targetOrderID)
    {
        currentEdditedRouteData.SubRoutes.RemoveAt(targetOrderID);

        if (currentEdditedRouteData.SubRoutes != null)
        {
            Debug.LogWarning("Checking if Stage 2 should be active after removing a station.");
            if (currentEdditedRouteData.SubRoutes.Count > 0)
            {
                Debug.LogWarning("Stage 2 is now active because there are still subroutes after removal.");
                isStage2Active = true;
            }
        }
        ActivateStages();
        UpdateStationContainer();
        UpdateUIContent();
    }

    public void StopStationsAdding()
    {
        RouteBuilder.instance.Enabled = false;
        routeBuilderUI.SetActive(false);
        routePlannerUI.gameObject.SetActive(true);
        UpdateStationContainer();
    }

    public void IgnoreChanges()
    {
        currentEdditedRouteData = RouteManager.instance.routes[currentSelectedRouteID];
    }
   


    public void SlelectRoute(int routeID)
    {
        bool save = IsSaved();

        Debug.Log("Is the current route saved? " + save);
        if (save == false)
        {
            RouteWindow.OpenWindow(routeID);
        }
        if (save == true)
        {
            isStage2Active = false;


            isStage1Active = true;

            ActivateStages();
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
    }


    public void SaveSelectRoute(int routeID)
    {
        ApplyEdits();
        RouteManager.instance.RecalculateRoute(currentSelectedRouteID);
        SlelectRoute(routeID);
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
        if (currentEdditedRouteData.SubRoutes != null)
        {
            if (currentEdditedRouteData.SubRoutes.Count > 0)
            {

                isStage2Active = true;
            }
        }
        ActivateStages();
    }

    public void DiscardChanges()
    {
        SlelectRoute(currentSelectedRouteID);
    }




    //For the selected station instates the Button for the items to take and give
    public void UpdateItemContainer()
    {
        if (isStage2Active == false)
        {
            return;
        }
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

        if (currentEdditedRouteData.SubRoutes[currentSelectedGiveStationIndex].resourceGive != null)
        {
            // Debug.Log("Updating item container for station " + currentSelectedGiveStationIndex + " with " + currentEdditedRouteData.SubRoutes[currentSelectedGiveStationIndex].resourceGive.Count + " items to give.");
            foreach (var itemGive in currentEdditedRouteData.SubRoutes[currentSelectedGiveStationIndex].resourceGive)
            {
                GameObject newItemButton = Instantiate(itemButtonPrefab, ImportContainer.transform);

                newItemButton.GetComponent<ItemButton>().UpdateData(itemGive, true, giveItems);
                newItemButton.GetComponent<ItemButton>().AllowChanged = true;
                newItemButton.GetComponent<ItemButton>().Import = false;
            }
        }

        if (currentEdditedRouteData.SubRoutes[currentSelectedStationIndex].resourceTake != null)
        {
            // Debug.Log("Updating item container for station " + currentSelectedStationIndex + " with " + currentEdditedRouteData.SubRoutes[currentSelectedStationIndex].resourceTake.Count + " items to take.");
            foreach (var itemTake in currentEdditedRouteData.SubRoutes[currentSelectedStationIndex].resourceTake)
            {
                GameObject newItemButton = Instantiate(itemButtonPrefab, ExportContainer.transform);

                newItemButton.GetComponent<ItemButton>().UpdateData(itemTake, false, takeItems);
                newItemButton.GetComponent<ItemButton>().AllowChanged = true;
                newItemButton.GetComponent<ItemButton>().Import = true;
            }
        }

        CalculateTrainStorage();

    }

    public void ImportAddItem()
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



        subroute.resourceGive.Add(StartResource); // reverse Import to Give because the perspective changes from station to train

        currentEdditedRouteData.SubRoutes[currentSelectedGiveStationIndex] = subroute;

        UpdateItemContainer();
    }
    public void ExportAddItem()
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

        subroute.resourceTake.Add(StartResource);  // reverse Export to Take because the perspective changes from station to train

        currentEdditedRouteData.SubRoutes[currentSelectedStationIndex] = subroute;

        UpdateItemContainer();
    }

    public void ApplyEdits()
    {
        Debug.LogWarning("Applying edits to route ID: " + currentSelectedRouteID);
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
        UpdateUIContent();
    }

    public void AddTrainToRoute()
    {
        bool Saved = IsSaved();

        if (Saved == false)
        {
            TrainWindow.OpenWindow();
            return;
        }
        if (Saved == true)
        {
            bool hasItems = currentEdditedRouteData.SubRoutes.Any(subroute =>
            (subroute.resourceGive != null && subroute.resourceGive.Count > 0) ||
            (subroute.resourceTake != null && subroute.resourceTake.Count > 0)
            );

            if (!hasItems)
            {
                Debug.LogWarning("Cannot add train to route with no import or export items.");
                return;
            }
            TrainManager.instance.AddTrain(currentSelectedRouteID);
            RouteData route = RouteManager.instance.routes[currentSelectedRouteID];
            route.amountOfTrains++;
            RouteManager.instance.routes[currentSelectedRouteID] = route;
        }
    }

    public void UpdateItem(ResourceAmount resourceAmount, ResourceAmount newResourceAmount, bool Import)
    {

        SubRouteData takeSubroute = currentEdditedRouteData.SubRoutes[currentSelectedStationIndex];
        SubRouteData giveSubroute = currentEdditedRouteData.SubRoutes[currentSelectedGiveStationIndex];


        if (Import == false)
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
