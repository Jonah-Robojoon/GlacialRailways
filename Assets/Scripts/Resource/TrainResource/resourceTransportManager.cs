using JetBrains.Annotations;
using NUnit;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class resourceTransportManager : MonoBehaviour
{
    Dictionary<int, StationDictionary> routeResource = new Dictionary<int, StationDictionary>();

    public static resourceTransportManager Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

    }


    public List<ResourceAmount> GiveResourceToStation(int routeID, List<ResourceAmount> listOfResrourcesToGive, int SubdataIndex)
    {
        List<ResourceAmount> givenResources = new List<ResourceAmount>();
        // use endStation of the subdata
        Vector2 endStationPos = RouteManager.instance.routes[routeID].SubRoutes[SubdataIndex].endStation;
        Station staionScript = StationManager.Instance.Stations[endStationPos];
        GameObject stationGameobject = staionScript.gameObject;

        //routeResource.TryGetValue(routeID, out StationDictionary stationDictionary);
        //stationDictionary.stationResources.TryGetValue(SubdataIndex, out Resources resources);

        List<ResourceAmount> resourcesToGive = RouteManager.instance.routes[routeID].SubRoutes[SubdataIndex].resourceGive;

        foreach (ResourceAmount resource in resourcesToGive)
        {
            foreach (ResourceAmount give in listOfResrourcesToGive)
            {
                if (give.resource == resource.resource)
                {
                    int amountToGiveClampted = Mathf.Min(give.amount, resource.amount);
                    ResourceAmount amountToGiveStoage = new ResourceAmount { amount = amountToGiveClampted, resource = resource.resource };
                    stationGameobject.GetComponent<StationProcesser>()._storage.AddResource(amountToGiveStoage);
                    givenResources.Add(amountToGiveStoage);
                }
            }
        }
        return givenResources;
    }

    public List<ResourceAmount> TakeResourceFromStation(int routeID, int trainID, int SubdataIndex)
    {
        List<ResourceAmount> takenResources = new List<ResourceAmount>();

        // use startStation of the subdata
        Vector2 startStationPos = RouteManager.instance.routes[routeID].SubRoutes[SubdataIndex].startStation;
        Station staionScript = StationManager.Instance.Stations[startStationPos];
        GameObject stationGameobject = staionScript.gameObject;

        //routeResource.TryGetValue(routeID, out StationDictionary stationDictionary);
        //stationDictionary.stationResources.TryGetValue(SubdataIndex, out Resources resources);

        List<ResourceAmount> resourcesToTake = RouteManager.instance.routes[routeID].SubRoutes[SubdataIndex].resourceTake;

        int takeAdder = 0;

        foreach (ResourceAmount resource in resourcesToTake)
        {
            for (int i = SubdataIndex + 1; ; i = (i + 1) % RouteManager.instance.routes[routeID].SubRoutes.Count)
            {

                Vector2 giveStationPos = RouteManager.instance.routes[routeID].SubRoutes[i].startStation;
                Station startStaionScript = StationManager.Instance.Stations[giveStationPos];
                GameObject giveStationGameobject = startStaionScript.gameObject;

                if (giveStationGameobject.GetComponent<StationProcesser>() != null)
                {
                    // if its a station
                    StationProcesser giveStationProcesser = giveStationGameobject.GetComponent<StationProcesser>();

                    foreach (ResourceAmount Give in RouteManager.instance.routes[routeID].SubRoutes[SubdataIndex].resourceGive)
                    {

                        if (takeAdder == resource.amount)
                        {
                            break;
                        }

                        if (Give.resource == resource.resource)
                        {
                            // check if the train has already given the required amount of resource to the station
                            giveStationProcesser._storage.RequestGive.TryGetValue(trainID, out List<ResourceAmount> alreaddyGaveAmount);
                            int alreaddyGaveAmountTotal = 0;
                            foreach (ResourceAmount GaveAmount in alreaddyGaveAmount)
                            {
                                if (GaveAmount.resource == resource.resource)
                                {
                                    alreaddyGaveAmountTotal += GaveAmount.amount;
                                }
                            }

                            if (alreaddyGaveAmountTotal == Give.amount)
                            {
                                break;
                            } else if (alreaddyGaveAmountTotal > Give.amount)
                            {
                                Debug.LogError("Train " + trainID + " has already given more than the required amount of " + Give.resource.name + " to station " + giveStationProcesser._buildingPrefab.name);
                                break;
                            }

                            int avalable = giveStationProcesser._ghostStorage.GetAvailableSpace(resource);
                            int amountToGive = Mathf.Min(avalable, (Give.amount - alreaddyGaveAmountTotal));
                            int amountToGiveClampted = Mathf.Clamp(amountToGive, 0, resource.amount);

                            takeAdder += amountToGiveClampted;

                            ResourceAmount amountToGiveGhostStoage = new ResourceAmount {amount = amountToGiveClampted , resource = resource.resource};

                            giveStationProcesser._ghostStorage.AddResource(amountToGiveGhostStoage);

                            giveStationProcesser._storage.RequestGive.TryGetValue(trainID, out List<ResourceAmount> ListToAdd);
                            ListToAdd.Add(amountToGiveGhostStoage);
                        }
                    }

                }
                else
                {
                    // if its soemthign else like selling point
                }


                if (i == SubdataIndex - 1)
                    break;
            }

            ResourceAmount amountToTake = new ResourceAmount { amount = takeAdder, resource = resource.resource };

            if (stationGameobject.GetComponent<StationProcesser>() != null)
            {
                stationGameobject.GetComponent<StationProcesser>()._storage.RemoveResource(amountToTake);
                takenResources.Add(amountToTake);
            } else
            {
                // if its soemthign else like selling point
            }
        }

        return takenResources;
    }

}

public class StationDictionary
{
    public Dictionary<int, Resources> stationResources = new Dictionary<int, Resources>();
}

public class Resources
{
    public List<ResourceAmount> take = new List<ResourceAmount>();
    public List<ResourceAmount> give = new List<ResourceAmount>();
}
