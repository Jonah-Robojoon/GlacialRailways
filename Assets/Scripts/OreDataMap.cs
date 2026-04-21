using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "OreDataMap", menuName = "Scriptable Objects/OreDataMap")]
public class OreDataMap : ScriptableObject
{
    public List<OreSavaData> oreDataList = new List<OreSavaData>();

}
