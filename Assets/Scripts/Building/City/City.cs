using Mono.Cecil;
using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class City : MonoBehaviour
{

    [SerializeField] private List<ResourceRequestsPerLevel> resourceRequestsPerLevel = new List<ResourceRequestsPerLevel>();
    [SerializeField] private CityBuilder cityBuilder;
    public Dictionary<ResourceScript, RequestItem> requestItems = new Dictionary<ResourceScript, RequestItem>();
    public Dictionary<ResourceScript, RequestItem> allowedItemsToSell = new Dictionary<ResourceScript, RequestItem>();

    public Dictionary<ResourceScript, ResourceAmount> resourcePoints = new Dictionary<ResourceScript, ResourceAmount>();
    [SerializeField] private float sellingMultiplierIfResourcesNeeded = 1f;
    [SerializeField] private float lowestSellingMultiplier = 0.5f;
    [SerializeField] private int amountToStoreMultiplier = 10;
    public float amountToSeeStorageMultiplier = 5f;
    public float amountNeededToUpgradeMultiplier = 2f;
    [SerializeField] private float demandDecreaseRateDivide = 2f;
    [SerializeField] private bool addOre = false;
    [SerializeField] private bool addPlates = false;
    [SerializeField] private bool setRequestItems = false;
    public AnimationCurve myCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

    public int percentageToNextLevel = 0;
    public int currentLevel = 1;

    [SerializeField] private ResourceScript SELLRESOURCETEST;
    [SerializeField] private ResourceScript SELLRESOURCETEST2;

    private StorageManager storageManager;

    [SerializeField] private float timer = 0.5f;

    private void Awake()
    {
        resourceRequestsPerLevel.Add(new ResourceRequestsPerLevel
        {
            level = 1,
            resourceRequests = new Dictionary<ResourceScript, RequestItem>
            {
                { SELLRESOURCETEST, new RequestItem { amountPerMinute = 30 } }
            }
        });
        resourceRequestsPerLevel.Add(new ResourceRequestsPerLevel
        {
            level = 2,
            resourceRequests = new Dictionary<ResourceScript, RequestItem>
            {
                { SELLRESOURCETEST, new RequestItem { amountPerMinute = 60 } },
                { SELLRESOURCETEST2, new RequestItem { amountPerMinute = 30 } }
            }
        });
        resourceRequestsPerLevel.Add(new ResourceRequestsPerLevel
        {
            level = 3,
            resourceRequests = new Dictionary<ResourceScript, RequestItem>
            {
                { SELLRESOURCETEST, new RequestItem { amountPerMinute = 120 } },
                { SELLRESOURCETEST2, new RequestItem { amountPerMinute = 60 } }
            }
        });
    }

    void Start()
    {
        CityManager.instance.AddCity(this.gameObject);

        storageManager = GetComponent<StorageManager>();
        if (storageManager == null) Debug.LogError("StorageManager component not found on City GameObject.");

        SetRequestItems(currentLevel);
    }

    private void SetRequestItems(int level)
    {
        cityBuilder.SetCityLevel(level);
        level -= 1; // Adjust for 0-based index
        if (level < 0 || level >= resourceRequestsPerLevel.Count) return;

        ResourceRequestsPerLevel requests = resourceRequestsPerLevel[level];
        foreach (var kvp in requests.resourceRequests)
        {
            RequestItem requestItem = new RequestItem
            {
                amountPerMinute = kvp.Value.amountPerMinute,
                DemandProcentage = 100f
            };
            if (requestItem.amountPerMinute >= 60)
            {
                requestItem.amountRemovePerTick = requestItem.amountPerMinute / 60;
                requestItem.secondsPerTick = 1f;
            }
            else
            {
                requestItem.amountRemovePerTick = 1;
                requestItem.secondsPerTick = 60f / requestItem.amountPerMinute;
            }

            if (requestItems.ContainsKey(kvp.Key)) { requestItems[kvp.Key] = kvp.Value; }
            else { requestItems.Add(kvp.Key, requestItem); }

            if (allowedItemsToSell.ContainsKey(kvp.Key)) { allowedItemsToSell[kvp.Key] = kvp.Value; }
            else { allowedItemsToSell.Add(kvp.Key, requestItem); }

            if (resourcePoints.ContainsKey(kvp.Key)) {}
            else { resourcePoints.Add(kvp.Key, new ResourceAmount { resource = kvp.Key, amount = 0 }); }
        }
        Debug.Log($"Set request items for level {level + 1}. Request items: {string.Join(", ", requestItems.Keys)}");
    }

    private void Update()
    {
        if (percentageToNextLevel >= 100)
        {
            currentLevel += 1;
            SetRequestItems(currentLevel);
        }

        if (addOre)
        {
            storageManager.storage.AddResource(new ResourceAmount { resource = SELLRESOURCETEST, amount = 10 });
            addOre = false;
        }
        if (addPlates)
        {
            storageManager.storage.AddResource(new ResourceAmount { resource = SELLRESOURCETEST2, amount = 10 });
            addPlates = false;
        }
        if (setRequestItems)
        {
            setRequestItems = false;
            SetRequestItems(currentLevel);
        }

        foreach (ResourceAmount resource in storageManager.storage.GetAllResources())
        {
            int MoneyToAdd = Mathf.RoundToInt(resource.resource.Sellingprice * resource.amount);
            Money.Instance.AddMoney(MoneyToAdd);
            if (resourcePoints.ContainsKey(resource.resource))
            {
                int currentPoints = resourcePoints[resource.resource].amount;
                resourcePoints[resource.resource] = new ResourceAmount
                {
                    resource = resource.resource,
                    amount = Mathf.Min(currentPoints + resource.amount, amountToStoreMultiplier * requestItems[resource.resource].amountPerMinute)
                };
            }
            storageManager.storage.RemoveResource(resource);
        }

        float totalNeededResourceCapacity = 0f;
        float totalResourceAmount = 0f;
        
        for (int i = 0; i < resourcePoints.Count; i++)
        {
        
            ResourceScript resourceScript = new List<ResourceScript>(resourcePoints.Keys)[i];
            ResourceAmount resourceAmount = resourcePoints[resourceScript];
        
            totalNeededResourceCapacity += requestItems[resourceScript].amountPerMinute * amountNeededToUpgradeMultiplier;
            totalResourceAmount += Mathf.Min(resourcePoints[resourceScript].amount, (requestItems[resourceScript].amountPerMinute * amountNeededToUpgradeMultiplier));
        
            if (requestItems[resourceScript].timer <= 0)
            {
                    requestItems[resourceScript].timer = requestItems[resourceScript].secondsPerTick;
            
                    int amountLeftInStorage = resourceAmount.amount;
                    if (amountLeftInStorage <= 0) continue;
            
                    int removedAmount = Mathf.Min(requestItems[resourceAmount.resource].amountRemovePerTick, amountLeftInStorage);
                Debug.Log($"Attempting to remove {removedAmount}. Amount per tick: {requestItems[resourceAmount.resource].amountRemovePerTick} Current amount: {amountLeftInStorage}");

                ResourceAmount amount = new ResourceAmount
                    {
                        resource = resourceAmount.resource,
                        amount = resourceAmount.amount - removedAmount
                    };
                    Debug.Log($"Removed {removedAmount} of {resourceAmount.resource.resourceName} from resource points. New amount: {amount.amount}");
                    resourcePoints[resourceScript] = amount;
            }
            else
            {
                requestItems[resourceScript].timer -= Time.deltaTime;
                continue;
            }
        }
    percentageToNextLevel = Mathf.RoundToInt((totalResourceAmount / totalNeededResourceCapacity) * 100);
    }
}

public struct ResourceRequestsPerLevel
{
    public int level;
    public Dictionary<ResourceScript, RequestItem> resourceRequests;
}
