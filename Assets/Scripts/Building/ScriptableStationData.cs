using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ScriptableStationData", menuName = "BuildingMenu/ScriptableStationData")]
public class ScriptableStationData : ScriptableObject
{

    public BuildingType buildingType;

    public int BuildingCost;

    public Sprite uiSprite;
    public Sprite buildingSprite;

    public List<Vector2> occupiedTiles;
    public Vector2 pivitPoint;
}

[System.Serializable]
    public enum BuildingType
    {
        Production,
        Storage,
        Utility,
        Track,
        Other
    }
