using System.Collections.Generic;
using UnityEngine;

public class BuildingManager : MonoBehaviour
{
    public static BuildingManager Instance;

    public Dictionary<Vector2, StationData> StationDataMap = new Dictionary<Vector2, StationData>();

    private void Awake()
    {
        Instance = this;
    }

    // Station Functions
    public void AddStation(Vector2 position, StationData stationData)
    {
        StationDataMap.Add(position, stationData);
    }
    public void RemoveStation(Vector2 position)
    {
        StationDataMap.Remove(position);
    }
    public void ChangeStationData(Vector2 position, StationData stationData)
    {
        StationDataMap[position] = stationData;
    }
    public StationData GetStationinfo(Vector2 position)
    {
        return StationDataMap[position];
    }
}
