using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "ScriptableProcesser", menuName = "BuildingMenu/ScriptableProcesser")]

public class ScriptableProcesser : ScriptableObject
{
    public bool Locked = false;
    public bool extractor;

    public List<ResourceAmount> inputResources;
    public List<ResourceAmount> outputResources;

    public float productionSpeed;
    public float baseProductionTime;
}
