using System.Collections.Generic;
using Unity.Mathematics;
using UnityEditor.Search;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class GridManager : MonoBehaviour
{
    static public GridManager instance;
    public Grid grid;
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private Tilemap seaTilemap;
    public Collider2D Collider2D;
    public Collider2D OccupiedColliderA;
    public Collider2D OccupiedColliderB;
    public Collider2D OccupiedColliderC;
    public Dictionary<Vector3Int, TileData> GridDataMap = new Dictionary<Vector3Int, TileData>();
    public Dictionary<Vector3Int, ResourceAmount> UnderGround = new Dictionary<Vector3Int, ResourceAmount>();
    private int tiles;
    public GameObject GameObject;

    [SerializeField]private ResourceBakingAsset _orePreset;

    [SerializeField]private List<GameObject> _oreSprites;


    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        instance = this;
        CalculateGridBasedOnTileMap();
        //CalculateGrid();
    }

    void Start()
    {
        SetOre(_orePreset);
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }

    public void CalculateGridBasedOnTileMap()
    {
        // make all the tiles in the tilemap walkable and not occupied
        BoundsInt bounds = tilemap.cellBounds;
        BoundsInt seaBounds = seaTilemap.cellBounds;

        foreach (Vector3Int pos in bounds.allPositionsWithin)
        {
            if (!tilemap.HasTile(pos)) continue;

            TileData data = new TileData(
                true,
                grid.GetCellCenterWorld(pos),
                pos.x,
                pos.y,
                pos,
                false,
                false,
                false
            );
            GridDataMap[pos] = data;
        }

        foreach (Vector3Int pos in seaBounds.allPositionsWithin)
        {
            if (tilemap.HasTile(pos)) continue;
            if (!seaTilemap.HasTile(pos)) continue;

            TileData data = new TileData(
                false,
                grid.GetCellCenterWorld(pos),
                pos.x,
                pos.y,
                pos,
                true,
                false,
                false
            );
            GridDataMap[pos] = data;
        }
    }

    //public void CalculateGrid()
    //{
    //    var bounds = Collider2D.bounds;

    //    float width = (bounds.size.x / grid.cellSize.x);
    //    float height = (bounds.size.y / grid.cellSize.y);

    //    float error = 0.02f;
    //    Vector3 topLeft = new Vector3(bounds.min.x + error, bounds.max.y - error, bounds.center.z);
    //    Vector3Int gridPos = grid.WorldToCell(topLeft);

    //    for (int y = 0; y < height; y++)
    //    {
    //        for (int x = 0; x < width; x++)
    //        {
    //            Vector3Int pos = (new Vector3Int(gridPos.x + x, gridPos.y - y, gridPos.z));
    //            GridDataMap[pos] = new TileData(
    //                true,
    //                grid.GetCellCenterWorld(pos),
    //                pos.x,
    //                pos.y,
    //                pos,
    //                false
    //            );
    //            tiles++;
    //        }
    //    }

    //    OccupyGrids(OccupiedColliderA);
    //}

    public TileData GetTileData(Vector3Int pos)
    {
        GridDataMap.TryGetValue(pos, out TileData data);
        return data;
    }


    private void OccupyGrids(Collider2D OccupiedCollider)
    {
        var Occupiedbounds = OccupiedCollider.bounds;

        float Occupiedwidth = (Occupiedbounds.size.x / grid.cellSize.x);
        float Occupiedheight = (Occupiedbounds.size.y / grid.cellSize.y);

        float Occupiederror = 0.02f;
        Vector3 OccupiedtopLeft = new Vector3(Occupiedbounds.min.x + Occupiederror, Occupiedbounds.max.y - Occupiederror, Occupiedbounds.center.z);
        Vector3Int OccupiedgridPos = grid.WorldToCell(OccupiedtopLeft);

        for (int y = 0; y < Occupiedheight; y++)
        {
            for (int x = 0; x < Occupiedwidth; x++)
            {
                Vector3Int pos = (new Vector3Int(OccupiedgridPos.x + x, OccupiedgridPos.y - y, OccupiedgridPos.z));
                GridDataMap[pos].occupied = true;
                GridDataMap[pos].walkable = false;
            }
        }
    }

    public List<Vector3Int> ListOfOre(ResourceScript ore, Vector3Int Tilepos)
    {

        List<Vector3Int> orePositions = new List<Vector3Int>();


        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                Vector3Int neighborPos = new Vector3Int(Tilepos.x + x, Tilepos.y + y, Tilepos.z);
                UnderGround.TryGetValue(neighborPos, out ResourceAmount neighborNode);
                if (neighborNode != null && neighborNode.resource == ore)
                {
                    orePositions.Add(neighborPos);
                }
            }
        }
        return orePositions;

    }


    public void SetOre(ResourceBakingAsset resourceBakingAsset)
    {
        foreach (var kvp in resourceBakingAsset.ResourceBakingMap)
        {
            Debug.Log($"Setting ore at position: {kvp.Vertor3Tilepos[0]}, {kvp.Vertor3Tilepos[1]}, {kvp.Vertor3Tilepos[2]} with ResourceID: {kvp.ResourceID} and Spawnrate: {kvp.Spawnrate}");
            Vector3Int tilePos = new Vector3Int(kvp.Vertor3Tilepos[0], kvp.Vertor3Tilepos[1], kvp.Vertor3Tilepos[2]);
            ResourceAmount resourceData = new ResourceAmount { resource = ResourceManager.Instance.GetResourceByName(kvp.ResourceID), amount = OreRange(kvp.Spawnrate) };
            UnderGround[tilePos] = resourceData;
        }
        DisplayOreSprites();
    }

    public ResourceAmount GetOreData(Vector3Int pos)
    {
        UnderGround.TryGetValue(pos, out ResourceAmount data);
        return data;
    }

    private void DisplayOreSprites()
    {
        foreach (var tilepos in UnderGround){
            Vector3 plasePos = grid.GetCellCenterWorld(tilepos.Key);
            Instantiate(_oreSprites[0], plasePos, Quaternion.identity);
        }
    }
    public int OreRange(int AmountID)
    {
        switch (AmountID)
        {
            case 1:
                return UnityEngine.Random.Range(1000,5000);
            case 2:
                return UnityEngine.Random.Range(5000,10000);
            case 3:
                return UnityEngine.Random.Range(10000,20000);
            default:
                return 0;
        }
    }

    public List<Vector3Int> GetNeighbors(Vector3Int pos)
    {
        List<Vector3Int> neighbors = new List<Vector3Int>();
        Vector3Int[] directions = new Vector3Int[]
        {
            new Vector3Int(1, 0, 0),   // Right
            new Vector3Int(-1, 0, 0),  // Left
            new Vector3Int(0, 1, 0),   // Up
            new Vector3Int(0, -1, 0)   // Down
        };
        foreach (var dir in directions)
        {
            Vector3Int neighborPos = pos + dir;
            if (GridDataMap.ContainsKey(neighborPos))
            {
                neighbors.Add(neighborPos);
            }
        }
        return neighbors;
    }


    void OnDrawGizmos()
    {

        //foreach (var key in UnderGround)
        //{
        //    Vector3 worldPos = grid.GetCellCenterWorld(key.Key);
        //    Gizmos.color = Color.red;
        //    Gizmos.DrawSphere(worldPos, 0.2f);
        //}
        //foreach (var key in GridDataMap)
        //{
        //    //if (key.Value.occupied)
        //    //{
        //        Vector3 worldPos = grid.GetCellCenterWorld(key.Key);
        //        Gizmos.color = Color.red;
        //        Gizmos.DrawSphere(worldPos, 0.2f);
        //    //}
        //}
    }

}