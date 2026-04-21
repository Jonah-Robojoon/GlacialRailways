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

    float _productionProgress = 0f;
    float _productionTime = 0f;
    bool _isProducing = false;


    public int UpgradeLevel;
    private float BuildingBaseProductionSpeed = 0.25f;
    private float Productionspeed;
    

    void Start()
    {
        UpgradeLevel = 1;
        CalculateProductionSpeed();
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
    private void CalculateProductionSpeed()
    {
        Productionspeed = BuildingBaseProductionSpeed;
        float speedbuff = UpgradeLevel * 0.10f;
        Productionspeed += speedbuff;
        Debug.Log("Production speed updated: " + Productionspeed);
    }
    public void UpgradeBuilding()
    {
        UpgradeLevel++;
        CalculateProductionSpeed();
    }
}


