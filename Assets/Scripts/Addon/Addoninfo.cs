using System.Collections.Generic;
using UnityEngine;

public class AddonAddDataUI
{
    public Vector2 position;
    public bool occupied;
    public AddonSearchData addonData;

}

public enum AddonSpecificIndustry
{
    Extraction,
    HeavyIndustry,
    LightIndustry,
    None
}
public enum AddonSpecificBuilding
{
    Lumberyard,
    Sawmill,
    None
}

