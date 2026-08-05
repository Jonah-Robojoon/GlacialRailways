using UnityEngine;
using System.Collections.Generic;

public class BuildingDataManager : MonoBehaviour
{
    public static BuildingDataManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    public Dictionary<BuildingPrefab, BuildingData> buildinginfo = new Dictionary<BuildingPrefab, BuildingData>();

    public void AddDefaultData(BuildingPrefab key)
    {
        BuildingData filler = new BuildingData { isUnlocked = false };
        buildinginfo.Add(key, filler);
    }
    public BuildingData GetBuildingData(BuildingPrefab key)
    {
        if (!buildinginfo.ContainsKey(key))
        {
            AddDefaultData(key);
        }
        BuildingData d  = buildinginfo[key];
        return d;
    }
    public void ChangeBuildingData(BuildingPrefab key,BuildingData data)
    {
        if (!buildinginfo.ContainsKey(key))
        {
            AddDefaultData(key);
        }
        buildinginfo[key] = data;
    }
}

[System.Serializable]
public class BuildingData
{
    public bool isUnlocked = false;
}
