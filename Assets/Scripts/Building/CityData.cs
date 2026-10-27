using Mono.Cecil;
using UnityEngine;

[System.Serializable]
public class RequestItem
{
    public int amountPerMinute;
    public int amountRemovePerTick;
    public float secondsPerTick = 1f;
    public float timer = 0f;
    public float DemandProcentage = 100f;
}
