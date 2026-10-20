using System.Collections.Generic;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.Tilemaps;

public class CityBuildingsManger : MonoBehaviour
{
    [SerializeField] private List<GameObject> buildingPrefabs;

    [SerializeField] private Tilemap tilemap;
    [SerializeField] private List<TileBase> ruleTiles = new List<TileBase>();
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
        Debug.Log($"Updating building tile at {tilePosition} with tier {tier} and districtID {districtID}");
        Vector3Int position = new Vector3Int(tilePosition.x, tilePosition.y, districtID);
        tilemap.SetTile(position, ruleTiles[tier]);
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
