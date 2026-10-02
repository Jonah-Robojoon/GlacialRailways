using System.Collections.Generic;
using System.Linq;
using Unity.Hierarchy;
using Unity.VisualScripting;
using UnityEngine;

public class CityBuilder : MonoBehaviour
{
    [SerializeField] private float citySize = 10f;
    [SerializeField] private bool spawnBuilding = false;
    [SerializeField] private bool spawnRoad = false;

    [SerializeField] private int maxDistanceFromRoadPieceToSpawnNewRoadPiece = 2;
    [SerializeField] private int allowedRoadAmountInRange = 3;
    [SerializeField] private int minDistanceFromRoadPieceToSpawnNewRoadPiece = 1;

    [SerializeField] private float timer = 0.5f;

    [SerializeField] private GameObject roadObject;

    private List<Vector3Int> avalibleTilePositions = new List<Vector3Int>();
    private List<Vector3Int> cityTilePositions = new List<Vector3Int>();

    private List<Vector3Int> buildingTilePositions = new List<Vector3Int>();
    private List<Vector3Int> roadTilePositions = new List<Vector3Int>();

    // tests
    private List<Vector3Int> LastNeighborsChecked = new List<Vector3Int>();
    private List<Vector3Int> LasttileNeighborsChecked = new List<Vector3Int>();
    private List<Vector3Int> LasttileNeighborNeighborsChecked = new List<Vector3Int>();


    private Vector3Int cityTilePosition;

    private void Start()
    {
        List<Vector2> cityWorldPositions = gameObject.GetComponent<Station>().occupiedTiles;

        foreach (Vector2 tile in cityWorldPositions)
        {
            Vector3Int tilePos = GridManager.instance.grid.WorldToCell(new Vector3(tile.x, tile.y, 0));
            cityTilePositions.Add(tilePos);
            roadTilePositions.Add(tilePos);
        }

        cityTilePosition = GridManager.instance.grid.WorldToCell(transform.position);
        Debug.Log($"Current tile position: {cityTilePosition}");
        for (float x = -citySize / 2; x <= citySize / 2; x++)
        {
            for (float y = -citySize / 2; y <= citySize / 2; y++)
            {
                Vector3Int newTilePos = cityTilePosition + new Vector3Int((int)x, (int)y, 0);
                if (GridManager.instance.GetTileData(newTilePos).occupied)
                {
                    continue;
                }
                if (newTilePos == cityTilePosition)
                {
                    continue;
                }
                avalibleTilePositions.Add(newTilePos);
            }
        }
    }

    private void Update()
    {
        if (spawnBuilding)
        {
            spawnBuilding = false;
            AddCityPoint();
        }
        if (spawnRoad)
        {
            spawnRoad = false;
            AddRoadPoint();
        }

        if (timer <= 0)
        {
            timer = 0.3f;
            AddRoadPoint();
        }
        else timer -= Time.deltaTime;
    }

    private void AddCityPoint()
    {
        bool cityPointAdded = false;
        while (!cityPointAdded)
        {
            if (avalibleTilePositions.Count == 0) break;

            int randomIndex = Random.Range(0, avalibleTilePositions.Count);
            Vector3Int tilePos = avalibleTilePositions[randomIndex];
            Vector3 worldPos = GridManager.instance.grid.GetCellCenterWorld(tilePos);

            float distanceToCenter = Vector3.Distance(worldPos, transform.position);
            if (distanceToCenter >= Random.Range(0, distanceToCenter * distanceToCenter))
            {
                buildingTilePositions.Add(tilePos);
                cityPointAdded = true;
            }
        }
    }

    private void AddRoadPoint()
    {
        bool roadPointAdded = false;
        int attempts = 0;
        while (!roadPointAdded)
        {
            attempts++;
            if (attempts >= 100)
            {
                Debug.LogWarning("no more avalible positions to place road");
                return;
            }
            Vector3Int randomTilePos = roadTilePositions[Random.Range(0, roadTilePositions.Count - 1)];
            List<Vector3Int> tileNeighbors = GetNeighbors(randomTilePos, 1, false);
            LasttileNeighborsChecked = tileNeighbors;
            Vector3Int randomNeighbor = tileNeighbors[Random.Range(0, tileNeighbors.Count)];
            if (roadTilePositions.Contains(randomNeighbor))
            {
                continue;
            }
            if (!avalibleTilePositions.Contains(randomNeighbor))
            {
                continue;
            }

            tileNeighbors = GetNeighbors(randomTilePos, 1, false);
            List<Vector3Int> neighborNeighbors = GetNeighbors(randomNeighbor, 1, true);
            LasttileNeighborNeighborsChecked = neighborNeighbors;
            bool isTouchingOtherRoad = false;
            foreach (Vector3Int tile in neighborNeighbors)
            {
                if (roadTilePositions.Contains(tile))
                {
                    Debug.Log($"Neighbor {tile} is already a road tile.");
                }
                if (roadTilePositions.Contains(tile) && !tileNeighbors.Contains(tile))
                {
                    Debug.Log($"Neighbor {tile} is a road tile and not a direct neighbor of {randomTilePos}. Skipping this neighbor.");
                    isTouchingOtherRoad = true;
                    break;
                }
            }
            if (isTouchingOtherRoad)
            {
                continue;
            }

            List<Vector3Int> neighborsInRange = GetNeighbors(randomNeighbor, maxDistanceFromRoadPieceToSpawnNewRoadPiece, false);

            int amountOfRoadsInRange = 0;
            LastNeighborsChecked = neighborsInRange;
            for (int i = neighborsInRange.Count - 1; i >= 0; i--)
            {
                if (roadTilePositions.Contains(neighborsInRange[i]))
                {
                    amountOfRoadsInRange++;
                }
            }

            if (amountOfRoadsInRange <= allowedRoadAmountInRange)
            {
                roadTilePositions.Add(randomNeighbor);
                spawnRoadObject(randomNeighbor);
                roadPointAdded = true;
            }
        }
    }

    private void spawnRoadObject(Vector3Int tilePos)
    {
        Vector3 worldPos = GridManager.instance.grid.GetCellCenterWorld(tilePos);
        Instantiate(roadObject, worldPos, Quaternion.identity);
    }

    private List<Vector3Int> GetDiagonalNeighbors(Vector3Int tilePos, int distance)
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

    private List<Vector3Int> GetNeighbors(Vector3Int tilePos, int distance, bool allowCorners)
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

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        foreach (Vector3Int tilePos in avalibleTilePositions)
        {
            Vector3 worldPos = GridManager.instance.grid.GetCellCenterWorld(tilePos);
            Gizmos.DrawWireCube(worldPos, new Vector3(0.5f, 0.5f, 0));
        }

        Gizmos.color = Color.red;
        foreach (Vector3Int tilePos in buildingTilePositions)
        {
            Vector3 worldPos = GridManager.instance.grid.GetCellCenterWorld(tilePos);
            Gizmos.DrawCube(worldPos, new Vector3(0.5f, 0.5f, 0));
        }

        Gizmos.color = Color.yellow;
        foreach (Vector3Int tilePos in cityTilePositions)
        {
            Vector3 worldPos = GridManager.instance.grid.GetCellCenterWorld(tilePos);
            Gizmos.DrawWireCube(worldPos, new Vector3(0.5f, 0.5f, 0));
        }

        Gizmos.color = Color.black;
        foreach (Vector3Int tilePos in roadTilePositions)
        {
            Vector3 worldPos = GridManager.instance.grid.GetCellCenterWorld(tilePos);
            Gizmos.DrawCube(worldPos, new Vector3(0.5f, 0.5f, 0));
        }

        Gizmos.color = Color.gray;
        foreach (Vector3Int tilePos in LastNeighborsChecked)
        {
            Vector3 worldPos = GridManager.instance.grid.GetCellCenterWorld(tilePos);
            Gizmos.DrawWireCube(worldPos, new Vector3(0.5f, 0.5f, 0));
        }

        Gizmos.color = Color.white;
        foreach (Vector3Int tilePos in LasttileNeighborsChecked)
        {
            Vector3 worldPos = GridManager.instance.grid.GetCellCenterWorld(tilePos);
            Gizmos.DrawWireCube(worldPos, new Vector3(0.5f, 0.5f, 0));
        }

        //Gizmos.color = Color.white;
        //foreach (Vector3Int tilePos in LasttileNeighborNeighborsChecked)
        //{
        //    Vector3 worldPos = GridManager.instance.grid.GetCellCenterWorld(tilePos);
        //    Gizmos.DrawSphere(worldPos, 0.2f);
        //}
    }
}
