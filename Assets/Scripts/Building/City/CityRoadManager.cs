using System.Collections.Generic;
using UnityEngine;

public class CityRoadManager : MonoBehaviour
{
    [SerializeField] private CityBuilder cityBuilder;
    [SerializeField] private GameObject roadObject;

    [SerializeField] private int maxDistanceFromRoadPieceToSpawnNewRoadPiece = 2;
    [SerializeField] private int allowedRoadAmountInRange = 3;
    [SerializeField] private int minDistanceFromRoadPieceToSpawnNewRoadPiece = 1;


    [SerializeField] public float circleRadius = 2f;

    // tests
    private List<Vector3Int> LastNeighborsChecked = new List<Vector3Int>();
    private List<Vector3Int> LasttileNeighborsChecked = new List<Vector3Int>();
    private List<Vector3Int> LasttileNeighborNeighborsChecked = new List<Vector3Int>();

    public void AddRoadPoint()
    {
        bool roadPointAdded = false;
        int attempts = 0;
        while (!roadPointAdded)
        {
            attempts++;
            if (attempts >= 100)
            {
                Debug.LogWarning("no more available positions to place road");
                return;
            }
            Vector3Int randomTilePos = cityBuilder.roadTilePositions[Random.Range(0, cityBuilder.roadTilePositions.Count - 1)];
            List<Vector3Int> tileNeighbors = cityBuilder.GetNeighbors(randomTilePos, 1, false);
            LasttileNeighborsChecked = tileNeighbors;
            Vector3Int randomNeighbor = tileNeighbors[Random.Range(0, tileNeighbors.Count)];
            if (cityBuilder.roadTilePositions.Contains(randomNeighbor))
            {
                continue;
            }
            if (!cityBuilder.cityTileTierMap[0].Contains(randomNeighbor))
            {
                continue;
            }
            //List<Vector3Int> neighborNeighbors = cityBuilder.GetNeighbors(randomNeighbor, 1, true);

            //bool foundNeighborInTier0 = false;
            //foreach (Vector3Int tile in neighborNeighbors)
            //{
            //    if (cityBuilder.cityTileTierMap[0].Contains(randomNeighbor))
            //    {
            //        foundNeighborInTier0 = true;
            //    }
            //}

            //if (!foundNeighborInTier0)
            //{
            //    continue;
            //}

            tileNeighbors = cityBuilder.GetNeighbors(randomTilePos, 1, false);
            List<Vector3Int>  neighborNeighbors = cityBuilder.GetNeighbors(randomNeighbor, 1, true);
            LasttileNeighborNeighborsChecked = neighborNeighbors;
            bool isTouchingOtherRoad = false;
            foreach (Vector3Int tile in neighborNeighbors)
            {

                if (cityBuilder.roadTilePositions.Contains(tile))
                {
                    Debug.Log($"Neighbor {tile} is already a road tile.");
                }
                if (cityBuilder.roadTilePositions.Contains(tile) && !tileNeighbors.Contains(tile))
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

            List<Vector3Int> neighborsInRange = cityBuilder.GetNeighbors(randomNeighbor, maxDistanceFromRoadPieceToSpawnNewRoadPiece, false);

            int amountOfRoadsInRange = 0;
            LastNeighborsChecked = neighborsInRange;
            for (int i = neighborsInRange.Count - 1; i >= 0; i--)
            {
                if (cityBuilder.roadTilePositions.Contains(neighborsInRange[i]))
                {
                    amountOfRoadsInRange++;
                }
            }

            if (amountOfRoadsInRange <= allowedRoadAmountInRange)
            {
                cityBuilder.roadTilePositions.Add(randomNeighbor);
                cityBuilder.RemoveHouse(randomNeighbor);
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

    private void OnDrawGizmos()
    {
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

        for (var x = -circleRadius; x <= circleRadius; x++)
        {
            for (var y = -circleRadius; y <= circleRadius; y++)
            {
                var pos = new Vector3(x, y, 0f);

                if (pos.magnitude >= circleRadius) continue;

                Gizmos.DrawSphere(pos * (0.25f * 2f), 0.25f);
            }
        }


    }
}
