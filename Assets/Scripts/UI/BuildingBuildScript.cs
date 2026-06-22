using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuildingBuildScript : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI BuildingPrice;

    [SerializeField] private GameObject BuildingSprite;
    [SerializeField] private GameObject BuildingPrefab;


    private void Start()
    {
        ReplaceTempSprite();
        ReplacePrice();
    }

    private void ReplaceTempSprite()
    {
        StationProcesser extractor = BuildingPrefab.GetComponent<StationProcesser>();
        Sprite buildingSpriteToPlace = extractor._buildingPrefab.buildingSprite;
        BuildingSprite.GetComponent<Image>().sprite = buildingSpriteToPlace;
    }
    private void ReplacePrice()
    {
        StationProcesser extractor = BuildingPrefab.GetComponent<StationProcesser>();
        int buildingPrice = extractor._buildingPrefab.BuildingCost;
        BuildingPrice.text = buildingPrice.ToString();
    }

    public void PlaceBuilding()
    {

        TrackBuilder.instance.Active = false;
        if (Money.Instance.CanAfford(BuildingPrefab.GetComponent<StationProcesser>()._buildingPrefab.BuildingCost) == true)
        {
            Money.Instance.RemoveMoney(BuildingPrefab.GetComponent<StationProcesser>()._buildingPrefab.BuildingCost);
        }
        else
        {
            Debug.Log("Not enough money to place building.");
            return;
        }

        Building.instance.BuildModeCaller(BuildingPrefab);
    }




}
