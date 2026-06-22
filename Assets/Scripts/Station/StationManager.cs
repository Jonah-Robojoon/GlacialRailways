using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class StationManager : MonoBehaviour
{
    public static StationManager Instance;

    public Dictionary<Vector2, Station> Stations = new Dictionary<Vector2, Station>();
    public Dictionary<Vector2, StationData> StationDataMap = new Dictionary<Vector2, StationData>();

    private float _selectionRadius = 1f;
    private bool _selectingStation = true;
    [SerializeField]private LayerMask _layerMask;
    private Station _selectedStation;
    
    void Awake()
    {
        Instance = this;
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
    }
    void Update()
    {
        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            foreach (var station in Stations.Values)
            {
                Debug.Log(station.StationName);
            }
        }



        if (_selectingStation)
        {
            Vector2 mouseWorld = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

            Collider2D hit = Physics2D.OverlapCircle(mouseWorld, _selectionRadius, _layerMask);

            if (hit != null)
            {
                Station station = hit.GetComponent<Station>();
                if (station != _selectedStation)
                {
                    if (_selectedStation != null)
                    {
                        _selectedStation.swichoutline();
                    }
                    _selectedStation = station;
                    _selectedStation.swichoutline();
                }
            }
        }
        if (Mouse.current.leftButton.wasPressedThisFrame && _selectedStation != null)
        {
            _selectingStation = false;
            _selectedStation = null;
        }
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            _selectingStation = true;
        }
    }
    public void addStationScript(Station station)
    {
        Stations.Add(station.transform.position, station);
        //TrackManager.instance.AddStation(station.transform.position, station.StationName);
    }



    public void AddStation(Vector2 position, StationData stationData)
    {
        Debug.Log($"Adding station at position: {position} with name: {stationData.StationName}");
        StationDataMap.Add(position, stationData);
    }
    public void RemoveStation(Vector2 position)
    {
        StationDataMap.Remove(position);
    }
    public void ChangeStationData(Vector2 position, StationData stationData)
    {
        StationDataMap[position] = stationData;
    }
    public StationData GetStationinfo(Vector2 position)
    {
        return StationDataMap[position];
    }
}
