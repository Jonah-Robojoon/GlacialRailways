using System.Collections.Generic;
using UnityEngine;
using System;

public class Storage : MonoBehaviour
{
    Dictionary<ResourceName, ResourceAmount> storage = new Dictionary<ResourceName, ResourceAmount>();

    public void AddResourcetostorage(ResourceAmount resource)
    {
        if (!storage.ContainsKey(resource.Name))
        {
            storage.Add(resource.Name, resource);
        }
    }

    public void Addresource(ResourceName resourceName, int amounttoadd, out int leftOver)
    {
        if (storage.ContainsKey(resourceName))
        {
            int proposedAmount = storage[resourceName].Amount + amounttoadd;

            if (proposedAmount > storage[resourceName].StorageMax)
            {
                leftOver = proposedAmount - storage[resourceName].StorageMax;
                storage[resourceName].Amount = storage[resourceName].StorageMax;
            }
            else
            {
                storage[resourceName].Amount = proposedAmount;
                leftOver = 0;
                Debug.Log("Added " + amounttoadd + " " + resourceName + " to storage. Current amount: " + storage[resourceName].Amount);
            }
        }
        else
        {
            AddResourcetostorage(new ResourceAmount(resourceName, amounttoadd, 1000));
            leftOver = 0;
        }
    }

    public void Removeresource(ResourceName resourceName, int amounttoremove, out int missing)
    {
        if (storage.ContainsKey(resourceName))
        {
            int proposedAmount = storage[resourceName].Amount - amounttoremove;

            if (proposedAmount < 0)
            {
                missing = amounttoremove - storage[resourceName].Amount;
                storage[resourceName].Amount = 0;
            }
            else
            {
                storage[resourceName].Amount = proposedAmount;
                missing = 0;
            }
        }
        else
        {
            missing = amounttoremove; 
        }
    }


    public bool HasEnoughResource(ResourceName resourceName, int requiredAmount)
    {
        if (storage.TryGetValue(resourceName, out ResourceAmount resource))
        {
            return resource.Amount >= requiredAmount;
        }
        return requiredAmount == 0;
    }

    public bool HasSpaceFor(ResourceName resourceName, int amountToAdd)
    {
        if (storage.TryGetValue(resourceName, out ResourceAmount resource))
        {
            return (resource.Amount + amountToAdd) <= resource.StorageMax;
        }
        return true;
    }
}

