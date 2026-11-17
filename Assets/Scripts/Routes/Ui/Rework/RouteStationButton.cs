using UnityEngine;

public class RouteStationButton : MonoBehaviour
{
    private Station station;
    public void SetStation(Station station)
    {
        this.station = station;
    }
    public void OnClick()
    {
        if (station != null)
        {
            RouteIntaractiveUI.Instance.AddStation(station);

        }
        else
        {
            Debug.LogWarning("Station is not set for this button.");
        }
    }










}
