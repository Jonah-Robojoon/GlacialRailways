using UnityEngine;
using System.Collections.Generic;
using TMPro;
using Unity.Mathematics;
using Unity.VisualScripting;

public class TrainUI : MonoBehaviour
{
    private int CurrentBlueprintIndex = 0;
    private int CurrentBlueprintID = -1;

    private void Awake()
    {
        Instance = this;
        if (Instance != this)
        {
            Destroy(gameObject);
        }
    }
    public static TrainUI Instance;

    [SerializeField] private TMP_Text WeightStats;
    [SerializeField] private TMP_Text PullPowerStats;
    [SerializeField] private TMP_Text StorageCapacityStats;
    [SerializeField] private TMP_Text MaxSpeedStats;
    [SerializeField] private TMP_Text AccelerationStats;
    [SerializeField] private TMP_Text BrakeSpeedStats;
    [SerializeField] private TMP_Text WorkersStats;
    [SerializeField] private TMP_Text SectionsStats;
    [SerializeField] private TMP_Text LoadUnloadStats;

    [SerializeField] private TMP_Text LocomoticeMaintance;
    [SerializeField] private TMP_Text SectionsMaintance;
    [SerializeField] private TMP_Text Salaries;
    [SerializeField] private TMP_Text Fuel;
    [SerializeField] private TMP_Text MaintanceTotal;

    [SerializeField] private TMP_Text LocomoticeBuildCost;
    [SerializeField] private TMP_Text SectionsBuildCost;
    [SerializeField] private TMP_Text HiringCost;
    [SerializeField] private TMP_Text BuildCostTotal;

    private Dictionary<int, BluePrint> blueprints = new Dictionary<int, BluePrint>();

    private BluePrint CopyOfBlueprint;

    public int AddBluePrint()
    {
        int id = CurrentBlueprintIndex;
        blueprints.Add(id, new BluePrint { Name = "New Blueprint", locomotive = null, sections = new List<Section>() });
        CurrentBlueprintIndex++;
        return id;
    }
    public void SelectBlueprint(int id)
    {
        bool Saved = IsBluePrintSaved();
        if (Saved == false)
        {
            Debug.LogWarning("Current blueprint is not saved. Please save before switching.");
            return;
        }
        else
        {
            CopyOfBlueprint = null;
        }
        if (blueprints.ContainsKey(id))
        {
            Debug.Log("Selecting blueprint with ID: " + id);
            CurrentBlueprintID = id;
            CopyBlueprint(id);
            UpdateValues();
        }
        else
        {
            Debug.LogWarning("Blueprint ID not found: " + id);
        }
    }
    public void SaveBluePrint()
    {
        blueprints[CurrentBlueprintID] = CopyOfBlueprint;
    }
    public void CopyBlueprint(int id)
    {
        CopyOfBlueprint = new BluePrint
        {
            Name = blueprints[id].Name,
            locomotive = blueprints[id].locomotive,
            sections = new List<Section>(blueprints[id].sections)
        };
        if (CopyOfBlueprint.locomotive == null)
        {
            Debug.Log("Locomotive is null in the copied blueprint. Please add a locomotive.");
            SectionsScript.Instance.SpawnTrain();
        }
    }


    public void RenameBlueprint(string newName)
    {
        if (blueprints.ContainsKey(CurrentBlueprintID))
        {
            blueprints[CurrentBlueprintID].Name = newName;
        }
    }
    public bool IsBluePrintSaved()
    {
        if (CurrentBlueprintID == -1)
            return true;

        BluePrint saved = blueprints[CurrentBlueprintID];

        if (saved.Name != CopyOfBlueprint.Name)
            return false;

        if (saved.locomotive != CopyOfBlueprint.locomotive)
            return false;

        if (saved.sections.Count != CopyOfBlueprint.sections.Count)
            return false;

        for (int i = 0; i < saved.sections.Count; i++)
        {
            if (saved.sections[i].Buildcost != CopyOfBlueprint.sections[i].Buildcost)
                return false;
            if (saved.sections[i].MaintenanceCost != CopyOfBlueprint.sections[i].MaintenanceCost)
                return false;
            if (saved.sections[i].Workers != CopyOfBlueprint.sections[i].Workers)
                return false;
            if (saved.sections[i].Weight != CopyOfBlueprint.sections[i].Weight)
                return false;
            if (saved.sections[i].StorageCapacity != CopyOfBlueprint.sections[i].StorageCapacity)
                return false;
        }

        Debug.Log("Blueprint is saved.");
        return true;
    }
    public void RemoveBlueprint(int id)
    {
        if (blueprints.ContainsKey(id))
        {
            blueprints.Remove(id);
            if (CurrentBlueprintID == id)
            {
                CurrentBlueprintID = -1;
                UpdateValues();
            }
        }
    }


    private int Buildcost;
    private int MaintenanceCost;
    private int Workers;

    private int Weight;
    private int PullPower;
    private int StorageCapacity;
    public int SectionsCount;
    private float MaxSpeed;
    private float Acceleration;
    private float BrakingPower;
    private float LoadUnloadTime;

    private int Hiring;
    private int salaries;
    private int Fuelcost;


    public void AddLocomotive(Locomotive Selected)
    {
        CopyOfBlueprint.locomotive = Selected;
        UpdateValues();
        SwitchToSection();
    }
    public void AddSection(Section Selected)
    {
        CopyOfBlueprint.sections.Add(Selected);
        UpdateValues();
    }
    private void SwitchToSection()
    {
        if (CopyOfBlueprint.locomotive != null)
        {
            SectionsScript.Instance.SpawnSection();
        }
    }
    private void UpdateValues()
    {
        if (!blueprints.ContainsKey(CurrentBlueprintID) || CopyOfBlueprint.locomotive == null)
        {
            // Reset all values to zero or default if no blueprint is selected or locomotive is null
            Buildcost = 0;
            MaintenanceCost = 0;
            Workers = 0;
            Weight = 0;
            PullPower = 0;
            StorageCapacity = 0;
            SectionsCount = 0;
            MaxSpeed = 0f;
            Acceleration = 0f;
            BrakingPower = 0f;
            LoadUnloadTime = 0f;
            Hiring = 0;
            salaries = 0;
            Fuelcost = 0;
            UpdateUI();
            return;
        }
        //sections+locomotive
        int buildcost = CopyOfBlueprint.locomotive.Buildcost;
        int maintenanceCost = CopyOfBlueprint.locomotive.MaintenanceCost;
        int workers = CopyOfBlueprint.locomotive.Workers;

        int weight = CopyOfBlueprint.locomotive.Weight;
        int pullPower = CopyOfBlueprint.locomotive.PullPower;
        int storageCapacity = 0;
        int sectionsCount = 0;
        float maxSpeed = CopyOfBlueprint.locomotive.maxSpeed;
        float acceleration = CopyOfBlueprint.locomotive.acceleration;   
        float brakingPower = CopyOfBlueprint.locomotive.brakingPower;
        float loadUnloadTime = CopyOfBlueprint.locomotive.LoadUnloadTime;
        foreach (Section section in CopyOfBlueprint.sections)
        {
            buildcost += section.Buildcost;
            maintenanceCost += section.MaintenanceCost;
            workers += section.Workers;
            weight += section.Weight;
            storageCapacity += section.StorageCapacity;
            sectionsCount++;
        }
        Hiring = workers * 100;
        salaries = workers * 20;
        Fuelcost = Mathf.CeilToInt(pullPower / 30);

        Buildcost = buildcost + Hiring;
        MaintenanceCost = maintenanceCost + Fuelcost + salaries;
        Workers = workers;
        Weight = weight;
        PullPower = pullPower;
        StorageCapacity = storageCapacity;
        SectionsCount = sectionsCount;
        MaxSpeed = maxSpeed;
        Acceleration = acceleration;
        BrakingPower = brakingPower;
        LoadUnloadTime = loadUnloadTime;
        UpdateUI();
    }
    private void UpdateUI()
    {
        if (CopyOfBlueprint == null || CopyOfBlueprint.locomotive == null)
        {
            LocomoticeMaintance.text = 0.ToString();
            SectionsMaintance.text = 0.ToString();
            Salaries.text = 0.ToString();
            Fuel.text = 0.ToString();
            MaintanceTotal.text = 0.ToString();

            LocomoticeBuildCost.text = 0.ToString();
            SectionsBuildCost.text = 0.ToString();
            HiringCost.text = 0.ToString();
            BuildCostTotal.text = 0.ToString();
        }
        else
        {
            LocomoticeMaintance.text = CopyOfBlueprint.locomotive.MaintenanceCost.ToString();
            SectionsMaintance.text = (MaintenanceCost - CopyOfBlueprint.locomotive.MaintenanceCost).ToString();
            Salaries.text = salaries.ToString();
            Fuel.text = Fuelcost.ToString();
            MaintanceTotal.text = MaintenanceCost.ToString();
            LocomoticeBuildCost.text = CopyOfBlueprint.locomotive.Buildcost.ToString();
            SectionsBuildCost.text = (Buildcost - CopyOfBlueprint.locomotive.Buildcost).ToString();
            HiringCost.text = Hiring.ToString();
            BuildCostTotal.text = Buildcost.ToString();
        }
        WeightStats.text = Weight.ToString();
        PullPowerStats.text = PullPower.ToString();
        StorageCapacityStats.text = StorageCapacity.ToString();
        MaxSpeedStats.text = MaxSpeed.ToString();
        AccelerationStats.text = Acceleration.ToString();
        BrakeSpeedStats.text = BrakingPower.ToString();
        LoadUnloadStats.text = LoadUnloadTime.ToString();
        WorkersStats.text = Workers.ToString();
        SectionsStats.text = SectionsCount.ToString();
    }
}

[System.Serializable]
public class Locomotive
{
    public string Name;
    public int Buildcost;
    public int MaintenanceCost;
    public int Workers;

    public int Weight;
    public int PullPower;
    public float maxSpeed;
    public float acceleration;
    public float brakingPower;
    public float LoadUnloadTime;
}
[System.Serializable]
public class Section
{
    public string Name;
    public int Buildcost;
    public int MaintenanceCost;
    public int Workers;
    public int Weight;
    public int StorageCapacity;
}


public class BluePrint
{
      public string Name;
      public Locomotive locomotive;
      public List<Section> sections = new List<Section>();
}

