using TMPro;
using UnityEngine;

public class StationButton : MonoBehaviour
{
    public string stationName;
    public Vector2 stationPos;
    public int ID;
    public int orderID;

    public void UpdateData(Vector2 position, string name)
    {
        stationName = name;
        GetComponentInChildren<TMPro.TextMeshProUGUI>().text = name;
    }

    public void ButtonPressed()
    {
        RouteUIManager.instance.currentSelectedStationPos = stationPos;
    }

    public void RemoveStation()
    {
        RouteUIManager.instance.RemoveStation(orderID);
        Destroy(gameObject);
    }
}
