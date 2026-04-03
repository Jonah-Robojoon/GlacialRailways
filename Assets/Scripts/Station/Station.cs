using System.Collections.Generic;
using UnityEngine;

public class Station : MonoBehaviour
{
    [SerializeField] public GameObject Object;
    [SerializeField] private GameObject _outLine;
    [SerializeField] private Storage _storage;

    public string StationName;
    void Start()
    {
        TrackManager.Instance.AddTrack(transform.position, PlaceTrackPiece());

        StationManager.Instance.addStationScript(this);
        StationData stationData = new StationData
        {
            angle = transform.rotation.eulerAngles.z,
            position = transform.position,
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

    private TrackData PlaceTrackPiece()
    {
        TrackData trackData = new TrackData
        {
            position = transform.position,
            connections = new List<Vector2>(),
            rotation = transform.rotation.eulerAngles.z,
            isStation = true,
        };

        float rotationZ = transform.rotation.eulerAngles.z + -90;
        float AbsRotationZ = Mathf.Abs(rotationZ);

        if (AbsRotationZ == 0 || AbsRotationZ == 180 || AbsRotationZ == 90 || AbsRotationZ == 270 || AbsRotationZ == 360)
        {
            trackData = TrackCalculator.Instance.GetNewTrackData(transform.position, trackData, TrackCalculator.Type.stationStraight, rotationZ);
        }
        else
        {
            trackData = TrackCalculator.Instance.GetNewTrackData(transform.position, trackData, TrackCalculator.Type.stationDiagnal, ((rotationZ + 135) % 360));
        }

        return trackData;
    }
}
