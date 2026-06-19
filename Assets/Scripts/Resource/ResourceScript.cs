using UnityEngine;

[CreateAssetMenu(fileName = "ResourceScript", menuName = "ResourceMenu/ResourceScript")]
public class ResourceScript : ScriptableObject
{
    public string resourceName;
    public Sprite resourceUISprite;

    public float Weight;
    public float Mass;

    public float Sellingprice;
}
