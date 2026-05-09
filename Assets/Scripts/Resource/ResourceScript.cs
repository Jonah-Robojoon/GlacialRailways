using UnityEngine;

[CreateAssetMenu(fileName = "ResourceScript", menuName = "ResourceMenu/ResourceScript")]
public class ResourceScript : ScriptableObject
{
    public string resourceName;

    public int resourceTier;
    public int stackSize;
    public float ProductionTime;

    public Sprite resourceUISprite;
}
