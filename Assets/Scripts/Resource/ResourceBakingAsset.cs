using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "ResourceBakingAsset", menuName = "ResourceMenu/ResourceBakingAsset")]
public class ResourceBakingAsset : ScriptableObject
{
    
    public List<ResourcemapsaveData> ResourceBakingMap = new List<ResourcemapsaveData>();
}
