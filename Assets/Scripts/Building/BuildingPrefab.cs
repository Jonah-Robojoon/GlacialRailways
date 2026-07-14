using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "BuildingPrefab", menuName = "BuildingMenu/BuildingPrefab")]
public class BuildingPrefab : ScriptableObject
{
    public int BuildingCost;

    public bool extractor;
    public Sprite uiSprite;
    public Sprite buildingSprite;

    public List<ResourceAmount> inputResources;
    public List<ResourceAmount> outputResources;

    public float productionSpeed;
    public float baseProductionTime;

    public List<Vector2> occupiedTiles;
    public Vector2 pivitPoint;
}
