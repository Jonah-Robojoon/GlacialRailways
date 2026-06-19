using UnityEngine;
using System.Collections.Generic;
using System;
using UnityEngine.InputSystem;


public class Storage : MonoBehaviour
{
    private ResourceAmount[] ResourceSlots;

    private void Update()
    {
        
    }


    public bool HasResource(ResourceScript resource, int requiredAmount)
    {
        for (int i = 0; i < ResourceSlots.Length; i++)
        {
            if (ResourceSlots[i] != null && ResourceSlots[i].resource == resource)
            {
                if (ResourceSlots[i].amount >= requiredAmount)
                {
                    return true;
                }
            }
        }
        return false;
    }

    public int GetResourceAmount(ResourceScript resource)
    {
        int totalAmount = 0;
        for (int i = 0; i < ResourceSlots.Length; i++)
        {
            if (ResourceSlots[i] != null && ResourceSlots[i].resource == resource)
            {
                totalAmount += ResourceSlots[i].amount;
            }
        }
        return totalAmount;
    }

    public int GetEmptySlotCount()
    {
        int emptySlotCount = 0;
        for (int i = 0; i < ResourceSlots.Length; i++)
        {
            if (ResourceSlots[i] == null)
            {
                emptySlotCount++;
            }
        }
        return emptySlotCount;
    }

    public bool HasEmptySpace(ResourceScript resource, int amount)
    {
        for (int i = 0; i < ResourceSlots.Length; i++)
        {
             if (ResourceSlots[i].resource == resource && ResourceSlots[i].amount + amount <= resource.stackSize)
            {
                return true;
            }
        }
        return false;
    }


    public void AddResource(ResourceScript resource, int amount)
    {
        for (int i = 0; i < ResourceSlots.Length; i++)
        {
            if (ResourceSlots[i] != null && ResourceSlots[i].resource == resource)
            {
                ResourceSlots[i].amount += amount;
                Debug.Log("Added " + amount + " of " + resource.resourceName + ResourceSlots[i].amount);
                return;
            }
        }
        for (int i = 0; i < ResourceSlots.Length; i++)
        {
            if (ResourceSlots[i] == null)
            {
                ResourceSlots[i] = new ResourceAmount { resource = resource, amount = amount };
                return;
            }
        }
        Debug.LogWarning("No empty slots available to add the resource.");
    }
    public void RemoveResource(ResourceScript resource, int amount)
    {
        for (int i = 0; i < ResourceSlots.Length; i++)
        {
            if (ResourceSlots[i] != null && ResourceSlots[i].resource == resource)
            {
                ResourceSlots[i].amount -= amount;
                if (ResourceSlots[i].amount < 0)
                {
                    Debug.LogWarning("how did it set lower than zero Bug!");
                    ResourceSlots[i].amount = 0;
                }
                return;
            }
        }
        Debug.LogWarning("Resource not found in storage.");
    }
    public void RemoveTrainResource(ResourceScript resource, int amount)
    {
        for (int i = 0; i < ResourceSlots.Length; i++)
        {
            if (ResourceSlots[i] != null && ResourceSlots[i].resource == resource)
            {
                ResourceSlots[i].amount -= amount;
                if (ResourceSlots[i].amount < 0)
                {
                    Debug.LogWarning("how did it set lower than zero Bug!");
                    ResourceSlots[i].amount = 0;
                }
                if (ResourceSlots[i].amount == 0)
                {
                    ResourceSlots[i] = null; // Clear the slot if the amount reaches zero
                }
                return;
            }
        }
        Debug.LogWarning("Resource not found in storage.");
    }
    public void InitialiseResource(ResourceScript resource, int slotsToReserve)
    {
        int reservedCount = 0;

        for (int i = 0; i < ResourceSlots.Length; i++)
        {
            if (reservedCount >= slotsToReserve)
            {
                break;
            }
            if (ResourceSlots[i] == null)
            {
                ResourceSlots[i] = new ResourceAmount { resource = resource, amount = 0 };
                reservedCount++;
            }
        }
    }

    public void addResourceSlots(int maxStorageSlots)
    {
        if (ResourceSlots == null)
        {
            ResourceSlots = new ResourceAmount[maxStorageSlots];
        }
        else if (ResourceSlots.Length != maxStorageSlots) 
        {
            Array.Resize(ref ResourceSlots, maxStorageSlots);
        }

    }
}
[System.Serializable]
public class ResourceAmount
{
    public ResourceScript resource;
    public int amount;
}
