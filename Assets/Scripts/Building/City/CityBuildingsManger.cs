using System.Collections.Generic;
using UnityEngine;

public class CityBuildingsManger : MonoBehaviour
{
    [SerializeField] private List<GameObject> buildingPrefabs;
    private Dictionary<Vector3Int, GameObject> buildingTileMap = new Dictionary<Vector3Int, GameObject>();
    private Dictionary<Vector3Int, int> buildingTierTileMap = new Dictionary<Vector3Int, int>();
    public void UpdateBuildingTile(Vector3Int tilePosition, int tier)
    {
        if (buildingTileMap.ContainsKey(tilePosition))
        {
            GameObject.Destroy(buildingTileMap[tilePosition]);
            Vector3 spawnPos = GridManager.instance.grid.GetCellCenterWorld(tilePosition);
            GameObject building = Instantiate(buildingPrefabs[tier], spawnPos, Quaternion.identity);
            buildingTileMap[tilePosition] = building;
            buildingTierTileMap[tilePosition] = tier;
        }
        else
        {
            Vector3 spawnPos = GridManager.instance.grid.GetCellCenterWorld(tilePosition);
            GameObject building = Instantiate(buildingPrefabs[tier], spawnPos, Quaternion.identity);
            buildingTileMap[tilePosition] = building;
            buildingTierTileMap[tilePosition] = tier;
        }
    }

    public void RemoveBuildingTile(Vector3Int tilePosition)
    {
        if (buildingTileMap.ContainsKey(tilePosition))
        {
            GameObject.Destroy(buildingTileMap[tilePosition]);
            buildingTileMap.Remove(tilePosition);
            buildingTierTileMap.Remove(tilePosition);
        }
    }
}
