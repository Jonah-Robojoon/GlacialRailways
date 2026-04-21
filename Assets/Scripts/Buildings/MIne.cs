using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using System;

public class MIne : MonoBehaviour
{
    private int OreIdToMine = 1;

    private Vector3Int _mineTilePos;
    [SerializeField] private List<Vector3Int> _tilesWithOre;
    [SerializeField] private Queue<Vector3Int> _mineList = new Queue<Vector3Int>();
    [SerializeField] private Storage _buildingStorage;

    [SerializeField] private Recipe _buildingRecipe;

    float _productionProgress = 0f;
    float _productionTime = 0f;
    bool _isProducing = false;
    bool _hasSearchedForOre = false;


    public int UpgradeLevel;
    private float BuildingBaseProductionSpeed = 0.25f;
    private float Productionspeed;

    private void Start()
    {
        SetTilePos();
        UpgradeLevel = 1;
        CalculateProductionSpeed();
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
            if (!_hasSearchedForOre)
            {
                SeachForOre();
                _hasSearchedForOre = true;
                _productionProgress = 0f;
                _isProducing = false;
            }
            CalculateProduction();
        }
    }
    private void SeachForOre()
    {
        int amountofore = 0;
        _tilesWithOre = GridManager.instance.ListOfOre(OreIdToMine, _mineTilePos);
        foreach (var tile in _tilesWithOre)
        {
            ResourceData data = GridManager.instance.GetOreData(tile);
            amountofore += data.AmountOfOre;
            _mineList.Enqueue(tile);
        }
        Debug.Log("Amount of ore: " + amountofore);
    }
    private void SetTilePos()
    {
      _mineTilePos = GridManager.instance.grid.WorldToCell(transform.position);
    }
    private void CalculateProduction()
    {
        if (CheckResources())
        {

            Vector3Int mineTile = _mineList.Dequeue();
            ResourceData data = GridManager.instance.GetOreData(mineTile);
            Debug.Log(data.AmountOfOre);
            data.AmountOfOre -= _buildingRecipe.outputs[1].Amount;
            Debug.Log("Mined ore from tile: " + mineTile + ", Remaining ore: " + data.AmountOfOre);

            _mineList.Enqueue(mineTile);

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
        if (_mineList.Count != 0)
        {
            Vector3Int mineTile = _mineList.Peek();
            ResourceData data = GridManager.instance.GetOreData(mineTile);
            if (data.AmountOfOre < _buildingRecipe.outputs[0].Amount)
            {
                _mineList.Dequeue();
                return false;
            }
        }
        else if (_mineList.Count == 0)
        {
            return false;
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