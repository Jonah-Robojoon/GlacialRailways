using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class GridManager : MonoBehaviour
{
    static public GridManager instance;
    public Grid grid;
    public Collider2D Collider2D;
    public Collider2D OccupiedColliderA;
    public Collider2D OccupiedColliderB;
    public Collider2D OccupiedColliderC;
    public Dictionary<Vector3Int, TileData> GridDataMap = new Dictionary<Vector3Int, TileData>();
    public Dictionary<Vector3Int, ResourceData> oreDataMapDict = new Dictionary<Vector3Int, ResourceData>();
    private int tiles;
    public GameObject GameObject;



    public OreDataMap OreDataMapdata;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        instance = this;
        CalculateGrid();
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }
    void Start()
    {
        SetOre(OreDataMapdata);
    }

    public void CalculateGrid()
    {
        var bounds = Collider2D.bounds;

        float width = (bounds.size.x / grid.cellSize.x);
        float height = (bounds.size.y / grid.cellSize.y);
        
        float error = 0.02f;
        Vector3 topLeft = new Vector3(bounds.min.x + error, bounds.max.y - error, bounds.center.z);
        Vector3Int gridPos = grid.WorldToCell(topLeft);
        
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Vector3Int pos = (new Vector3Int(gridPos.x + x, gridPos.y - y, gridPos.z));
                GridDataMap[pos] = new TileData(
                    true,
                    grid.GetCellCenterWorld(pos),
                    pos.x,
                    pos.y,
                    pos,
                    false
                );
                tiles++;
            }
        }

        OccupyGrids(OccupiedColliderA);
    }

    public TileData GetTileData(Vector3Int pos)
    {
        GridDataMap.TryGetValue(pos, out TileData data);
        return data;
    }
    public ResourceData GetOreData(Vector3Int pos)
    {
        oreDataMapDict.TryGetValue(pos, out ResourceData data);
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
    public void SetOre(OreDataMap oreDataMap)
    {
        foreach (var kvp in oreDataMap.oreDataList)
        {
            Vector3Int tilePos = new Vector3Int(kvp.Vertor3Tilepos[0], kvp.Vertor3Tilepos[1], kvp.Vertor3Tilepos[2]);
            ResourceData resourceData = new ResourceData(OreRange(kvp.AmountID), kvp.OreID);
            oreDataMapDict[tilePos] = resourceData;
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
    public List<Vector3Int> ListOfOre(int OreID,Vector3Int Tilepos)
    {

        List<Vector3Int> orePositions = new List<Vector3Int>();


        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                Vector3Int neighborPos = new Vector3Int(Tilepos.x + x, Tilepos.y + y, Tilepos.z);
                oreDataMapDict.TryGetValue(neighborPos, out ResourceData neighborNode);
                if (neighborNode != null && neighborNode.OreID == OreID)
                {
                    orePositions.Add(neighborPos);
                }
            }
        }
        return orePositions;

    }

    //void OnDrawGizmos()
    //{
    //    if (GridDataMap == null) return;
    //    foreach (var tile in GridDataMap.Values)
    //    {
    //        Gizmos.color = tile.walkable ? Color.green : Color.red;
    //        Gizmos.DrawCube(tile.worldPosition, grid.cellSize * 0.3f);
    //    }
    //}

}