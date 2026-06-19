using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

public class RouteButton : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _textMeshProUGUI;
    private int routeID;

    public void ButtonPressed()
    {
        RouteUIManager.instance.SlelectRoute(routeID);
    }

    public void UpdateData(int ID)
    {
        routeID = ID;

        string routeName = RouteManager.instance.GetRouteName(routeID);
        _textMeshProUGUI.text = $"Route {routeID}";
    }
}
