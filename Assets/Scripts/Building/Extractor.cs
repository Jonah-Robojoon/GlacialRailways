using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class Extractor : MonoBehaviour
{
    [SerializeField] private BuildingPrefab _buildingPrefab;


    [SerializeField] private Storage _storage;
    [SerializeField] private Storage _ghostStorage;


    private List<Vector3Int> orePositions = new List<Vector3Int>();
    private Queue<Vector3Int> oreQueue = new Queue<Vector3Int>();
    private Vector3Int _mineTilePos;


    private float timeSinceLastMine = 0f;
    private float productionSpeed;
    private int upgradeLevel = 0;


    void Awake()
    {
        if (_storage == null)
        {
            Debug.LogError("Storage component not assigned in the inspector.");
        }
    }

    void Start()
    {
        SetTilePos();
        MakeStorage();
        ReCalculateProductionSpeed();
    }

    private void Update()
    {
        timeSinceLastMine += Time.deltaTime * productionSpeed;

        if (_buildingPrefab.extractor == true)
        {
            if (timeSinceLastMine >= _buildingPrefab.baseProductionTime)
            {
                if (orePositions.Count == 0)
                {
                    timeSinceLastMine = 0f;
                    orePositions = GridManager.instance.ListOfOre(_buildingPrefab.inputResources[0].resource, _mineTilePos);

                    foreach (var pos in orePositions)
                    {
                        if (pos == _mineTilePos)
                        {
                            oreQueue.Enqueue(pos);
                        }
                        oreQueue.Enqueue(pos);
                    }

                }
                if (oreQueue.Count > 0)
                {
                    if (_storage.HasEmptySpace(_buildingPrefab.outputResources[0].resource, _buildingPrefab.outputResources[0].amount))
                    {
                        mineOres();
                        timeSinceLastMine = 0f;
                    }
                    else
                    {
                        Debug.Log("Storage is full. Cannot mine more ores.");
                        timeSinceLastMine = 0f;
                    }
                }
            }
        }
        if (_buildingPrefab.extractor == false)
        {
            if (timeSinceLastMine >= _buildingPrefab.baseProductionTime)
            {
                if (CheckingStorage())
                {
                    Production();
                }
            }
            
        }
    }

    private void Production()
    {
        foreach (var input in _buildingPrefab.inputResources)
            {
                _storage.RemoveResource(input.resource, input.amount);
                _ghostStorage.RemoveResource(input.resource, input.amount);
        }
            foreach (var output in _buildingPrefab.outputResources)
            {
               _storage.AddResource(output.resource, output.amount);
               _ghostStorage.AddResource(output.resource, output.amount);
        }
    }

    private void mineOres()
    {
            Vector3Int orePos = oreQueue.Dequeue();
            ResourceAmount oreData = GridManager.instance.GetOreData(orePos);
            if ((oreData.amount -= _buildingPrefab.inputResources[0].amount) > 0)
            {
            oreData.amount -= _buildingPrefab.inputResources[0].amount;
            _storage.AddResource(_buildingPrefab.outputResources[0].resource, _buildingPrefab.outputResources[0].amount);
            oreQueue.Enqueue(orePos);
            Debug.Log($"Mined {_buildingPrefab.outputResources[0].amount} {_buildingPrefab.outputResources[0].resource.resourceName} from {orePos}. Remaining: {oreData.amount}");
        }

    }


    private void MakeStorage()
    {
        int storageSize = (_buildingPrefab.inputResources.Count + _buildingPrefab.outputResources.Count) * 3;
        _storage.addResourceSlots(storageSize);
        _ghostStorage.addResourceSlots(storageSize);

        foreach (var input in _buildingPrefab.inputResources)
        {
            _storage.InitialiseResource(input.resource, 3);
            _ghostStorage.InitialiseResource(input.resource, 3);
        }
        foreach (var output in _buildingPrefab.outputResources)
        {
            _storage.InitialiseResource(output.resource, 3);
            _ghostStorage.InitialiseResource(output.resource, 3);
        }
    }
    private bool CheckingStorage()
    {
        foreach (var input in _buildingPrefab.inputResources)
        {
            if (!_storage.HasResource(input.resource, input.amount))
            {
                Debug.Log($"Not enough {input.resource.resourceName} in storage.");
                return false;
            }
        }
        foreach (var output in _buildingPrefab.outputResources)
        {
            if (!_storage.HasEmptySpace(output.resource, output.amount))
            {
                Debug.Log($"Not enough space for {output.resource.resourceName} in storage.");
                return false;
            }
        }

        return true;
    }

    public void UpgradeBuiling()
    {
        upgradeLevel++;
        ReCalculateProductionSpeed();
    }

    private void ReCalculateProductionSpeed()
    {
        productionSpeed = _buildingPrefab.productionSpeed + (upgradeLevel * 0.1f);
    }






    private void SetTilePos()
    {
        _mineTilePos = GridManager.instance.grid.WorldToCell(transform.position);
    }
}
