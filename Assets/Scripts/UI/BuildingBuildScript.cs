using UnityEngine;
using UnityEngine.UI;

public class BuildingBuildScript : MonoBehaviour
{
    [SerializeField] private GameObject BuildingSprite;
    [SerializeField] private GameObject BuildingPrefab;


    private void Start()
    {
        ReplaceTempSprite();
    }

    private void ReplaceTempSprite()
    {
        StationProcesser extractor = BuildingPrefab.GetComponent<StationProcesser>();
        Sprite buildingSpriteToPlace = extractor._buildingPrefab.buildingSprite;
        BuildingSprite.GetComponent<Image>().sprite = buildingSpriteToPlace;
    }




    public void PlaceBuilding()
    {
        Building.instance.BuildModeCaller(BuildingPrefab);
    }




}
