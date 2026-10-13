using System.Collections.Generic;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.Tilemaps;

public class CityBuildingsManger : MonoBehaviour
{
    [SerializeField] private List<GameObject> buildingPrefabs;

    [SerializeField] private Tilemap tilemap;
    [SerializeField] private TileBase basicTile;  // change to list later with all tiers
    private Dictionary<Vector3Int, GameObject> buildingTileMap = new Dictionary<Vector3Int, GameObject>();
    private Dictionary<Vector3Int, int> buildingTierTileMap = new Dictionary<Vector3Int, int>();

    private void Start()
    {
        GameObject grid = GameObject.Find("Grid");
        Transform cities = grid.transform.Find("Cities");
        tilemap = cities.GetComponent<Tilemap>();
    }
    public void UpdateBuildingTile(Vector3Int tilePosition, int tier, int districtID)
    {
        Vector3Int position = new Vector3Int(tilePosition.x, tilePosition.y, districtID);
        tilemap.SetTile(position, basicTile);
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
