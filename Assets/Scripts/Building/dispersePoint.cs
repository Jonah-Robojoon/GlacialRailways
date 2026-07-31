using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class DispersePoint : MonoBehaviour
{
    public List<StorageManager> connectedStorages = new List<StorageManager>();

    public List<ResourceScript> totalTakeItems = new List<ResourceScript>();
    public List<ResourceScript> totalGiveItems = new List<ResourceScript>();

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

        CheckStorageItems();
    }

    private void CheckStorageItems()
    {
        foreach (StorageManager storage in connectedStorages)
        {
            if (storage.TryGetComponent<StationProcesser>(out StationProcesser stationprocesser))
            {
                foreach (ResourceScript item in stationprocesser.GetOutputs())
                {
                    if (!totalTakeItems.Contains(item))
                    {
                        totalTakeItems.Add(item);
                    }
                }

                foreach (ResourceScript item in stationprocesser.GetInputs())
                {
                    if (!totalGiveItems.Contains(item))
                    {
                        totalGiveItems.Add(item);
                    }
                }
            }
            else
            {
                totalTakeItems = ResourceManager.Instance.resources;
                totalGiveItems = ResourceManager.Instance.resources;
                break;
            }
        }
    }
}