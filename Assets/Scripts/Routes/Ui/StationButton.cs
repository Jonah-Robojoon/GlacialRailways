using TMPro;
using UnityEngine;

public class StationButton : MonoBehaviour
{
    public int stationID;
    public string stationName;

    public void UpdateData(Vector2 position, string name)
    {
        stationName = name;
        GetComponentInChildren<TMPro.TextMeshProUGUI>().text = name;
    }

    public void ButtonPressed()
    {
        RouteUIManager.instance.currentSelectedStationID = stationID;
    }
}
