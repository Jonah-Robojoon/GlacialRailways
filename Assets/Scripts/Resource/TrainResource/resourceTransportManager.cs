using UnityEngine;
using System.Collections.Generic;
using JetBrains.Annotations;

public class resourceTransportManager : MonoBehaviour
{




    Dictionary<int, StationDictionary> routeResource = new Dictionary<int, StationDictionary>();


    public void GiveResourceToStation(int routeID, int SubdataIndex)
    {
        // use startStation of the subdata
        Vector2 startStationPos = RouteManager.instance.routes[routeID].SubRoutes[SubdataIndex].startStation;
        Station staionScript = StationManager.Instance.Stations[startStationPos];
        GameObject stationGameobject = staionScript.gameObject;

        routeResource.TryGetValue(routeID, out StationDictionary stationDictionary);
        stationDictionary.stationResources.TryGetValue(SubdataIndex, out Resources resources);

        foreach (ResourceAmount resource in resources.give)
        {
            // storage.give(resource)
        }
    }

    public void TakeResourceFromStation(int routeID, int SubdataIndex)
    {
        // use endStation of the subdata
        Vector2 endStationPos = RouteManager.instance.routes[routeID].SubRoutes[SubdataIndex].endStation;
        Station staionScript = StationManager.Instance.Stations[endStationPos];
        GameObject stationGameobject = staionScript.gameObject;

        routeResource.TryGetValue(routeID, out StationDictionary stationDictionary);
        stationDictionary.stationResources.TryGetValue(SubdataIndex, out Resources resources);

        int maxToTake = 0;
        int tryingToTake = 0;
        int trainResourceRemoved = 0;
        int couldNotTake = 0;

        foreach (ResourceAmount resource in resources.take)
        {
            foreach (Resources otherResource in stationDictionary.stationResources.Values)
            {
                foreach (var give in otherResource.give)
                {
                    if (give.resource == resource.resource)
                    {
                        if (tryingToTake == resource.amount) return;
                        if (resource.amount < maxToTake)
                        {
                            int resourceAmountInTrain = 0;
                            //resourceAmountInTrain = TrainManager.instance.trainObjects[routeID].GetComponent<Storage>().GetResourceAmount(resource);

                            int tryToTake = give.amount - (resourceAmountInTrain - trainResourceRemoved);
                            if (tryToTake <= 0)
                            {
                                tryToTake = (resourceAmountInTrain - trainResourceRemoved) - give.amount;
                                trainResourceRemoved += give.amount;
                                return;
                            }

                            tryingToTake += tryToTake;

                            //ghostStorage.Take(resource, tryToTake)

                        }
                    }
                }
            }
            // storage.take(resource)
        }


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
