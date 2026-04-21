using UnityEngine;

public class Upgrade : MonoBehaviour
{
    private BaseBuildig _building;


    public void NewBuiling(BaseBuildig building)
    {
        if (building != _building)
        {
            _building = building;
            Debug.Log("Selected building: " + _building.name + " at level " + _building.UpgradeLevel);
        }
    }
    public void UpgradeBuilding()
    {
        if (_building != null)
        {
            _building.UpgradeBuilding();
            SelectedStationUI.Instance.UpdateUI();
            Debug.Log("Upgraded building: " + _building.name + " to level " + _building.UpgradeLevel);
        }
    }
}
