using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using System;
using Unity.VisualScripting;

public class LocoMotiveEditor : MonoBehaviour
{
    public static LocoMotiveEditor Instance;

    public Action<int> OnWheelsChanged;

    public LocomotiveBluePrint locoMotiveBluePrint;

    [SerializeField] private Transform locoMotiveParent;
    [SerializeField] private Transform SelectedParent;
    [SerializeField] private Transform SelectParent;

    [SerializeField] private GameObject locoMotivePrefab;
    [SerializeField] private GameObject WheelsPrefab;
    [SerializeField] private GameObject ComponentTypePrefab;

    private List<GameObject> activeComponentsToSelect = new List<GameObject>();
    private List<GameObject> locoMotiveParts = new List<GameObject>();
    private ComponentPlace SelectedComponent;


    [SerializeField] private List<ComponentType> CabinTypes = new List<ComponentType>();
    [SerializeField] private List<ComponentType> wheelsTypes = new List<ComponentType>();
    [SerializeField] private List<ComponentType> TopEngineTypes = new List<ComponentType>();
    [SerializeField] private List<ComponentType> CylindersTypes = new List<ComponentType>();
    [SerializeField] private List<ComponentType> FrontTypes = new List<ComponentType>();

    [SerializeField] private List<ComponentType> LocoPlaceHolder = new List<ComponentType>();

    private int BackWheels = 0;
    private int DrivingWheels = 0;
    private int LeadingWheels = 0;

    private int Cylinder = 0;


    void Start()
    {
        AddBasicTrain();
        UpdateTrainArt(locoMotiveBluePrint);
    }
    private void Awake()
    {
        Instance = this;
    }

    private void AddBasicTrain()
    {
        locoMotiveBluePrint.Cabin = LocoPlaceHolder[0];
        locoMotiveBluePrint.Wheels = LocoPlaceHolder[1];
        locoMotiveBluePrint.TopEngine = LocoPlaceHolder[2];
        locoMotiveBluePrint.Cylinders = LocoPlaceHolder[3];
        locoMotiveBluePrint.FrontWheels = LocoPlaceHolder[4];

    }
    private void UpdateTrainArt(LocomotiveBluePrint bluePrint)
    {
        foreach (var part in locoMotiveParts)
        {
            Destroy(part);
        }
        GameObject Cabin = Instantiate(locoMotivePrefab, locoMotiveParent);
        locoMotiveParts.Add(Cabin);
        Image c = Cabin.GetComponent<Image>();
        c.sprite = bluePrint.Cabin.TypeVariants[BackWheels].LocomotiveSprite;
        c.preserveAspect = true;
        c.SetNativeSize();

        HighlightButton CabinScript = Cabin.GetComponent<HighlightButton>();
        CabinScript.initialise(ComponentPlace.Cabin);

        RectTransform cabinRect = Cabin.GetComponent<RectTransform>();

        cabinRect.localPosition = new Vector3(0, 0, 0);

        GameObject Wheels = Instantiate(locoMotivePrefab, locoMotiveParent);
        locoMotiveParts.Add(Wheels);

        Image w = Wheels.GetComponent<Image>();
        w.sprite = bluePrint.Wheels.TypeVariants[DrivingWheels].LocomotiveSprite;
        w.preserveAspect = true;
        w.SetNativeSize();

        HighlightButton WheelScript = Wheels.GetComponent<HighlightButton>();
        WheelScript.initialise(ComponentPlace.Wheels);

        RectTransform wheelsRect = Wheels.GetComponent<RectTransform>();

        float wheelPosX = cabinRect.localPosition.x
            + (cabinRect.rect.width / 2)
            + (wheelsRect.rect.width / 2);

        float wheelPosY = cabinRect.localPosition.y
            - (cabinRect.rect.height / 2)
            + (wheelsRect.rect.height / 2);

        Wheels.transform.localPosition = new Vector3(wheelPosX, wheelPosY, 0);

        GameObject TopEngine = Instantiate(locoMotivePrefab, locoMotiveParent);
        locoMotiveParts.Add(TopEngine);

        Image te = TopEngine.GetComponent<Image>();
        te.sprite = bluePrint.TopEngine.TypeVariants[DrivingWheels].LocomotiveSprite;
        te.preserveAspect = true;
        te.SetNativeSize();

        HighlightButton TopEngineScript = TopEngine.GetComponent<HighlightButton>();
        TopEngineScript.initialise(ComponentPlace.TopEngine);

        RectTransform topEngineRect = TopEngine.GetComponent<RectTransform>();

        float enginePosX = cabinRect.localPosition.x+ (cabinRect.rect.width / 2)+ (topEngineRect.rect.width / 2);

        float enginePosY = wheelsRect.localPosition.y+ (wheelsRect.rect.height / 2)+ (topEngineRect.rect.height / 2);

        TopEngine.transform.localPosition = new Vector3(enginePosX, enginePosY, 0);

        GameObject Cylinders = Instantiate(locoMotivePrefab, locoMotiveParent);
        locoMotiveParts.Add(Cylinders);

        Image cly = Cylinders.GetComponent<Image>();
        cly.sprite = bluePrint.Cylinders.TypeVariants[Cylinder].LocomotiveSprite;
        cly.preserveAspect = true;
        cly.SetNativeSize();

        HighlightButton CylindersScript = Cylinders.GetComponent<HighlightButton>();
        CylindersScript.initialise(ComponentPlace.Cylinders);

        RectTransform cylindersRect = Cylinders.GetComponent<RectTransform>();

        float cylindersPosX = Wheels.transform.localPosition.x + (wheelsRect.rect.width / 2) + (cylindersRect.rect.width / 2);

        cylindersRect.localPosition = new Vector3(cylindersPosX,wheelPosY,0);

        GameObject FrontWheels = Instantiate(locoMotivePrefab, locoMotiveParent);
        locoMotiveParts.Add(FrontWheels);

        Image fw = FrontWheels.GetComponent<Image>();
        fw.sprite = bluePrint.FrontWheels.TypeVariants[LeadingWheels].LocomotiveSprite;
        fw.preserveAspect = true;
        fw.SetNativeSize();

        HighlightButton FrontWheelsScript = FrontWheels.GetComponent<HighlightButton>();
        FrontWheelsScript.initialise(ComponentPlace.FrontWheels);

        RectTransform frontWheelsRect = FrontWheels.GetComponent<RectTransform>();

        float frontWheelsPosX = Cylinders.transform.localPosition.x + (cylindersRect.rect.width / 2) + (frontWheelsRect.rect.width / 2);

        frontWheelsRect.localPosition = new Vector3(frontWheelsPosX,wheelPosY,0);
    }
    public void NewComponentPlace(ComponentPlace place)
    {
        SelectedComponent = place; 
        SpawnUIElements();
    }
    public void NewComponentType(ComponentType type)
    {
        switch (SelectedComponent)
        {
            case ComponentPlace.Cabin:
                locoMotiveBluePrint.Cabin = type;
                break;
            case ComponentPlace.Wheels:
                locoMotiveBluePrint.Wheels = type;
                break;
            case ComponentPlace.TopEngine:
                locoMotiveBluePrint.TopEngine = type;
                break;
            case ComponentPlace.Cylinders:
                locoMotiveBluePrint.Cylinders = type;
                break;
            case ComponentPlace.FrontWheels:
                locoMotiveBluePrint.FrontWheels = type;
                break;
            default: break;
        }
        UpdateTrainArt(locoMotiveBluePrint);
        SpawnUIElements();
    }
    private void SpawnUIElements()
    {
        foreach (var part in activeComponentsToSelect)
        {
            Destroy(part);
        }
        List<ComponentType> typesToSelect = new List<ComponentType>();
        ComponentType SelectedType = new ComponentType();
        switch (SelectedComponent)
        {
            case ComponentPlace.Cabin:
                typesToSelect = CabinTypes;
                SelectedType = locoMotiveBluePrint.Cabin;
                if (SelectedType != LocoPlaceHolder[0])
                {
                    SpawnWheel(0);
                }
                break;
            case ComponentPlace.Wheels:
                typesToSelect = wheelsTypes;
                SelectedType = locoMotiveBluePrint.Wheels;
                if (SelectedType != LocoPlaceHolder[1])
                {
                    SpawnWheel(2);
                }
                break;
            case ComponentPlace.TopEngine:
                typesToSelect = TopEngineTypes;
                SelectedType = locoMotiveBluePrint.TopEngine;
                break;
            case ComponentPlace.Cylinders:
                typesToSelect = CylindersTypes;
                SelectedType = locoMotiveBluePrint.Cylinders;
                break;
            case ComponentPlace.FrontWheels:
                typesToSelect = FrontTypes;
                SelectedType = locoMotiveBluePrint.FrontWheels;
                if (SelectedType != LocoPlaceHolder[4])
                {
                    SpawnWheel(0);
                }

                break;
            default: break;
        }
        foreach (var type in typesToSelect)
        {
            if (type == SelectedType)
            {
                GameObject Sel = Instantiate(ComponentTypePrefab, SelectedParent);
                ComponentSelect Slet = Sel.GetComponent<ComponentSelect>();
                Slet.Initialise(type);
                Sel.transform.SetAsFirstSibling();
                activeComponentsToSelect.Add(Sel);
            }
            else
            {
                GameObject a = Instantiate(ComponentTypePrefab, SelectParent);
                ComponentSelect sel = a.GetComponent<ComponentSelect>();
                sel.Initialise(type);
                activeComponentsToSelect.Add(a);
            }
        }
    }
    private void SpawnWheel(int amount)
    {
        GameObject wheel = Instantiate(WheelsPrefab, SelectedParent);
        WheelScript wewheel = wheel.GetComponent<WheelScript>();
        wewheel.Initialise(amount);
        OnWheelsChanged += wewheel.SetAmount;

        activeComponentsToSelect.Add(wheel);
    }
    public void IncreaseWheel()
    {
        switch(SelectedComponent)
        {
            case ComponentPlace.Cabin:
                if (BackWheels < 1)
                {
                    BackWheels++;
                    OnWheelsChanged?.Invoke(BackWheels);
                }
                break;
            case ComponentPlace.Wheels:
                if (DrivingWheels < 1)
                {
                    DrivingWheels++;
                    OnWheelsChanged?.Invoke(DrivingWheels);
                }
                break;
            case ComponentPlace.FrontWheels :
                if (LeadingWheels < 1)
                {
                    LeadingWheels++;
                    OnWheelsChanged?.Invoke(LeadingWheels);
                }
                break;

            default: break;

        }
        UpdateTrainArt(locoMotiveBluePrint);
    }
    public void DecreaseWheel()
    {
        switch (SelectedComponent)
        {
            case ComponentPlace.Cabin:
                if (BackWheels > 0)
                {
                    BackWheels--;
                    OnWheelsChanged?.Invoke(BackWheels);
                }
                break;
            case ComponentPlace.Wheels:
                if (DrivingWheels > 0)
                {
                    DrivingWheels--;
                    OnWheelsChanged?.Invoke(DrivingWheels);
                }
                break;
            case ComponentPlace.FrontWheels:
                if (LeadingWheels > 0)
                {
                    LeadingWheels--;
                    OnWheelsChanged?.Invoke(LeadingWheels);
                }
                break;

            default: break;

        }
        UpdateTrainArt(locoMotiveBluePrint);
    }
}


[System.Serializable]
public class  LocomotiveBluePrint
{
    public ComponentType Cabin;
    public ComponentType Wheels;
    public ComponentType TopEngine;
    public ComponentType Cylinders;
    public ComponentType FrontWheels;
}
[System.Serializable]
public class LocomotiveComponent
{
    public Sprite LocomotiveSprite;
}
public enum ComponentPlace
{
    Cabin,
    Wheels,
    TopEngine,
    Cylinders,
    FrontWheels
}




