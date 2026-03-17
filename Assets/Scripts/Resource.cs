
public enum ResourceName
{
    Wood,
    Plank
}

[System.Serializable]
public class ResourceAmount
{
    public ResourceName Name;
    public int Amount;
    public int StorageMax;

    public ResourceAmount(ResourceName name, int amount, int storageMax)
    {
        Name = name;
        Amount = amount;
        StorageMax = storageMax;
    }
}
