using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor.Build.Reporting;
using UnityEngine.Events;

public class BaseBuildig : MonoBehaviour
{
    [SerializeField] private Storage _buildingStorage;
    [SerializeField] private Recipe _buildingRecipe;

    public List<int> AddonId = new List<int>();

    public UnityEvent UpdateUI = new UnityEvent();

    private List<IProductionSpeedBuff> speedbuffs = new List<IProductionSpeedBuff>();

    float _productionProgress = 0f;
    float _productionTime = 0f;
    bool _isProducing = false;


    public int UpgradeLevel   {  get; private set; }
    private float BuildingBasePRoductionSpeed = 0.25f;
    private float Productionspeed;
    

    void Start()
    {
        UpgradeLevel = 1;
        CalculateProduction();
        _productionTime = _buildingRecipe.productionTime;
    }

    void Update()
    {
        if (_productionProgress < _productionTime)
        {
            _productionProgress += Time.deltaTime * Productionspeed;
        }
        else if (_productionProgress >= _productionTime && !_isProducing)
        {
            _isProducing = true;
            CalculateProduction();
        }
    }

    private void CalculateProduction()
    {
        if (CheckResources())
        {
            // First: Deduct all needed inputs
            foreach (var input in _buildingRecipe.inputs)
            {
                _buildingStorage.Removeresource(input.Name, input.Amount, out _);
            }
            
            // Second: Produce outputs
            foreach (var output in _buildingRecipe.outputs)
            {
                _buildingStorage.Addresource(output.Name, output.Amount, out _);
            }
            
            _productionProgress = 0f;
            _isProducing = false;
        }
        else
        {
            _isProducing = false;
        }
    }

    bool CheckResources()
    {
        foreach (var input in _buildingRecipe.inputs)
        {
            if (!_buildingStorage.HasEnoughResource(input.Name, input.Amount))
            {
                return false;
            }
        }
        foreach (var output in _buildingRecipe.outputs)
        {
            if (!_buildingStorage.HasSpaceFor(output.Name, output.Amount))
            {
                return false;
            }
        }

        return true;
    }
    public void AddProductionSpeedBuff(IProductionSpeedBuff buff)
    {
        speedbuffs.Add(buff);
        CalculateProductionSpeed();
        subsribeToUpgrade();
    }
    private void CalculateProductionSpeed()
    {
        Productionspeed = BuildingBasePRoductionSpeed;
        float speedbuff = 0f;
        foreach (var buff in speedbuffs)
        {
            buff.ProductionSpeedBuff(ref speedbuff);
        }
        Productionspeed += speedbuff;
    }
    private void Validate()
    {
        UpgradeLevel++;
        CalculateProductionSpeed();
        UpdateUI.Invoke();
    }
    public void subsribeToUpgrade()
    {
        foreach (var remove in speedbuffs)
        {
            if (remove is IUpgrade upgradeBuff)
            {
                upgradeBuff.OnUpgradeButtonClicked -= Validate;
            }
        }
        foreach (var buff in speedbuffs)
        {
            if (buff is IUpgrade upgradeBuff)
            {
                upgradeBuff.OnUpgradeButtonClicked += Validate;
            }
        }
    }
}


