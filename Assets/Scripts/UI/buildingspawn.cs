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
            Debug.LogWarning("Multiple instances of buildingspawn detected. Destroying duplicate.");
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
            StationProcesser l = buildingcard.GetComponent<StationProcesser>();
            GameObject building = Instantiate(buildingcard, Spawnplace.transform.position, Quaternion.identity);
            buildingcardsawned.Add(building);
            building.transform.SetParent(Spawnplace.transform);
        }
    }
    private void Update()
    {
        foreach (GameObject building in buildingcardsawned)
        {
            if (building != null)
            {
                building.transform.localScale = Vector3.one;
            }
        }
    }


}
