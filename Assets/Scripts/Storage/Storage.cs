using UnityEngine;
using System.Collections.Generic;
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
    public void Addresource(ResourceName resourceName, int amounttoadd, out int value)
    {
        if (storage.ContainsKey(resourceName))
        {
            if ((storage[resourceName].Amount += amounttoadd) > storage[resourceName].StorageMax)
            {
                int ret = storage[resourceName].Amount - storage[resourceName].StorageMax;
                value = ret;
                return;
            }
            if ((storage[resourceName].Amount += amounttoadd) <= storage[resourceName].StorageMax)
            {
                storage[resourceName].Amount += amounttoadd;
                value = 0;
                return;
            }
            value = amounttoadd; return;
        }
        value = amounttoadd; return;
    }
    public void Removeresource(ResourceName resourceName, int amounttoremove, out int value)
    {
        if (storage.ContainsKey(resourceName))
        {
            if ((storage[resourceName].Amount -= amounttoremove) < 0)
            {
                int ret = amounttoremove - storage[resourceName].Amount;
                value = ret;
                return;
            }
            if ((storage[resourceName].Amount -= amounttoremove) >= 0)
            {
                storage[resourceName].Amount -= amounttoremove;
                value = 0;
                return;
            }
            value = amounttoremove; return;
        }
        value = amounttoremove; return;
    }
}
