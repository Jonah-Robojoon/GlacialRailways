using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class LocoMotiveEditor : MonoBehaviour
{
    public LocomotiveBluePrint locoMotiveBluePrint;

    [SerializeField]private Transform locoMotiveParent;
    [SerializeField]private GameObject locoMotivePrefab;

    private List<GameObject> locoMotiveParts = new List<GameObject>();











    private void UpdateTrainArt(LocomotiveBluePrint bluePrint)
    {
        foreach (var part in locoMotiveParts)
        {
            Destroy(part);
        }
        GameObject Cabin = Instantiate(locoMotivePrefab, locoMotiveParent);
        locoMotiveParts.Add(Cabin);
        Image c = Cabin.GetComponent<Image>();
        c.sprite = bluePrint.Cabin.LocomotiveSprite;
        c.preserveAspect = true;
        c.SetNativeSize();

        RectTransform cabinRect = Cabin.GetComponent<RectTransform>();

        cabinRect.localPosition = new Vector3(0, 0, 0);

        GameObject Wheels = Instantiate(locoMotivePrefab, locoMotiveParent);
        locoMotiveParts.Add(Wheels);

        Image w = Wheels.GetComponent<Image>();
        w.sprite = bluePrint.Wheels.LocomotiveSprite;
        w.preserveAspect = true;
        w.SetNativeSize();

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
        te.sprite = bluePrint.TopEngine.LocomotiveSprite;
        te.preserveAspect = true;
        te.SetNativeSize();

        RectTransform topEngineRect = TopEngine.GetComponent<RectTransform>();

        float enginePosX = cabinRect.localPosition.x+ (cabinRect.rect.width / 2)+ (topEngineRect.rect.width / 2);

        float enginePosY = wheelsRect.localPosition.y+ (wheelsRect.rect.height / 2)+ (topEngineRect.rect.height / 2);

        TopEngine.transform.localPosition = new Vector3(enginePosX, enginePosY, 0);

        GameObject Cylinders = Instantiate(locoMotivePrefab, locoMotiveParent);
        locoMotiveParts.Add(Cylinders);

        Image cly = Cylinders.GetComponent<Image>();
        cly.sprite = bluePrint.Cylinders.LocomotiveSprite;
        cly.preserveAspect = true;
        cly.SetNativeSize();

        RectTransform cylindersRect = Cylinders.GetComponent<RectTransform>();

        float cylindersPosX = Wheels.transform.localPosition.x + (wheelsRect.rect.width / 2) + (cylindersRect.rect.width / 2);

        cylindersRect.localPosition = new Vector3(cylindersPosX,wheelPosY,0);

        GameObject FrontWheels = Instantiate(locoMotivePrefab, locoMotiveParent);
        locoMotiveParts.Add(FrontWheels);

        Image fw = FrontWheels.GetComponent<Image>();
        fw.sprite = bluePrint.FrontWheels.LocomotiveSprite;
        fw.preserveAspect = true;
        fw.SetNativeSize();

        RectTransform frontWheelsRect = FrontWheels.GetComponent<RectTransform>();

        float frontWheelsPosX = Cylinders.transform.localPosition.x + (cylindersRect.rect.width / 2) + (frontWheelsRect.rect.width / 2);

        frontWheelsRect.localPosition = new Vector3(frontWheelsPosX,wheelPosY,0);
    }
    void Start()
    {
        UpdateTrainArt(locoMotiveBluePrint);
    }
}

[System.Serializable]
public class  LocomotiveBluePrint
{
    public LocomotiveComponent Cabin;
    public LocomotiveComponent Wheels;
    public LocomotiveComponent TopEngine;
    public LocomotiveComponent Cylinders;
    public LocomotiveComponent FrontWheels;
}
[System.Serializable]
public class LocomotiveComponent
{
    public Sprite LocomotiveSprite;
    public int LocomotiveComponentID;
    public int amountOfWheels;
    public bool hasWheels;
}




