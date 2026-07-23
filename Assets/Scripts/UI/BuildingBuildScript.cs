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
        Station buildingData = BuildingPrefab.GetComponent<Station>();
        Sprite buildingSpriteToPlace = buildingData.stationData.buildingSprite;
        BuildingSprite.GetComponent<Image>().sprite = buildingSpriteToPlace;
    }
    private void ReplacePrice()
    {
        Station buildingData = BuildingPrefab.GetComponent<Station>();
        int buildingPrice = buildingData.stationData.BuildingCost;
        BuildingPrice.text = buildingPrice.ToString();
    }

    public void PlaceBuilding()
    {

        TrackBuilder.instance.Active = false;
        if (Money.Instance.CanAfford(BuildingPrefab.GetComponent<Station>().stationData.BuildingCost) == true)
        {
            Money.Instance.RemoveMoney(BuildingPrefab.GetComponent<Station>().stationData.BuildingCost);
        }
        else
        {
            Debug.Log("Not enough money to place building.");
            return;
        }

        Building.instance.BuildModeCaller(BuildingPrefab);
    }




}
