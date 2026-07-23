using System.Collections.Generic;
using UnityEngine;

public class Station : MonoBehaviour
{
    public ScriptableStationData stationData;

    public List<Vector2> occupiedTiles = new List<Vector2>();

    public string StationName;
    public void swichoutline()
    {
      //_outLine.SetActive(!_outLine.activeSelf);
    }
}
