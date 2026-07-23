using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class StationProcesser : MonoBehaviour
{
    public ScriptableProcesser scriptableProcesser;

    private List<Vector3Int> orePositions = new List<Vector3Int>();
    private Queue<Vector3Int> oreQueue = new Queue<Vector3Int>();
    private Vector3Int _mineTilePos;


    private float timeSinceLastMine = 0f;
    public float productionSpeed;
    public int upgradeLevel = 1;

    private Storage _storage;
    private Storage _ghostStorage;



    void Start()
    {
        _storage = GetComponent<StorageManager>().storage;
        _ghostStorage = GetComponent<StorageManager>().ghostStorage;
        SetTilePos();
        MakeStorage();
        ReCalculateProductionSpeed();
    }

    private void Update()
    {
        timeSinceLastMine += Time.deltaTime * productionSpeed;

        if (scriptableProcesser.extractor == true)
        {
            if (timeSinceLastMine >= scriptableProcesser.baseProductionTime)
            {
                if (orePositions.Count == 0)
                {
                    timeSinceLastMine = 0f;
                    orePositions = GridManager.instance.ListOfOre(scriptableProcesser.inputResources[0].resource, _mineTilePos);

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
                    if (_storage.CheckSpace(scriptableProcesser.outputResources[0]))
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
        if (scriptableProcesser.extractor == false)
        {
            if (timeSinceLastMine >= scriptableProcesser.baseProductionTime)
            {
                if (CheckingStorage())
                {
                    timeSinceLastMine = 0f;
                    Production();
                }
            }

        }
    }

    private void Production()
    {
        Debug.Log("production");
        foreach (var input in scriptableProcesser.inputResources)
        {
            _storage.RemoveResource(input);
            _ghostStorage.RemoveResource(input);
        }
        foreach (var output in scriptableProcesser.outputResources)
        {
            _storage.AddResource(output );
            _ghostStorage.AddResource(output);
        }
    }

    private void mineOres()
    {
        Vector3Int orePos = oreQueue.Dequeue();
        ResourceAmount oreData = GridManager.instance.GetOreData(orePos);
        if ((oreData.amount -= scriptableProcesser.inputResources[0].amount) > 0)
        {
            oreData.amount -= scriptableProcesser.inputResources[0].amount;
            _storage.AddResource(scriptableProcesser.outputResources[0]);
            _ghostStorage.AddResource(scriptableProcesser.outputResources[0]);
            oreQueue.Enqueue(orePos);
            // Debug.Log($"Mined {scriptableProcesser.outputResources[0].amount} {scriptableProcesser.outputResources[0].resource.resourceName} from {orePos}. Remaining: {oreData.amount}");
        }

    }


    private void MakeStorage()
    {
        _storage.AddWagons(1,0,1000);
        _ghostStorage.AddWagons(1, 0, 1000);
    }
    private bool CheckingStorage()
    {
        foreach (var input in scriptableProcesser.inputResources)
        {
            if (_storage.GetResourceAmount(input.resource) < input.amount)
            {
                //Debug.Log($"Not enough {input.resource.resourceName} in storage.");
                return false;
            }
        }
        foreach (var output in scriptableProcesser.outputResources)
        {
            if (!_storage.CheckSpace(output))
            {
                Debug.Log($"Not enough space for {output.resource.resourceName} in storage.");
                return false;
            }
        }

        return true;
    }
    public List<ResourceScript>GetInputs()
    {
        return scriptableProcesser.inputResources.ConvertAll(input => input.resource);
    }

    public List<ResourceScript>GetOutputs()
    {
        return scriptableProcesser.outputResources.ConvertAll(output => output.resource);
    }
    public void UpgradeBuiling()
    {
        upgradeLevel++;
        ReCalculateProductionSpeed();
    }

    private void ReCalculateProductionSpeed()
    {
        productionSpeed = scriptableProcesser.productionSpeed + (upgradeLevel * 0.1f);
    }
    private void SetTilePos()
    {
        _mineTilePos = GridManager.instance.grid.WorldToCell(transform.position);
    }
}
