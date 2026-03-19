using UnityEngine;

public class Station : MonoBehaviour
{
    [SerializeField] public GameObject Object;
    [SerializeField] private GameObject _outLine;
    [SerializeField] private Storage _storage;
    public string StationName;
    void Start()
    {
        StationManager.Instance.addStation(this);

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
