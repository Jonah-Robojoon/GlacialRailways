using System.Collections.Generic;
using UnityEngine;

public class CityManager : MonoBehaviour
{
    public List<GameObject> Cities;
    public static CityManager instance;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }

    public void AddCity(GameObject city)
    {
        Cities.Add(city);
    }

    public void RemoveBuildingTile(Vector3Int tilePosition)
    {
        foreach (GameObject city in Cities)
        {
            CityBuildingsManger cityBuildingsManager = city.GetComponent<CityBuildingsManger>();
            if (cityBuildingsManager != null)
            {
                cityBuildingsManager.RemoveBuildingTile(tilePosition);
            }
        }
    }
}
