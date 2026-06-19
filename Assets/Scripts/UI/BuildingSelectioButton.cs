using UnityEngine;
using System.Collections.Generic;

public class BuildingSelectioButton : MonoBehaviour
{
    [SerializeField] private List<GameObject> buildingcards;
    public void OnButtonClick()
    {
        buildingspawn.instance.SpawnBuildings(buildingcards);
    }
}
