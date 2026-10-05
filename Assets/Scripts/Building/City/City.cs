using Mono.Cecil;
using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class City : MonoBehaviour
{
    public Dictionary<ResourceScript, RequestItem> requestItems = new Dictionary<ResourceScript, RequestItem>();
    [SerializeField] private Dictionary<ResourceScript, RequestItem> allowedItemsToSell = new Dictionary<ResourceScript, RequestItem>();
    [SerializeField] private float sellingMultiplierIfResourcesNeeded = 1f;
    [SerializeField] private float lowestSellingMultiplier = 0.5f;
    public float amountToStoreMultiplier = 20f;
    [SerializeField] private float demandDecreaseRateDivide = 2f;
    [SerializeField] private bool addOre = false;
    public AnimationCurve myCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

    [SerializeField] private ResourceScript SELLRESOURCETEST;

    private StorageManager storageManager;

    [SerializeField] private float timer = 0.5f;

    void Start()
    {
        storageManager = GetComponent<StorageManager>();
        if (storageManager == null) Debug.LogError("StorageManager component not found on City GameObject.");

        RequestItem requestItem = new RequestItem
        {
            amountPerMinute = 1,
            DemandProcentage = 100f
        };
        //requestItems.Add(SELLRESOURCETEST, requestItem);
        allowedItemsToSell.Add(SELLRESOURCETEST, requestItem);
        requestItems.Add(SELLRESOURCETEST, requestItem);
    }

    private void Update()
    {

        if (addOre)
        {
            storageManager.storage.AddResource(new ResourceAmount { resource = SELLRESOURCETEST, amount = 10 });
            addOre = false;
        }

        if (timer <= 0)
        {
            timer = 0.5f;
            foreach (ResourceScript resource in requestItems.Keys)
            {
                int amountLeftInStorage = storageManager.storage.GetResourceAmount(resource);
                if (amountLeftInStorage <= 0) continue;

                int removedAmount = Mathf.Min(requestItems[resource].amountPerMinute, amountLeftInStorage);

                ResourceAmount amount = new ResourceAmount
                {
                    resource = resource,
                    amount = removedAmount
                };

                storageManager.storage.RemoveResource(amount);
            }
        }
        else timer -= Time.deltaTime;

        foreach (ResourceAmount resource in storageManager.storage.GetAllResources())
        {
            int leaveAmountInStorage = 0;
            if (requestItems.ContainsKey(resource.resource))
            {
                leaveAmountInStorage = (int)(requestItems[resource.resource].amountPerMinute * amountToStoreMultiplier);
            }

            if (resource.amount <= leaveAmountInStorage) continue;

            if (allowedItemsToSell.ContainsKey(resource.resource))
            {
                int amountToSell = resource.amount - leaveAmountInStorage;
                RequestItem requestItem = allowedItemsToSell[resource.resource];
                float currentDemandPercentage = requestItem.DemandProcentage / 100;
                float newDemandPercentage = currentDemandPercentage / Mathf.Pow(demandDecreaseRateDivide, amountToSell);
                float avrageDemandPercentage = (currentDemandPercentage + newDemandPercentage) / 2;
                int MoneyToAdd = Mathf.RoundToInt(resource.resource.Sellingprice * amountToSell * avrageDemandPercentage * sellingMultiplierIfResourcesNeeded);

                storageManager.storage.RemoveResource(new ResourceAmount { resource = resource.resource, amount = amountToSell });
                requestItem.DemandProcentage = newDemandPercentage * 100;
                Money.Instance.AddMoney(MoneyToAdd);

                Debug.Log($"Sold {amountToSell} of {resource.resource.resourceName} for {MoneyToAdd} money. New demand percentage: {newDemandPercentage * 100}%");

            }
        }
    }
}
