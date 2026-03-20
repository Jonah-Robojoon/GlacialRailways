using UnityEngine;

public class Station : MonoBehaviour
{
    [SerializeField] public GameObject Object;
    [SerializeField] private GameObject _outLine;
    [SerializeField] private Storage _storage;
    public string StationName;
    void Start()
    {
        StationManager.Instance.addStationScript(this);
        StationData stationData = new StationData
        {
            angle = transform.rotation.eulerAngles.z
        };
        StationManager.Instance.AddStation(transform.position, stationData);
    }
    public void swichoutline()
    {
      //_outLine.SetActive(!_outLine.activeSelf);
    }
    public Storage GetStorage()
    {
        return _storage;
    }
}
