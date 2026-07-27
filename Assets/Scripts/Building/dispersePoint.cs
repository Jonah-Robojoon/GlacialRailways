using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class dispersePoint : MonoBehaviour
{
    public List<StorageManager> connectedStorages = new List<StorageManager>();

    private Station StationScript;
    private void Start()
    {
        StationScript = GetComponent<Station>();
        CheckNeighborsForStorages();
        StationManager.Instance.Stations.Add(transform.position, StationScript);
    }
    public void UpdateScript()
    {
        CheckNeighborsForStorages();
    }

    private void CheckNeighborsForStorages()
    {
        List<StorageManager> newConnectedStorages = new List<StorageManager>();
        foreach (Vector2 tile in StationScript.occupiedTiles)
        {
            Debug.Log($"Checking neighbors for tile at {tile}");    
            List<Vector3Int> neighbors = GridManager.instance.GetNeighbors(GridManager.instance.grid.WorldToCell(tile));
            foreach (Vector3Int pos in neighbors)
            {
                Debug.Log($"Checking neighbor at {pos}");
                GameObject building = Building.instance.GetBuilding(pos);
                if (building == null) continue;
                if (building.TryGetComponent<StorageManager>(out StorageManager storage))
                {
                    if (newConnectedStorages.Contains(storage)) { continue; }
                    newConnectedStorages.Add(storage);
                }
            }

        }
        connectedStorages = newConnectedStorages;
    }
}