using System.Collections.Generic;
using UnityEngine;

public class AddonAddDataUI
{
    public Vector2 position;
    public bool occupied;
    public GameObject prefab;
    public string name;
}

public enum SpecificAddonIndustry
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

