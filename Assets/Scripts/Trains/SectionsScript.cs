using UnityEngine;
using System.Collections.Generic;

public class SectionsScript : MonoBehaviour
{
    [SerializeField] private GameObject sectionPrefab;
    [SerializeField] private Transform sectionParent;
    public static SectionsScript Instance { get; private set; }
    private bool isInitialized = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    public List<Section> sections = new List<Section>();
    public List<Locomotive> trains = new List<Locomotive>();

    Dictionary<int, Section> sectionMap = new Dictionary<int, Section>();
    Dictionary<int, Locomotive> trainMap = new Dictionary<int, Locomotive>();

    private List<GameObject> spawnedSections = new List<GameObject>();
    private List<GameObject> spawnedTrains = new List<GameObject>();

    public void ConvertListToDic()
    {
        sectionMap.Clear();
        trainMap.Clear();
        int sectionCount = 0;
        int trainCount = 0;
        foreach (var section in sections)
        {
            sectionMap[sectionCount] = section;
            sectionCount++;
        }
        foreach (var train in trains)
        {
            trainMap[trainCount] = train;
            trainCount++;
        }
    }
    public Section GetSectionById(int id)
    {
        if (sectionMap.TryGetValue(id, out Section section))
        {
            return section;
        }
        else
        {
            Debug.LogWarning($"Section with ID {id} not found.");
            return null;
        }
    }
    public Locomotive GetTrainById(int id)
    {
        if (trainMap.TryGetValue(id, out Locomotive train))
        {
            return train;
        }
        else
        {
            Debug.LogWarning($"Train with ID {id} not found.");
            return null;
        }
    }
    public void SpawnSection()
    {
        if (!isInitialized)
        {
            ConvertListToDic();
            isInitialized = true;
        }
        foreach (var section in spawnedTrains)
        {
            Destroy(section);
        }
        foreach (var section in spawnedSections)
        {
            Destroy(section);
        }
        spawnedSections.Clear();
        spawnedTrains.Clear();
        foreach (var section in sectionMap)
        {
            GameObject sectionObj = Instantiate(sectionPrefab,sectionParent);
            sectionObj.transform.localPosition = Vector3.zero;
            spawnedSections.Add(sectionObj);
            SectionControl sectionControl = sectionObj.GetComponent<SectionControl>();
            sectionControl.Spawn(SectionControl.SectionType.Section, section.Key);
        }
    }
    public void SpawnTrain()
    {
        if (!isInitialized)
        {
            ConvertListToDic();
            isInitialized = true;
        }
        foreach (var section in spawnedTrains)
        {
            Destroy(section);
        }
        foreach (var section in spawnedSections)
        {
            Destroy(section);
        }
        spawnedSections.Clear();
        spawnedTrains.Clear();
        foreach (var train in trainMap)
        {
            GameObject sectionObj = Instantiate(sectionPrefab, sectionParent);
            sectionObj.transform.localPosition = Vector3.zero;
            spawnedTrains.Add(sectionObj);
            SectionControl sectionControl = sectionObj.GetComponent<SectionControl>();
            sectionControl.Spawn(SectionControl.SectionType.Locomotive, train.Key);
        }
    }
}
