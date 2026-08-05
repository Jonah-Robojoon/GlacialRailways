using Mono.Cecil;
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

    private float _productionSpeedModifier = 1f;
    private float _productionAmountModifier = 1f;
    private float _productionTimeModifier = 1f;
    private float _extraProductionModifier = 0f;

    private float _extraProductionProgress = 0f;

    void Start()
    {
        ModifierManager.UpdateData += UpdateModifier;
        _storage = GetComponent<StorageManager>().storage;
        _ghostStorage = GetComponent<StorageManager>().ghostStorage;
        SetTilePos();
        MakeStorage();
        ReCalculateProductionSpeed();
        UpdateModifier();
    }
    private void OnDestroy()
    {
        ModifierManager.UpdateData -= UpdateModifier;
    }

    private void Update()
    {
        timeSinceLastMine += Time.deltaTime * productionSpeed * _productionSpeedModifier;

        if (_extraProductionProgress >= 1f)
        {
            while(_extraProductionProgress >= 1f)
            {
                _extraProductionProgress -= 1f;
                ExtraProduction();
            }

        }



        if (scriptableProcesser.extractor == true)
        {
            if (timeSinceLastMine >= (scriptableProcesser.baseProductionTime -= _productionTimeModifier))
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
                        _extraProductionProgress += _extraProductionModifier;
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
            if (timeSinceLastMine >= (scriptableProcesser.baseProductionTime -= _productionTimeModifier))
            {
                if (CheckingStorage())
                {
                    timeSinceLastMine = 0f;
                    Production();
                    _extraProductionProgress += _extraProductionModifier;
                }
            }

        }
    }




    private void ExtraProduction()
    {
        foreach (var output in scriptableProcesser.outputResources)
        {
            int amountToAdd = (int)(1f * _productionAmountModifier);

            ResourceAmount pu = new ResourceAmount { resource = output.resource, amount = amountToAdd };

            _storage.AddResource(pu);
            _ghostStorage.AddResource(pu);
        }
    }

    private void Production()
    {
        Debug.Log("production");
        foreach (var input in scriptableProcesser.inputResources)
        {
            int amountToRemove = (int)(input.amount * _productionAmountModifier);
            ResourceAmount p = new ResourceAmount {resource = input.resource, amount = amountToRemove };
            _storage.RemoveResource(p);
            _ghostStorage.RemoveResource(p);
        }
        foreach (var output in scriptableProcesser.outputResources)
        {
            int amountToAdd = (int)(output.amount * _productionAmountModifier);

            ResourceAmount pu = new ResourceAmount { resource = output.resource, amount = amountToAdd };

            _storage.AddResource(pu);
            _ghostStorage.AddResource(pu);
        }
    }

    private void mineOres()
    {
        Vector3Int orePos = oreQueue.Dequeue();
        ResourceAmount oreData = GridManager.instance.GetOreData(orePos);
        if ((oreData.amount -= (int)(scriptableProcesser.inputResources[0].amount * _productionAmountModifier))    > 0)
        {
            oreData.amount -= (int)(scriptableProcesser.inputResources[0].amount * _productionAmountModifier);


            int amountToAdd = (int)(scriptableProcesser.outputResources[0].amount * _productionAmountModifier);
            ResourceAmount output = new ResourceAmount { resource = scriptableProcesser.outputResources[0].resource, amount = amountToAdd };


            _storage.AddResource(output);
            _ghostStorage.AddResource(output);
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
            if (_storage.GetResourceAmount(input.resource) < input.amount * _productionAmountModifier)
            {
                //Debug.Log($"Not enough {input.resource.resourceName} in storage.");
                return false;
            }
        }
        foreach (var output in scriptableProcesser.outputResources)
        {
            int amountToAdd = (int)(output.amount * _productionAmountModifier);
            ResourceAmount ll = new ResourceAmount { resource = output.resource, amount = amountToAdd };
            if (!_storage.CheckSpace(ll))
            {
                Debug.Log($"Not enough space for {output.resource.resourceName} in storage.");
                return false;
            }
        }

        return true;
    }
    private void UpdateModifier()
    {
        Debug.Log("UpdateModifier called");
        ModifierData data = ModifierManager.Instance.GetModifier(scriptableProcesser);

              ResetModifier();

             _productionSpeedModifier += data.ProductionSpeedModifier;
             _productionAmountModifier += data.ProductionAmountModifier;
             _productionTimeModifier += data.ProductionTimeModifier;
             _extraProductionModifier += data.ExtraProducionModifier;

    }
    private void ResetModifier()
    {
        _productionSpeedModifier = 1f;
        _productionAmountModifier = 1f;
        _productionTimeModifier = 1f;
        _extraProductionModifier = 0f;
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
