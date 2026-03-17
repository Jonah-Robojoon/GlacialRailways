using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class StationManager : MonoBehaviour
{
    public static StationManager Instance;

    public List<Station> Stations = new List<Station>();


    private float _selectionRadius = 1f;
    private bool _selectingStation = true;
    [SerializeField]private LayerMask _layerMask;

    [SerializeField]private SelectedStationUI _selectedStationUI;







    private Station _selectedStation;
    
    void Awake()
    {
        Instance = this;
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {

    }

    void Update()
    {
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
            _selectedStationUI.SetSelectedStation(_selectedStation.Object);
            _selectedStation = null;
        }
    }
    public void addStation(Station station)
    {
        Stations.Add(station);
        //TrackManager.instance.AddStation(station.transform.position, station.StationName);
    }

}
