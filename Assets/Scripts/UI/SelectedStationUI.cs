using UnityEngine;
using TMPro;

public class SelectedStationUI : MonoBehaviour
{
    public static SelectedStationUI Instance;
    private GameObject SelectedStation;
    [SerializeField] AddonSelect _addonSelect;

    private BaseBuildig _baseBuilding;
    private Station _station;
    private Storage _storage;


    [SerializeField] private TextMeshProUGUI _stationNameText;
    [SerializeField] private TextMeshProUGUI _stationLevel;
    void Awake()
    {
        Instance = this;
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
    }
    public void SetSelectedStation(GameObject station)
    {
        Debug.Log("Selected station: " + station.name);
        SelectedStation = station;
        _baseBuilding = station.GetComponent<BaseBuildig>();
        _station = station.GetComponent<Station>();
        _storage = station.GetComponent<Storage>();
        NieuwSelectedStation();
    }
    private void NieuwSelectedStation()
    {
        _addonSelect.AddBuilding(_baseBuilding);
        _stationNameText.text = _station.StationName;
        _stationLevel.text = _baseBuilding.UpgradeLevel.ToString();
    }
    public void UpdateUI()
    {
        Debug.Log("Updating UI for station: " + _station.StationName);
        _stationLevel.text = _baseBuilding.UpgradeLevel.ToString();
    }
}
