using NUnit.Framework;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class TileResourceManager : MonoBehaviour
{
    [SerializeField] private Tilemap treeTilemap;

    [SerializeField] private List<TileBase> myTargetTreeTiles = new List<TileBase>();
    [SerializeField] private List<GameObject> treePrefabs = new List<GameObject>();

    private Dictionary<Vector3Int, int> treeTileMapDictionary = new Dictionary<Vector3Int, int>();
    private Dictionary<Vector3Int, List<GameObject>> treeTileGameObjectMapDictionary = new Dictionary<Vector3Int, List<GameObject>>();

    private void Start()
    {
        CalculateTreeGridBasedOnTileMap();
    }
    private void CalculateTreeGridBasedOnTileMap()
    {
        // make all the tiles in the tilemap walkable and not occupied
        BoundsInt bounds = treeTilemap.cellBounds;

        foreach (Vector3Int pos in bounds.allPositionsWithin)
        {
            if (!treeTilemap.HasTile(pos)) continue;
            TileBase tile = treeTilemap.GetTile(pos);

            for (int i = 0; i < myTargetTreeTiles.Count; i++)
            {
                if (tile == myTargetTreeTiles[i])
                {
                    treeTileMapDictionary[pos] = i;
                    InitTreesOnTile(pos);
                }
            }
        }
    }

    private void InitTreesOnTile(Vector3Int tilePos)
    {
        int treeAmount = Random.Range(2, 4);
        for (int i = 0; i < treeAmount; i++)
        {
            Vector3 spawnPos = GridManager.instance.grid.CellToWorld(tilePos) + new Vector3(0.25f, 0.25f, 0);
            int randomIndex = Random.Range(0, treePrefabs.Count);
            float randomOffsetX = Random.Range(-0.25f, 0.25f);
            float randomOffsetY = Random.Range(-0.25f, 0.25f);
            GameObject tree = Instantiate(treePrefabs[randomIndex], spawnPos + new Vector3(randomOffsetX, randomOffsetY, 0), Quaternion.identity);
            if (treeTileGameObjectMapDictionary.ContainsKey(tilePos))
            {
                treeTileGameObjectMapDictionary[tilePos].Add(tree);
            }
            else
            {
                treeTileGameObjectMapDictionary[tilePos] = new List<GameObject> { tree };
            }
        }
    }
}
