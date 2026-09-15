using UnityEngine;
using System.Collections.Generic;

public class BuildingDataManager : MonoBehaviour
{
    public static BuildingDataManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    public Dictionary<ScriptableStationData, BuildingData> buildinginfo = new Dictionary<ScriptableStationData, BuildingData>();

    public void AddDefaultData(ScriptableStationData key)
    {
        BuildingData filler = new BuildingData { isUnlocked = false };
        buildinginfo.Add(key, filler);
    }
    public BuildingData GetBuildingData(ScriptableStationData key)
    {
        if (!buildinginfo.ContainsKey(key))
        {
            AddDefaultData(key);
        }
        BuildingData d  = buildinginfo[key];
        return d;
    }
    public void ChangeBuildingData(ScriptableStationData key,BuildingData data)
    {
        Debug.Log("ChangeBuildingData: " + key.name + " isUnlocked: " + data.isUnlocked);
        if (!buildinginfo.ContainsKey(key))
        {
            AddDefaultData(key);
        }
        buildinginfo[key] = data;
        if (buildinginfo[key].isUnlocked == true)
        {
            Debug.Log("Building Unlocked: " + key.name);
            BuildingManager.Instance.BuildingUnLocked(key);
        }
    }
}

[System.Serializable]
public class BuildingData
{
    public bool isUnlocked = false;

}
