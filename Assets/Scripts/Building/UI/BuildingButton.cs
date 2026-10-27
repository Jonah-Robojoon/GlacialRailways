using UnityEngine;
using TMPro;
using UnityEngine.UIElements;

public class BuildingButton : MonoBehaviour
{
    public ScriptableStationData buildingData;
    private GameObject buildingPrefab;

    private int Cost;

    [SerializeField] private TextMeshProUGUI buildingNameText;
    [SerializeField] private TextMeshProUGUI BuildingCostText;
    [SerializeField] private Image BuildingImage;

    public void SetBuilding(GameObject Prefab)
    {
        ScriptableStationData data = Prefab.GetComponent<Station>().stationData;

        if (data == null)
        {
            Debug.LogError("Prefab does not have a Station component with ScriptableStationData.");
            return;
        }

        buildingData = data;
        buildingPrefab = Prefab;
        Cost = buildingData.BuildingCost;

        buildingNameText.text = Prefab.GetComponent<Station>().name.ToString();
        BuildingCostText.text = buildingData.BuildingCost.ToString();
    }
    public void PlaceBuilding()
    {

        TrackBuilder.instance.Active = false;
        if (Money.Instance.CanAfford(Cost) == true)
        {
            Money.Instance.RemoveMoney(Cost);
        }
        else
        {
            Debug.Log("Not enough money to place building.");
            return;
        }

        Building.instance.BuildModeCaller(buildingPrefab);
    }
    //private void Image()
    //{
    //    if (buildingData != null)
    //    {
    //        BuildingImage.sprite = buildingData.uiSprite;
    //    }
    //    else
    //    {
    //        Debug.LogWarning("Building data is not set for this button.");
    //    }
    //}

}
