using System.Collections.Generic;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UIElements;

public class CityBuildingsManger : MonoBehaviour
{
    [SerializeField] private List<GameObject> buildingPrefabs;

    [SerializeField] private Tilemap tilemap;
    [SerializeField] private List<TileBase> ruleTiles = new List<TileBase>();

    private Dictionary<Vector3Int, int> buildingTiles = new Dictionary<Vector3Int, int>();

    private void Start()
    {
        GameObject grid = GameObject.Find("Grid");
        Transform cities = grid.transform.Find("Cities");
        tilemap = cities.GetComponent<Tilemap>();
    }
    public void UpdateBuildingTile(Vector3Int tilePosition, int tier, int districtID)
    {
        if (GridManager.instance.GetTileData(tilePosition).trackOccupied == true) return;

        Debug.Log($"Updating building tile at {tilePosition} with tier {tier} and districtID {districtID}");

        Vector3Int position = new Vector3Int(tilePosition.x, tilePosition.y, districtID);

        if (tier < 0)
        {
            Debug.Log($"Removing building tile at {tilePosition}");
            tilemap.SetTile(position, null);
            if (buildingTiles.TryGetValue(new Vector3Int(tilePosition.x, tilePosition.y, 0), out int ZPos))
            {
                buildingTiles.Remove(new Vector3Int(tilePosition.x, tilePosition.y, 0));
            }
        }
        else
        {
            tilemap.SetTile(position, ruleTiles[tier]);
            if (!buildingTiles.TryGetValue(new Vector3Int(tilePosition.x, tilePosition.y, 0), out int ZPos))
            {
                buildingTiles[new Vector3Int(tilePosition.x, tilePosition.y, 0)] = districtID;
            }
        }
    }

    public void RemoveBuildingTile(Vector3Int tilePosition)
    {
        Debug.Log($"Removing building tile at {tilePosition}");
        if (buildingTiles.TryGetValue(new Vector3Int(tilePosition.x, tilePosition.y, 0), out int ZPos))
        {
            buildingTiles.Remove(new Vector3Int(tilePosition.x, tilePosition.y, 0));
            tilemap.SetTile(new Vector3Int(tilePosition.x, tilePosition.y, ZPos), null);
        }
    }
}
