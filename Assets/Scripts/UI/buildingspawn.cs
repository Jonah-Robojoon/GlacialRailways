using UnityEngine;
using System.Collections.Generic;

public class buildingspawn : MonoBehaviour
{
    public List<GameObject> buildingcardsawned;
    public static buildingspawn instance;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }


    [SerializeField] private GameObject Spawnplace;


    public void SpawnBuildings(List<GameObject> buildingcards)
    {
        if (buildingcardsawned.Count > 0)
        {
            foreach (GameObject building in buildingcardsawned)
            {
                Destroy(building);
            }
            buildingcardsawned.Clear();
        }
        foreach (GameObject buildingcard in buildingcards)
        {
            GameObject building = Instantiate(buildingcard, Spawnplace.transform.position, Quaternion.identity);
            buildingcardsawned.Add(building);
            building.transform.SetParent(Spawnplace.transform);
        }
    }


}
