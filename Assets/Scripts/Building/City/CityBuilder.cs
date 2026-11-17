using System.Collections.Generic;
using System.Linq;
using Unity.Hierarchy;
using Unity.IO.LowLevel.Unsafe;
using Unity.VisualScripting;
using UnityEngine;


public class CityBuilder : MonoBehaviour
{
    [SerializeField] private City city;
    [SerializeField] private int wantedCityTileAmount = 0;
    [SerializeField] private int cityLevel = 1;
    [SerializeField] private bool spawnBuilding = false;
    [SerializeField] private bool spawnRoad = false;

    [SerializeField] private float timer = 0.5f;

    [SerializeField] private CityRoadManager roadManager;
    [SerializeField] private CityBuildingsManger buildingsManager;
    [SerializeField] private List<TierData> tierDataList = new List<TierData>();

    [SerializeField] private int maxDistrictTileAmount = 5;

    [SerializeField] private int showDistrictId = 0;


    private List<int> wantedCityTierTileAmount = new List<int>();
    public List<Vector3Int> cityTilePositions = new List<Vector3Int>();
    private List<Vector3Int> expandableCityTilePositions = new List<Vector3Int>();
    public List<Vector3Int> roadTilePositions = new List<Vector3Int>();
    public List<Vector3Int> expandableRoadTilePositions = new List<Vector3Int>();

    public Dictionary<int, List<Vector3Int>> cityTileTierMap = new Dictionary<int, List<Vector3Int>>();
    // Tier ID, List of tile positions
    public Dictionary<int, List<Vector3Int>> expandableCityTileTierMap = new Dictionary<int, List<Vector3Int>>();
    // Tier ID, List of tile positions

    public Dictionary<int, List<Vector3Int>> cityDistrictTileMap = new Dictionary<int, List<Vector3Int>>();
    // District ID, List of tile positions
    public Dictionary<Vector3Int, int> tileDistrictMap = new Dictionary<Vector3Int, int>();
    // tile position, District ID   --- reverse lookup for tile to district mapping

    public Vector3Int cityTilePosition;

    public void SetCityLevel(int level)
    {
        cityLevel = level;
    }
    private void Start()
    {
        List<Vector2> cityWorldPositions = gameObject.GetComponent<Station>().occupiedTiles;

        foreach (Vector2 tile in cityWorldPositions)
        {
            Vector3Int tilePos = GridManager.instance.grid.WorldToCell(new Vector3(tile.x, tile.y, 0));
            cityTilePositions.Add(tilePos);
            expandableCityTilePositions.Add(tilePos);
            roadTilePositions.Add(tilePos);
        }

        cityTilePosition = GridManager.instance.grid.WorldToCell(transform.position);
        Debug.Log($"Current tile position: {cityTilePosition}");

        // MASSIVE HARD CODE: REMOVE LATER
        wantedCityTierTileAmount.Add(0);
        wantedCityTierTileAmount.Add(0);
        wantedCityTierTileAmount.Add(0);
        cityTileTierMap.Add(0, new List<Vector3Int>());
        cityTileTierMap.Add(1, new List<Vector3Int>());
        cityTileTierMap.Add(2, new List<Vector3Int>());
        expandableCityTileTierMap.Add(0, new List<Vector3Int>());
        expandableCityTileTierMap.Add(1, new List<Vector3Int>());
        expandableCityTileTierMap.Add(2, new List<Vector3Int>());
    }

    private void Update()
    {
        if (spawnRoad && roadManager != null)
        {
            spawnRoad = false;
            roadManager.AddRoadPoint();
        }

        // update wantedCityTierTileAmount just for testing (replace later with actual logic)
        if (tierDataList.Count > 0)
        {
            TierData currentTierData = tierDataList[cityLevel - 1];
            TierData nextTierData = cityLevel < tierDataList.Count ? tierDataList[cityLevel] : currentTierData;
            wantedCityTierTileAmount[0] = (int)Mathf.Lerp(currentTierData.tier1TileAmount, nextTierData.tier1TileAmount, city.percentageToNextLevel / 100f) + cityTileTierMap[1].Count;
            wantedCityTierTileAmount[1] = (int)Mathf.Lerp(currentTierData.tier2TileAmount, nextTierData.tier2TileAmount, city.percentageToNextLevel / 100f) + cityTileTierMap[2].Count;
            wantedCityTierTileAmount[2] = (int)Mathf.Lerp(currentTierData.tier3TileAmount, nextTierData.tier3TileAmount, city.percentageToNextLevel / 100f);

            Mathf.Lerp(wantedCityTierTileAmount[0], nextTierData.tier1TileAmount, city.percentageToNextLevel / 100f);
        }


        if (timer <= 0)
        {
            timer = 0.1f;


            if (roadManager != null)
            {
                roadManager.AddRoadPoint(); 
            }
            for (int tier = wantedCityTierTileAmount.Count - 1; tier >= 0; tier--)
            {
                int currentTierTileCount = cityTileTierMap.ContainsKey(tier) ? cityTileTierMap[tier].Count : 0;
                //Debug.Log($"Current city tile for tier {tier} amount: {currentTierTileCount}, wanted city tile amount: {wantedCityTierTileAmount[tier]}");
                if (currentTierTileCount < wantedCityTierTileAmount[tier])
                {
                    AddCityTile(tier);
                }

                if (currentTierTileCount > wantedCityTierTileAmount[tier])
                {
                    RemoveCityTile(tier);
                }
            }
        }
        else timer -= Time.deltaTime;
    }

    private void AddDistrictTile(Vector3Int tile, Vector3Int comingNeigbor, int tileTier)
    {
        Debug.Log($"Adding district tile at {tile} with neighbor {comingNeigbor} and tier {tileTier}");
        if (tileDistrictMap.TryGetValue(tile, out int _))
        {
            return;
        }

        int districtId = 0;
        if (tileDistrictMap.TryGetValue(comingNeigbor, out districtId))
        {
            if (cityDistrictTileMap[districtId].Count >= maxDistrictTileAmount)
            {
                districtId = cityDistrictTileMap.Keys.Count + 1;
            }
        }
        else
        {
            districtId = cityDistrictTileMap.Keys.Count + 1;
        }

        if (!cityDistrictTileMap.ContainsKey(districtId))
        {
            cityDistrictTileMap.Add(districtId, new List<Vector3Int>());
        }

        cityDistrictTileMap[districtId].Add(tile);
        tileDistrictMap[tile] = districtId;
        buildingsManager.UpdateBuildingTile(tile, tileTier, districtId);
    }

    private void UpdateDistrictTile(Vector3Int tile, int tileTier)
    {
        tileDistrictMap.TryGetValue(tile, out int districtId);
        if (tileTier < 0)
        {
            tileDistrictMap.Remove(tile);
            cityDistrictTileMap[districtId].Remove(tile);
        }
        else
        {
            cityDistrictTileMap[districtId].Add(tile);
        }

        buildingsManager.UpdateBuildingTile(tile, tileTier, districtId);
    }

    private void AddCityTile(int tier)
    {
        bool cityTileAdded = false;

        while (!cityTileAdded)
        {
            int randomIndex = 0;
            Vector3Int tilePos = Vector3Int.zero;

            if (expandableCityTileTierMap[tier].Count <= 4)
            {
                randomIndex = Random.Range(0, cityTilePositions.Count);
                tilePos = cityTilePositions[randomIndex];
            }
            else
            {
                randomIndex = Random.Range(0, expandableCityTileTierMap[tier].Count);
                tilePos = expandableCityTileTierMap[tier][randomIndex];
            }

            List<Vector3Int> neighbors = GetNeighbors(tilePos, 1, false);
            List<Vector3Int> validNeighbors = new List<Vector3Int>();

            foreach (Vector3Int neighbor in neighbors)
            {
                if (!GridManager.instance.GetTileData(neighbor).occupied && !cityTileTierMap[tier].Contains(neighbor) && !cityTilePositions.Contains(neighbor))
                {
                    validNeighbors.Add(neighbor);
                }
            }
            if (validNeighbors.Count == 0)
            {
                expandableCityTileTierMap[tier].Remove(tilePos);
                continue;
            }

            Vector3Int bestCandidate = validNeighbors[Random.Range(0, validNeighbors.Count)];
            float bestScore = float.MaxValue;

            foreach (Vector3Int candidate in validNeighbors)
            {
                float distance = Vector3Int.Distance(candidate, cityTilePosition);
                float score = distance;

                if (score < bestScore)
                {
                    bestScore = score;
                    bestCandidate = candidate;
                }
            }

            cityTileTierMap[tier].Add(bestCandidate);
            expandableCityTileTierMap[tier].Add(bestCandidate);
            if (tier > 0)
            {
                UpdateDistrictTile(bestCandidate, tier);
            }
            else
            {
                AddDistrictTile(bestCandidate, tilePos, tier);
            }

            //Debug.Log($"Added city tile at {bestCandidate} for tier {tier}");

            cityTileAdded = true;
        }
    }

    private void RemoveCityTile(int tier)
    {
        Debug.Log($"Removing city tile for tier {tier}");
        if (cityTileTierMap[tier].Count == 0) return;
        Vector3Int tilePos = cityTileTierMap[tier][cityTileTierMap[tier].Count - 1];
        cityTileTierMap[tier].Remove(tilePos);
        expandableCityTileTierMap[tier].Remove(tilePos);

        UpdateDistrictTile(tilePos, tier - 1);

        //if (tier > 0)
        //{
        //    cityTileTierMap[tier - 1].Add(tilePos);
        //}

        List<Vector3Int> neighbors = GetNeighbors(tilePos, 1, false);
        foreach (Vector3Int neigbor in neighbors)
        {
            if (!expandableCityTileTierMap[tier].Contains(neigbor) && cityTileTierMap[tier].Contains(neigbor))
            {
                expandableCityTileTierMap[tier].Add(neigbor);
            }
        }
    }

    public List<Vector3Int> GetDiagonalNeighbors(Vector3Int tilePos, int distance)
    {
        List<Vector3Int> diagonalNeighbors = new List<Vector3Int>();
        for (int x = -distance; x <= distance; x++)
        {
            for (int y = -distance; y <= distance; y++)
            {
                if (Mathf.Abs(x) == Mathf.Abs(y) && Mathf.Abs(x) > 0)
                {
                    Vector3Int neighborPos = new Vector3Int(tilePos.x + x, tilePos.y + y, tilePos.z);
                    if (GridManager.instance.GetTileData(neighborPos) != null)
                    {
                        diagonalNeighbors.Add(neighborPos);
                    }
                }
            }
        }
        return diagonalNeighbors;
    }

    public List<Vector3Int> GetNeighbors(Vector3Int tilePos, int distance, bool allowCorners)
    {
        List<Vector3Int> neighbors = new List<Vector3Int>();

        for (int x = -distance; x <= distance; x++)
        {
            for (int y = -distance; y <= distance; y++)
            {
                if (!allowCorners && Mathf.Abs(x) + Mathf.Abs(y) > distance)
                {
                    continue;
                }
                Vector3Int neighborPos = new Vector3Int(tilePos.x + x, tilePos.y + y, tilePos.z);
                if (GridManager.instance.GetTileData(neighborPos) != null)
                {
                    neighbors.Add(neighborPos);
                }
            }
        }

        return neighbors;
    }

    public void RemoveHouse(Vector3Int tilePos)
    {
        if (cityTileTierMap[0].Contains(tilePos))
        {
            buildingsManager.RemoveBuildingTile(tilePos);
        }
    }

    private void OnDrawGizmos()
    {

        for (int tier = 0; tier < cityTileTierMap.Count; tier++)
        {
            if (tier == 0)
            {
                Gizmos.color = Color.yellow;
            }
            if (tier == 1)
            {
                Gizmos.color = Color.blue;
            }
            if (tier == 2)
            {
                Gizmos.color = Color.red;
            }
            foreach (Vector3Int tilePos in cityTileTierMap[tier])
            {
                Vector3 worldPos = GridManager.instance.grid.GetCellCenterWorld(tilePos);
                Gizmos.DrawWireCube(worldPos, new Vector3(0.5f, 0.5f, 0));
            }
        }

        for (int tier = 0; tier < expandableCityTileTierMap.Count; tier++)
        {
            if (tier == 0)
            {
                Gizmos.color = Color.yellow;
            }
            if (tier == 1)
            {
                Gizmos.color = Color.blue;
            }
            if (tier == 2)
            {
                Gizmos.color = Color.red;
            }
            foreach (Vector3Int tilePos in expandableCityTileTierMap[tier])
            {
                Vector3 worldPos = GridManager.instance.grid.GetCellCenterWorld(tilePos);
                Gizmos.DrawSphere(worldPos, 0.2f);
            }
        }

        Gizmos.color = Color.green;
        if (showDistrictId == 0) return;
        foreach (Vector3Int tilePos in cityDistrictTileMap[showDistrictId])
        {
            Vector3 worldPos = GridManager.instance.grid.GetCellCenterWorld(tilePos);
            Gizmos.DrawSphere(worldPos, 0.2f);
        }

        //foreach (var kvp in expandableCityTileTierMap)
        //{
        //    Gizmos.color = Color.red;
        //    foreach (Vector3Int tilePos in kvp.Value)
        //    {
        //        Vector3 worldPos = GridManager.instance.grid.GetCellCenterWorld(tilePos);
        //        Gizmos.DrawCube(worldPos, new Vector3(0.5f, 0.5f, 0));
        //    }
        //}

        //Gizmos.color = Color.black;
        //foreach (Vector3Int tilePos in roadTilePositions)
        //{
        //    Vector3 worldPos = GridManager.instance.grid.GetCellCenterWorld(tilePos);
        //    Gizmos.DrawCube(worldPos, new Vector3(0.5f, 0.5f, 0));
        //}
    }
}

public enum CityTileTier
{
    tier1,
    tier2,
    tier3
}

[System.Serializable]
public struct TierData
{
    public float tier1TileAmount;
    public float tier2TileAmount;
    public float tier3TileAmount;
}

public struct cityTileData
{
    public Vector3Int position;
    bool active;
}