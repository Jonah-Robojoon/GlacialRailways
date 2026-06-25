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


    public List<ResourceAmount> GiveResourceToStation(int routeID, int trainID, List<ResourceAmount> listOfResrourcesToGive, int SubdataIndex)
    {

        List<ResourceAmount> givenResources = new List<ResourceAmount>();
        // use endStation of the subdata
        Vector2 endStationPos = RouteManager.instance.routes[routeID].SubRoutes[SubdataIndex].endStation;
        Station staionScript = StationManager.Instance.Stations[endStationPos];
        GameObject stationGameobject = staionScript.gameObject;

        //routeResource.TryGetValue(routeID, out StationDictionary stationDictionary);
        //stationDictionary.stationResources.TryGetValue(SubdataIndex, out Resources resources);

        List<ResourceAmount> resourcesToGive = RouteManager.instance.routes[routeID].SubRoutes[SubdataIndex].resourceGive;

        if (stationGameobject.GetComponent<StationProcesser>() != null)
        {
            foreach (ResourceAmount resource in resourcesToGive)
            {
                foreach (ResourceAmount give in listOfResrourcesToGive)
                {
                    if (give.resource == resource.resource)
                    {
                        int amountToGiveClampted = Mathf.Min(give.amount, resource.amount);
                        ResourceAmount amountToGiveStoage = new ResourceAmount { amount = amountToGiveClampted, resource = resource.resource };
                        stationGameobject.GetComponent<StationProcesser>()._storage.AddResource(amountToGiveStoage);
                        // remove the resource from the list of RequestGive
                        stationGameobject.GetComponent<StationProcesser>()._storage.RequestGive.Remove(trainID);
                        givenResources.Add(amountToGiveStoage);
                    }
                }
            }
        }
        else
        {
            foreach (ResourceAmount resource in resourcesToGive)
            {
                foreach (ResourceAmount give in listOfResrourcesToGive)
                {
                    if (give.resource == resource.resource)
                    {
                        int amountToGiveClampted = Mathf.Min(give.amount, resource.amount);
                        ResourceAmount amountToGiveStoage = new ResourceAmount { amount = amountToGiveClampted, resource = resource.resource };
                        stationGameobject.GetComponentInChildren<Storage>().AddResource(amountToGiveStoage);
                        // remove the resource from the list of RequestGive
                        stationGameobject.GetComponentInChildren<Storage>().RequestGive.Remove(trainID);
                        givenResources.Add(amountToGiveStoage);
                    }
                }
            }
        }
        return givenResources;
    }

    public List<ResourceAmount> TakeResourceFromStation(int routeID, int trainID, int SubdataIndex)
    {
        Debug.Log("Taking resources from station for routeID: " + routeID + " trainID: " + trainID + " SubdataIndex: " + SubdataIndex);
        List<ResourceAmount> takenResources = new List<ResourceAmount>();

        // use startStation of the subdata
        Vector2 startStationPos = RouteManager.instance.routes[routeID].SubRoutes[SubdataIndex].startStation;
        Station staionScript = StationManager.Instance.Stations[startStationPos];
        GameObject stationGameobject = staionScript.gameObject;

        //routeResource.TryGetValue(routeID, out StationDictionary stationDictionary);
        //stationDictionary.stationResources.TryGetValue(SubdataIndex, out Resources resources);

        List<ResourceAmount> resourcesToTake = RouteManager.instance.routes[routeID].SubRoutes[SubdataIndex].resourceTake;

        int takeAdder = 0;

        int loopProtector = 0;
        foreach (ResourceAmount resource in resourcesToTake)
        {
            loopProtector++;
            int loopProtector2 = 0;
            for (int i = SubdataIndex; ; i = (i + 1) % RouteManager.instance.routes[routeID].SubRoutes.Count)
            {
                Debug.Log("Checking station " + i + " for resource " + resource.resource.name);
                loopProtector2++;
                Vector2 giveStationPos = RouteManager.instance.routes[routeID].SubRoutes[i].endStation;
                Station startStaionScript = StationManager.Instance.Stations[giveStationPos];
                GameObject giveStationGameobject = startStaionScript.gameObject;

                if (giveStationGameobject.GetComponent<StationProcesser>() != null)
                {
                    // if its a station
                    StationProcesser giveStationProcesser = giveStationGameobject.GetComponent<StationProcesser>();

                    foreach (ResourceAmount Give in RouteManager.instance.routes[routeID].SubRoutes[i].resourceGive)
                    {

                        if (takeAdder == resource.amount)
                        {
                            break;
                        }

                        Debug.Log(giveStationProcesser + "checked resource: " + Give.resource.name + "with amount to take: " + Give.amount + "    wanted resource: " + resource.resource + " amount: " + resource.amount);
                        if (Give.resource == resource.resource)
                        {
                            Debug.Log("Checked resource is correct");
                            // check if the train has already given the required amount of resource to the station
                            giveStationProcesser._storage.RequestGive.TryGetValue(trainID, out List<ResourceAmount> alreaddyGaveAmount);
                            int alreaddyGaveAmountTotal = 0;
                            if (alreaddyGaveAmount != null)
                            {
                                foreach (ResourceAmount GaveAmount in alreaddyGaveAmount)
                                {
                                    if (GaveAmount.resource == resource.resource)
                                    {
                                        alreaddyGaveAmountTotal += GaveAmount.amount;
                                    }
                                }
                            }

                            if (alreaddyGaveAmountTotal == Give.amount)
                            {
                                // Debug.Log("allreddy gave enough: " + alreaddyGaveAmountTotal);
                                break;
                            }
                            else if (alreaddyGaveAmountTotal > Give.amount)
                            {
                                Debug.LogError("Train " + trainID + " has already given more than the required amount of " + Give.resource.name + " to station " + giveStationProcesser._buildingPrefab.name);
                                break;
                            }

                            int avalableToTake = stationGameobject.GetComponent<StationProcesser>()._storage.GetResourceAmount(resource.resource);
                            int avalableToGive = giveStationProcesser._ghostStorage.GetAvailableSpace(resource);
                            int avalable = Mathf.Min(avalableToTake, avalableToGive);
                            int amountToGive = Mathf.Min(avalable, (Give.amount - alreaddyGaveAmountTotal));
                            int amountToGiveClampted = Mathf.Clamp(amountToGive, 0, resource.amount);

                            takeAdder += amountToGiveClampted;

                            // Debug.Log("Train " + trainID + " is taking " + amountToGiveClampted + " of " + resource.resource.name + " to station " + giveStationProcesser._buildingPrefab.name);
                            ResourceAmount amountToGiveGhostStorage = new ResourceAmount { amount = amountToGiveClampted, resource = resource.resource };

                            giveStationProcesser._ghostStorage.AddResource(amountToGiveGhostStorage);

                            if (!giveStationProcesser._storage.RequestGive.ContainsKey(trainID))
                            {
                                List<ResourceAmount> newList = new List<ResourceAmount>();
                                giveStationProcesser._storage.RequestGive.Add(trainID, newList);
                            }

                            giveStationProcesser._storage.RequestGive.TryGetValue(trainID, out List<ResourceAmount> ListToAdd);
                            ListToAdd.Add(amountToGiveGhostStorage);
                        }
                    }

                }
                else
                {
                    Storage giveStationStorage = giveStationGameobject.GetComponentInChildren<Storage>();

                    foreach (ResourceAmount Give in RouteManager.instance.routes[routeID].SubRoutes[SubdataIndex].resourceGive)
                    {
                        if (Give.resource == resource.resource)
                        {
                            // get how much is alreaddy being added
                            giveStationStorage.RequestGive.TryGetValue(trainID, out List<ResourceAmount> alreaddyGaveAmount);
                            int alreaddyGaveAmountTotal = 0;
                            if (alreaddyGaveAmount != null)
                            {
                                foreach (ResourceAmount GaveAmount in alreaddyGaveAmount)
                                {
                                    if (GaveAmount.resource == resource.resource)
                                    {
                                        alreaddyGaveAmountTotal += GaveAmount.amount;
                                    }
                                }
                            }

                            if (alreaddyGaveAmountTotal == Give.amount)
                            {
                                // Debug.Log("allreddy gave enough: " + alreaddyGaveAmountTotal);
                                break;
                            }
                            else if (alreaddyGaveAmountTotal > Give.amount)
                            {
                                Debug.LogError("Train " + trainID + " has already given more than the required amount of " + Give.resource.name );
                                break;
                            }

                            int avalableToTake = stationGameobject.GetComponent<StationProcesser>()._storage.GetResourceAmount(resource.resource);
                            int amountToGive = Mathf.Min(avalableToTake, (Give.amount - alreaddyGaveAmountTotal));
                            int amountToGiveClampted = Mathf.Clamp(amountToGive, 0, resource.amount);

                            if (amountToGiveClampted == 0) break;

                            takeAdder += amountToGiveClampted;

                            ResourceAmount amountToGiveStorage = new ResourceAmount { amount = amountToGiveClampted, resource = resource.resource };
                            
                            if (!giveStationStorage.RequestGive.ContainsKey(trainID))
                            {
                                List<ResourceAmount> newList = new List<ResourceAmount>();
                                giveStationStorage.RequestGive.Add(trainID, newList);
                            }

                            giveStationStorage.RequestGive.TryGetValue(trainID, out List<ResourceAmount> ListToAdd);
                            ListToAdd.Add(amountToGiveStorage);

                        }
                    }
                }

                if (SubdataIndex == 0)
                {
                    if (i == RouteManager.instance.routes[routeID].SubRoutes.Count - 1)
                    {
                        break;
                    }
                }
                else
                {
                    if (i == SubdataIndex - 1)
                        break;
                }

                if (loopProtector2 >= 100)
                {
                    // Debug.LogWarning("LOOP2");
                    return null;
                }
            }

            ResourceAmount amountToTake = new ResourceAmount { amount = takeAdder, resource = resource.resource };

            if (stationGameobject.GetComponent<StationProcesser>() != null)
            {
                // Debug.Log("Station " + stationGameobject.GetComponent<StationProcesser>()._buildingPrefab.name + " is giving " + amountToTake.amount + " of " + amountToTake.resource.name);
                stationGameobject.GetComponent<StationProcesser>()._storage.RemoveResource(amountToTake);
                stationGameobject.GetComponent<StationProcesser>()._ghostStorage.RemoveResource(amountToTake);
                takenResources.Add(amountToTake);

                takeAdder = 0;
            } else
            {
                // if its soemthign else like selling point
            }

            if (loopProtector >= 100)
            {
                // Debug.LogWarning("LOOP1");
                return null;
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
