using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine.InputSystem;
using UnityEngine.UI;


public class TechPoint : MonoBehaviour
{
    [SerializeField] private Image image;

    public List<TechPointModifierData> techModifier = new List<TechPointModifierData>();
    public List<TechPointBuildingData> BuildingData = new List<TechPointBuildingData>();

    public bool IsUnlocked;
    public GameObject TechState;
    public Sprite LockedSprite;
    public Sprite BoughtSprite;
    private void Start()
    {
        GameObject temp = Instantiate(TechState, transform);
        image = temp.GetComponent<Image>();

        image.sprite = LockedSprite;
        if (IsUnlocked == true) {
            image.enabled = false;
        }
    }
    public bool Bought { get; private set; } = false;

    [SerializeField] private List<TechPoint> After = new List<TechPoint>();


    private void IsBought()
    {
        Bought = true;
        image.sprite = BoughtSprite;
        image.enabled = true;
        foreach (var techPoint in After)
        {
            techPoint.Unlock();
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
    public void Unlock()
    {
        IsUnlocked = true;
        image.enabled = false;
    }
    private void Update()
    {
        if (Keyboard.current.bKey.wasPressedThisFrame)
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
