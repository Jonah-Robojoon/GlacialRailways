using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System;

public class BuildingUI : MonoBehaviour
{
    [SerializeField] private Transform SetionContainer;
    [SerializeField] private Transform BuildingContainer;

    [SerializeField] private GameObject SectionPrefab;
    [SerializeField] private GameObject BuildingPrefab;

    public static BuildingUI instance;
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

    [SerializeField]private List<BuildingSectionData> Sections = new List<BuildingSectionData>();

    private void Start()
    {
        SpawnSections();
    }
    public void OpenSection(int index)
    {
        foreach (Transform child in BuildingContainer)
        {
            Destroy(child.gameObject);
        }
        foreach (BuildingSectionData section in Sections)
        {
            if (section.sectionIndex == index)
            {
                foreach (GameObject building in section.Buildings)
                {
                    GameObject buildingObj = Instantiate(BuildingPrefab, BuildingContainer);

                    BuildingButton build = buildingObj.GetComponent<BuildingButton>();
                    if (build != null)
                    {
                        build.SetBuilding(building);
                    }
                    else 
                    {
                        Debug.LogError("BuildingButton component not found on BuildingPrefab.");
                    }
                }
            }
        }

    }public void SpawnSections()
    {
        foreach (BuildingSectionData section in Sections)
        {
            GameObject sectionObj = Instantiate(SectionPrefab, SetionContainer);
            sectionObj.GetComponent<BuildingSection>().SetSection(section.sectionIndex, section.sectionName);
        }
        if (Sections.Count > 0)
        {
            OpenSection(Sections[0].sectionIndex);
        }
    }
}


[System.Serializable]
class BuildingSectionData
{
    public int sectionIndex;
    public String sectionName;
    public List<GameObject> Buildings;
}
