using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StationButton : MonoBehaviour
{
    public GameObject StationPrefab;

    public bool isBottom;
    public string stationName;
    public Vector2 stationPos;
    public int ID;
    public int orderID;

    public Transform Realstation;


    public void UpdateData(string name, bool Bottom, float availableHeight)
    {
        stationName = name;

        Debug.LogWarning($"Station Name: {stationName}, Bottom: {Bottom}");


        //float ChildHeight = 100;

        RectTransform rect = transform.GetComponent<RectTransform>();
        float posY = availableHeight / 4;

        Vector3 newPos = new Vector3(0, Bottom ? -posY : posY, 0);

        GameObject station = Instantiate(StationPrefab, transform);
        station.transform.localPosition = newPos;
        Realstation = station.transform;

        Button button = station.GetComponent<Button>();
        button.onClick.AddListener(ButtonPressed);

    }

    public void ButtonPressed()
    {
        Debug.LogWarning($"Station Button Pressed: {stationName}, OrderID: {orderID}");
        RouteUIManager.instance.SelectStation(orderID);
    }

    public void RemoveStation()
    {
        RouteUIManager.instance.RemoveStation(orderID);
        Destroy(gameObject);
    }
}
