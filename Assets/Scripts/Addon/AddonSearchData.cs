using UnityEngine;

[CreateAssetMenu(fileName = "AddonSearchData", menuName = "CreateAddon/AddonSearchData")]
public class AddonSearchData : ScriptableObject
{
    public int ID;
    public AddonSpecificIndustry industryType;
    public AddonSpecificBuilding buildingType;
    public bool genericAddon;

    public GameObject selectingprefab;
    public GameObject selectedPrefab;

}
