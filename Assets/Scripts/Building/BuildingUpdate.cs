using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class BuildingUpdate : MonoBehaviour
{
    [SerializeField] private StationProcesser Sp;
    // ui
    [SerializeField] private TextMeshProUGUI LevelText;
    [SerializeField] private TextMeshProUGUI ProductionSpeedText;


    private StationProcesser stationProcesser;

    void Start()
    {
        stationProcesser = Sp;
        UpdateUI();
    }
    public void Init(StationProcesser stationProcesser)
    {
        this.stationProcesser = stationProcesser;
        UpdateUI();
    }
    public void Upgrade()
    {
        // remove money when that is impemented

        stationProcesser.UpgradeBuiling();
        UpdateUI();
    }
    private void UpdateUI()
    {
        LevelText.text = stationProcesser.upgradeLevel.ToString();
        ProductionSpeedText.text = stationProcesser.productionSpeed.ToString();
    }











}
