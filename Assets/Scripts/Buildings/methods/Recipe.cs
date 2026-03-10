using UnityEngine;

[CreateAssetMenu(fileName = "recipe", menuName = "Production/recipe")]
public class recipe : ScriptableObject
{
    public ResourceAmount[] input;
    public ResourceAmount[] output;
    public float productionTime = 1f;
}