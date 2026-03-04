using UnityEngine;

[CreateAssetMenu(fileName = "LumberYard", menuName = "Production/LumberYard")]
public class LumberYard : ScriptableObject
{
    public ResourceAmount[] input;
    public ResourceAmount[] output;
    public float productionTime = 1f;
}

[System.Serializable]
public struct ResourceAmount
{
    public string resourceName;
    public int amount;
}
