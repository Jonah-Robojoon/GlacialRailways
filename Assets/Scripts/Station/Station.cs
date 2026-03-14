using UnityEngine;

public class Station : MonoBehaviour
{
    [SerializeField] private GameObject _outLine;
    public string StationName;
    void Start()
    {
        StationManager.Instance.Stations.Add(this);
    }
}
