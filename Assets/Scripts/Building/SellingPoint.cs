using NUnit.Framework;
using Unity.Mathematics;
using UnityEngine;
using System.Collections.Generic;

public class SellingPoint : MonoBehaviour
{
    [SerializeField] private Storage storage;
    void Start()
    {
        storage.AddWagons(1,0,100000);
        Money.Instance.AddMoney(100000);
    }

    // Update is called once per frame
    void Update()
    {
        if (storage.ResourceCount.Count > 0)
        {
            List<ResourceAmount> resourcesToSell = new List<ResourceAmount>();
            foreach (var resource in storage.ResourceCount)
            {
                int amounttoSell = resource.Value;
                if (amounttoSell > 0)
                {
                    ResourceAmount resourceAmount = new ResourceAmount { resource = resource.Key, amount = amounttoSell };
                    resourcesToSell.Add(resourceAmount);
                }
            }
            foreach (var resource in resourcesToSell)
            {
                int money = Mathf.FloorToInt(resource.amount * resource.resource.Sellingprice);

                Money.Instance.AddMoney(money * 4);
                storage.RemoveResource(resource);
                Debug.Log($"Sold {resource.amount} of {resource.resource}");
            }
        }
    }
}
