using UnityEngine;

[CreateAssetMenu(fileName = "recipe", menuName = "Production/recipe")]
public class Recipe : ScriptableObject
{
    public ResourceAmount[] inputs;
    public ResourceAmount[] outputs;
    public float productionTime = 1f;
}