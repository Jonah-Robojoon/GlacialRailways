using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;


public class TechPoint : MonoBehaviour
{
    public List<TechPointModifierData> techModifier = new List<TechPointModifierData>();
    public List<TechPointBuildingData> BuildingData = new List<TechPointBuildingData>();

    public bool IsUnlocked = false;
    public bool Bought { get; private set; } = false;

    public GameObject boughtSprite;
    public GameObject unlockedSprite;

    [SerializeField] private List<TechPoint> After = new List<TechPoint>();


    private void IsBought()
    {
        Bought = true;
        foreach (var techPoint in After)
        {
            techPoint.IsUnlocked = true;
        }
        foreach (var modifier in techModifier)
        {
            ModifierManager.Instance.AddModifierLater(modifier.ScriptableProcesser, modifier.modifierData.ExtraProducionModifier, modifier.modifierData.ProductionAmountModifier, modifier.modifierData.ProductionSpeedModifier, modifier.modifierData.ProductionTimeModifier);
        }
        foreach (var data in BuildingData)
        {
            BuildingDataManager.Instance.ChangeBuildingData(data.buildingPrefab, data.buildingData);
        }
    }
    public void Buy()
    {
        if (IsUnlocked == true)
        {
            IsBought();
        }
    }
}

[System.Serializable]
public class TechPointModifierData
{
    public ModifierData modifierData;
    public ScriptableProcesser ScriptableProcesser;
}
[System.Serializable]
public class TechPointBuildingData
{
    public BuildingData buildingData;
    public ScriptableStationData buildingPrefab;
}
