using UnityEngine;

[CreateAssetMenu(fileName = "AddonSearchData", menuName = "CreateAddon/AddonSearchData")]
public class AddonSearchData : ScriptableObject
{
    public SpecificAddonIndustry industryType;
    public AddonSpecificBuilding buildingType;
    public bool genericAddon;
    public GameObject addonPrefab;
}
