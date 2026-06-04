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

    public int currentSelectedRouteID;
    public int currentSelectedStationID;

    public static RouteUIManager instance;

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

    public void AddStations()
    {
        routePlannerUI.gameObject.SetActive(false);
        RouteBuilder.instance.currentRouteID = currentSelectedRouteID;
        RouteBuilder.instance.Enabled = true;
        routeBuilderUI.SetActive(true);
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
                StationData station = StationManager.Instance.StationDataMap[SubRoutes.startStation];

                GameObject newItemButton = Instantiate(stationButtonPrefab, routePlannerUI.transform);
                newItemButton.transform.SetParent(stationContainer.transform);
                newItemButton.GetComponent<StationButton>().UpdateData(SubRoutes.startStation, station.StationName);
            }
        }
    }

    //public void UpdateItemContainer()
    //{
    //    //clear item container
    //    foreach (Transform child in itemContainer.transform)
    //    {
    //        Destroy(child.gameObject);
    //    }
    //    //add items to item container
    //    foreach (Item item in ItemManager.Instance.Items)
    //    {
    //        GameObject newItemButton = Instantiate(itemButtonPrefab, transform);
    //        newItemButton.transform.SetParent(itemContainer.transform);
    //        newItemButton.GetComponent<ItemButton>().UpdateData(item.ID, item.itemName);
    //    }
    //}
}
