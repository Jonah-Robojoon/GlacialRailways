using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using System;
using Unity.VisualScripting;

public class LocoMotiveEditor : MonoBehaviour
{
    public static LocoMotiveEditor Instance;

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
        locoMotiveBluePrint.Cabin = CabinTypes[0];
        locoMotiveBluePrint.Wheels = wheelsTypes[0];
        locoMotiveBluePrint.TopEngine = TopEngineTypes[0];
        locoMotiveBluePrint.Cylinders = CylindersTypes[0];
        locoMotiveBluePrint.FrontWheels = FrontTypes[0];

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
    private void SpawnUIElements()
    {
        foreach (var part in activeComponentsToSelect)
        {
            Destroy(part);
        }
        if (SelectedComponent == ComponentPlace.Cabin || SelectedComponent == ComponentPlace.Wheels || SelectedComponent == ComponentPlace.FrontWheels)
        {
            GameObject wheel = Instantiate(WheelsPrefab, SelectedParent);
            activeComponentsToSelect.Add(wheel);
        }
        GameObject a = Instantiate(ComponentTypePrefab, SelectedParent);
        GameObject b = Instantiate(ComponentTypePrefab, SelectParent);
        GameObject c = Instantiate(ComponentTypePrefab, SelectParent);

        activeComponentsToSelect.Add(a);
        activeComponentsToSelect.Add(b);
        activeComponentsToSelect.Add(c);
    }
    public void IncreaseWheel()
    {
        switch(SelectedComponent)
        {
            case ComponentPlace.Cabin:
                if (BackWheels < 2)
                {
                    BackWheels++;
                }break;
            case ComponentPlace.Wheels:
                if (DrivingWheels < 3)
                {
                    DrivingWheels++;
                }break;
            case ComponentPlace.FrontWheels :
                if (LeadingWheels < 2)
                {
                    LeadingWheels++;
                }break;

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
                }
                break;
            case ComponentPlace.Wheels:
                if (DrivingWheels > 0)
                {
                    DrivingWheels--;
                }
                break;
            case ComponentPlace.FrontWheels:
                if (LeadingWheels > 0)
                {
                    LeadingWheels--;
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




