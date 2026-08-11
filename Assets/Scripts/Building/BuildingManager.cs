using UnityEngine;
using System.Collections.Generic;
using System;


public class BuildingManager : MonoBehaviour
{
    public static BuildingManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    public static event Action BuildingUnlocked;

    // This class are all the unlocked buildings in the game
    private List<ScriptableStationData> Unlockedbuildings = new List<ScriptableStationData>();

    public void BuildingUnLocked(ScriptableStationData BuildingToUnlock){

        if (!Unlockedbuildings.Contains(BuildingToUnlock))
        {
            Unlockedbuildings.Add(BuildingToUnlock);
            BuildingUnlocked?.Invoke();
        }
    }
    public List<ScriptableStationData> GetBuildingOfType(BuildingType type)
    {
        List<ScriptableStationData> TempList = new List<ScriptableStationData>();

        foreach (ScriptableStationData data in Unlockedbuildings)
        {
            if(data.buildingType == type)
            {
                TempList.Add(data);
            }
        }
        return TempList;

    }
}
