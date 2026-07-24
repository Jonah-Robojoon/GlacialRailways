using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;


public class Storage : MonoBehaviour
{
    public List<SubStorage> Wagons = new List<SubStorage>();
    public Dictionary<ResourceScript, int> ResourceCount = new Dictionary<ResourceScript, int>();
    public Dictionary<int, List<ResourceAmount>> RequestTake = new Dictionary<int, List<ResourceAmount>>();
    public Dictionary<int, List<ResourceAmount>> RequestGive = new Dictionary<int, List<ResourceAmount>>();



    [SerializeField]private ResourceScript resourceScript;

    [SerializeField] private TextMeshPro display; // remove later

    public bool SpawnStuff;

    private void Update()
    {
        if (SpawnStuff)
        {
            SpawnStuff = false;
            AddResource(new ResourceAmount { resource = resourceScript, amount = 200 });
        }
        if (Keyboard.current.tKey.wasPressedThisFrame)
        {
            foreach (var item in ResourceCount)
            {
                Debug.Log("item: " + item.Key + "  amount: " + item.Value);
            }
        }

        //StringBuilder sb = new StringBuilder();

        //foreach (var item in ResourceCount)
        //{
        //    sb.AppendLine($"name: {item.Key.name}  amount: {item.Value}");
        //}

        //display.text = sb.ToString();

    }
    




    public float TotalWeight;

    private void CalculateWeight()
    {
        TotalWeight = 0;
        foreach (SubStorage wagon in Wagons)
        {
            TotalWeight += wagon.CurrentWeight;
        }
    }

    public void AddWagons(int amount,int baseWeight,float maxMass)
    {
        for (int i = 0; i < amount; i++)
        {
            Wagons.Add(new SubStorage { Baseweight = baseWeight, MaxMass = maxMass });
        }
        CalculateWeight();
    }

    public int RemoveWagons(int amount)
    {
        int removedCount = 0;
        
        for (int i = Wagons.Count - 1; i >= 0; i--)
        {
            // Stop if we've removed the requested amount
            if (removedCount >= amount)
            {
                break;
            }

            if (Wagons[i].resources.Count == 0)
            {
                Wagons.RemoveAt(i);
                removedCount++; 
            }
        }
        
        CalculateWeight();
        return removedCount;
    }

    //dicanary that holds the amount of each resource in the storage, if a resource is not in the storage it will not be in the dictionary
    public int GetResourceAmount(ResourceScript resource)
    {
        if (!ResourceCount.ContainsKey(resource))
        {
            return 0;
        }
        return ResourceCount[resource];
    }
    public List<ResourceAmount> GetAllResources()
    {
        List<ResourceAmount> resources = new List<ResourceAmount>();
        foreach (KeyValuePair<ResourceScript, int> resource in ResourceCount)
        {
            resources.Add(new ResourceAmount { resource = resource.Key, amount = resource.Value });
        }
        return resources;
    }

    //checks if there is space for the resource in the storage, returns true if there is space, false if not
    public bool CheckSpace(ResourceAmount resource)
    {
        int amountLeft = resource.amount;
        
        foreach (SubStorage wagon in Wagons)
        {
            if (!wagon.isFull && wagon.resources.Exists(r => r.resource == resource.resource))
            {
                amountLeft -= wagon.GetAmountThatCanBeAdded(new ResourceAmount { resource = resource.resource, amount = amountLeft });
                if (amountLeft <= 0)
                {
                    return true;
                }
            }
        }
        
        if (amountLeft > 0)
        {
            foreach (SubStorage wagon in Wagons)
            {
                if (!wagon.isFull)
                {
                    amountLeft -= wagon.GetAmountThatCanBeAdded(new ResourceAmount { resource = resource.resource, amount = amountLeft });
                    if (amountLeft <= 0)
                    {
                        return true;
                    }
                }
            }
        }
        
        return false;
    }
    public int GetAvailableSpace(ResourceAmount resource)
    {
        int amountLeft = resource.amount;
        
        foreach (SubStorage wagon in Wagons)
        {
            if (!wagon.isFull && wagon.resources.Exists(r => r.resource == resource.resource))
            {
                amountLeft -= wagon.GetAmountThatCanBeAdded(new ResourceAmount { resource = resource.resource, amount = amountLeft });
                if (amountLeft <= 0)
                {
                    return resource.amount;
                }
            }
        }
        
        if (amountLeft > 0)
        {
            foreach (SubStorage wagon in Wagons)
            {
                if (!wagon.isFull)
                {
                    amountLeft -= wagon.GetAmountThatCanBeAdded(new ResourceAmount { resource = resource.resource, amount = amountLeft });
                    if (amountLeft <= 0)
                    {
                        return resource.amount;
                    }
                }
            }
        }
        
        return resource.amount - amountLeft;
    }



    // Returns the amount of resource that could not be added
    public int AddResource(ResourceAmount resource)
    {
        if (!ResourceCount.ContainsKey(resource.resource))
        {
            ResourceCount.Add(resource.resource,0);
        }
        int amountLeft = resource.amount;
        foreach (SubStorage wagon in Wagons)
        {
            if (!wagon.isFull && wagon.resources.Exists(r => r.resource == resource.resource))
            {
                amountLeft = wagon.AddResource(resource);
                if (amountLeft == 0)
                {
                    CalculateWeight();
                    ResourceCount[resource.resource] += resource.amount;
                    return 0;
                }
            }

        }
        if (amountLeft > 0)
        {
            foreach (SubStorage wagon in Wagons)
            {
                if (!wagon.isFull)
                {
                    amountLeft = wagon.AddResource(new ResourceAmount { resource = resource.resource, amount = amountLeft });
                    if (amountLeft == 0)
                    {
                        CalculateWeight();
                        ResourceCount[resource.resource] += resource.amount;
                        return 0;
                    }
                }
            }
        }
        CalculateWeight();
        return amountLeft;
    }


    // Returns the amount of resource that could not be removed
    public int RemoveResource(ResourceAmount resource)  
    {
        if (!ResourceCount.ContainsKey(resource.resource))
        {
            Debug.LogWarning("Trying to remove a resource that is not in the storage");
            return resource.amount;
        }
        int amountLeft = resource.amount;
        foreach (SubStorage wagon in Wagons)
        {
            if (wagon.resources.Exists(r => r.resource == resource.resource))
            {

                ResourceAmount toRemove = new ResourceAmount { resource = resource.resource, amount = amountLeft };
                
                amountLeft = wagon.RemoveResource(toRemove);
                
                if (amountLeft == 0)
                {
                    ResourceCount[resource.resource] -= resource.amount;
                    if (ResourceCount[resource.resource] <= 0)
                    {
                        ResourceCount.Remove(resource.resource);
                    }
                    CalculateWeight();
                    return 0;
                }
            }
        }
        ResourceCount[resource.resource] -= (resource.amount - amountLeft);
        CalculateWeight();
        return amountLeft;
    }
}
public class SubStorage
{
    public bool isFull;

    public float CurrentMass;
    public float CurrentWeight;

    public float Baseweight;

    public float MaxMass;

    public List<ResourceAmount> resources = new List<ResourceAmount>();

    public void UpdateWeight()
    {
        CurrentWeight = 0;
        CurrentWeight += Baseweight;

        foreach (ResourceAmount resource in resources)
        {
            CurrentWeight += (resource.amount * resource.resource.Weight);
        }
    }




    public int AddResource(ResourceAmount resource)
    {
        int amountThatCanBeAdded = GetAmountThatCanBeAdded(resource);
        if (amountThatCanBeAdded != 0)
        {
            ResourceAmount existingResource = resources.Find(r => r.resource == resource.resource);

            if (existingResource != null)
            {
                CurrentMass += (amountThatCanBeAdded * resource.resource.Mass);
                existingResource.amount += amountThatCanBeAdded;
            }
            else
            {
                resources.Add(new ResourceAmount { resource = resource.resource, amount = amountThatCanBeAdded });
                CurrentMass += (amountThatCanBeAdded * resource.resource.Mass);
            }

            int amountLeft = resource.amount - amountThatCanBeAdded;
            if (amountLeft > 0)
            {
                if ((CurrentMass + 5) < MaxMass)
                {
                    UpdateWeight();
                    return amountLeft;

                }
                isFull = true;
                UpdateWeight();
                return amountLeft;
            }
            else
            {
                UpdateWeight();
                return 0;
            }
        }
        Debug.LogWarning("There is a logic error");
        return resource.amount;
    }

    public int RemoveResource(ResourceAmount resource)
    {
        ResourceAmount existingResource = resources.Find(r => r.resource == resource.resource);

        if (existingResource != null)
        {
            if (existingResource.amount >= resource.amount)
            {
                CurrentMass -= (resource.amount * resource.resource.Mass);
                existingResource.amount -= resource.amount;
                isFull = false;
                UpdateWeight();
                return 0;
            }
            if (existingResource.amount < resource.amount)
            {
                CurrentMass -= (existingResource.amount * resource.resource.Mass);
                int amountCurrentlyHeld = existingResource.amount;
                resources.Remove(existingResource);
                isFull = false;
                UpdateWeight();
                return resource.amount - amountCurrentlyHeld;
            }
        }
        Debug.LogWarning("There is a logic error");
        UpdateWeight();
        return resource.amount;
    }
    public int GetAmountThatCanBeAdded(ResourceAmount resource)
    {
        float addedMass = resource.resource.Mass * resource.amount;
        addedMass += CurrentMass;
        if (addedMass < MaxMass)
        {
            return resource.amount;
        }
        float diffrence = MaxMass - CurrentMass;
        int AmountThatCanBeAdded = Mathf.FloorToInt(diffrence / resource.resource.Mass);
        return AmountThatCanBeAdded;
    }
}
    [System.Serializable]
public class ResourceAmount
{
    public ResourceScript resource;
    public int amount;
}
