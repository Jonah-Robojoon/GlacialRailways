
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DispersePoint : MonoBehaviour
{
    [SerializeField] private GameObject Stationbutton;

    public List<StorageManager> connectedStorages = new List<StorageManager>();

    public List<ResourceScript> totalTakeItems = new List<ResourceScript>();
    public List<ResourceScript> totalGiveItems = new List<ResourceScript>();

    [SerializeField]Material outline;

    public bool isSelected = false;

    private List <GameObject> BuildingsToOutline = new List<GameObject>();

    private Station StationScript;
    private void Start()
    {
        StationScript = GetComponent<Station>();
        CheckNeighborsForStorages();
        StationManager.Instance.Stations.Add(transform.position, StationScript);
        BuildingsToOutline.Add(gameObject);
        GameObject stationButtonInstance = Instantiate(Stationbutton, transform.position, Quaternion.identity, transform);
        
        Debug.LogWarning(StationScript.StationName + " button created at position: " + transform.position);

        stationButtonInstance.GetComponentInChildren<RouteStationButton>().SetStation(StationScript);
    }
    public void Update()
    {
        if (isSelected)
        {
            AddOutlineToBuildings();
        }
        else
        {
            foreach (GameObject building in BuildingsToOutline)
            {
                if (building.TryGetComponent<SpriteRenderer>(out SpriteRenderer sr))
                {
                    RemoveOutline(sr);
                }
            }
        }
    }

    public void AddOutlineToBuildings()
    {
        foreach (GameObject building in BuildingsToOutline)
        {
            if (building.TryGetComponent<SpriteRenderer>(out SpriteRenderer sr))
            {
                sr.material = outline;

                MaterialPropertyBlock block = new MaterialPropertyBlock();

                sr.GetPropertyBlock(block);
                block.SetFloat("_Outline", 1f);

                sr.SetPropertyBlock(block);
            }
        }
    }
    public void RemoveOutline(SpriteRenderer sr)
    {
        MaterialPropertyBlock block = new MaterialPropertyBlock();

        sr.GetPropertyBlock(block);
        block.SetFloat("_Outline", 0f);

        sr.SetPropertyBlock(block);
    }



    public void UpdateScript()
    {
        Debug.Log("Updating DispersePoint script.");
        CheckNeighborsForStorages();
    }

    private void CheckNeighborsForStorages()
    {
        List<StorageManager> newConnectedStorages = new List<StorageManager>();
        foreach (Vector2 tile in StationScript.occupiedTiles)
        {
            Debug.Log($"Checking neighbors for tile at {tile}");    
            List<Vector3Int> neighbors = GridManager.instance.GetNeighbors(GridManager.instance.grid.WorldToCell(tile));
            foreach (Vector3Int pos in neighbors)
            {
                Debug.Log($"Checking neighbor at {pos}");
                GameObject building = Building.instance.GetBuilding(pos);

                if (building == null) continue;
                if (building.TryGetComponent<StorageManager>(out StorageManager storage))
                {
                    BuildingsToOutline.Add(building);
                    if (newConnectedStorages.Contains(storage)) { continue; }
                    newConnectedStorages.Add(storage);
                }
            }

        }
        connectedStorages = newConnectedStorages;

        CheckStorageItems();
    }

    private void CheckStorageItems()
    {
        foreach (StorageManager storage in connectedStorages)
        {
            if (storage.TryGetComponent<StationProcesser>(out StationProcesser stationprocesser))
            {
                foreach (ResourceScript item in stationprocesser.GetOutputs())
                {
                    if (!totalTakeItems.Contains(item))
                    {
                        totalTakeItems.Add(item);
                    }
                }

                foreach (ResourceScript item in stationprocesser.GetInputs())
                {
                    if (!totalGiveItems.Contains(item))
                    {
                        totalGiveItems.Add(item);
                    }
                }
            }
            else
            {
                totalTakeItems = ResourceManager.Instance.resources;
                totalGiveItems = ResourceManager.Instance.resources;
                break;
            }
        }
    }

    public List<ResourceAmount> GetAlreaddyGaveAmount(int trainID)
    {
        List<ResourceAmount> amount = new List<ResourceAmount>();
        foreach (StorageManager storageManager in connectedStorages)
        {
            storageManager.storage.RequestGive.TryGetValue(trainID, out List<ResourceAmount> alreaddyGaveAmount);

            if (alreaddyGaveAmount != null)
            {
                amount.AddRange(alreaddyGaveAmount);
            }
        }
        return amount;
    }

    public int GetTotalResourceAmount(ResourceScript resource)
    {
        int totalAmount = 0;
        foreach (StorageManager storageManager in connectedStorages)
        {
            totalAmount += storageManager.storage.GetResourceAmount(resource);
        }
        return totalAmount;
    }

    public int GetTotalAvailableGhostSpace(ResourceAmount resource)
    {
        int totalSpace = 0;
        foreach (StorageManager storageManager in connectedStorages)
        {
            totalSpace += storageManager.ghostStorage.GetAvailableSpace(resource);
        }
        return totalSpace;
    }

    public void AddResourceToGhostStorages(ResourceAmount resourceAmount, int trainID)
    {
        List<int> amountToAddToGhostStorage = Balance(resourceAmount);
        Debug.Log("Amount to add to ghost storages: " + string.Join(", ", amountToAddToGhostStorage));
        for (int i = 0; i < amountToAddToGhostStorage.Count; i++)
        {
            Debug.Log("Adding " + amountToAddToGhostStorage[i] + " to ghost storage " + i);
            connectedStorages[i].ghostStorage.AddResource(new ResourceAmount { resource = resourceAmount.resource, amount = amountToAddToGhostStorage[i] });

            if (!connectedStorages[i].storage.RequestGive.ContainsKey(trainID))
            {
                List<ResourceAmount> newList = new List<ResourceAmount>();
                connectedStorages[i].storage.RequestGive.Add(trainID, newList);
            }

            connectedStorages[i].storage.RequestGive.TryGetValue(trainID, out List<ResourceAmount> ListToAdd);
            // WARNING could cause problems if the same resource is added multiple times for the same trainID, as it will create multiple entries for the same resource. Consider checking if the resource already exists in the list and updating its amount instead of adding a new entry.
            bool alreadyExists = false;
            for (int j = 0; j < ListToAdd.Count; j++)
            {
                if (ListToAdd[i].resource == resourceAmount.resource)
                {
                    ListToAdd[i].amount += amountToAddToGhostStorage[i];
                    alreadyExists = true;
                    break;
                }
            }
            if (!alreadyExists)
            {
                ListToAdd.Add(new ResourceAmount { resource = resourceAmount.resource, amount = amountToAddToGhostStorage[i] });
            }
        }
    }

    public void AddResourceToStorages(ResourceAmount resourceAmount, int trainID)
    {
        ResourceAmount amountLeftToGive = new ResourceAmount { resource = resourceAmount.resource, amount = resourceAmount.amount };
        for (int i = 0; i < connectedStorages.Count; i++)
        {
            connectedStorages[i].storage.RequestGive.TryGetValue(trainID, out List<ResourceAmount> ListToAdd);

            for (int j = 0; j < ListToAdd.Count; j++)
            {
                Debug.Log($"Storage {i} has {ListToAdd[j].amount} of {ListToAdd[j].resource.name} to give.");
                int amountToGiveClampted = Mathf.Min(ListToAdd[j].amount, amountLeftToGive.amount);
                Debug.Log($"Giving {amountToGiveClampted} of {resourceAmount.resource.name} to storage {i}");
                amountLeftToGive.amount -= amountToGiveClampted;

                ResourceAmount amountToGiveStoage = new ResourceAmount { amount = amountToGiveClampted, resource = resourceAmount.resource };

                connectedStorages[i].storage.AddResource(amountToGiveStoage);
                ListToAdd[j].amount -= amountToGiveClampted;

                if (ListToAdd[j].amount == 0) ListToAdd.RemoveAt(j);
                if (amountLeftToGive.amount == 0) break;
            }

            if (ListToAdd.Count == 0) connectedStorages[i].storage.RequestGive.Remove(trainID);
            if (amountLeftToGive.amount == 0) break;
        }
    }

    private List<int> Balance(ResourceAmount resourceAmount)
    {
        Debug.Log($"Balancing {resourceAmount.amount} of {resourceAmount.resource.name} across {connectedStorages.Count} storages.");
        int amountToAdd = resourceAmount.amount;

        List<StorageManager> storages = GetStoragesWithGiveResource(resourceAmount.resource);
        Debug.Log($"Found {storages.Count} storages that can give {resourceAmount.resource.name}.");

        List<int> amountToAddToGhostStorage = new List<int>();
        for (int i = 0; i < connectedStorages.Count; i++)
            amountToAddToGhostStorage.Add(0);

        // Create temporary storages so we never modify the real ones.
        List<TempStorage> tempStorages = new List<TempStorage>();

        int totalAvailable = 0;

        foreach (StorageManager storage in storages)
        {
            int available = storage.ghostStorage.GetAvailableSpace(resourceAmount);

            tempStorages.Add(new TempStorage()
            {
                storage = storage,
                amount = storage.ghostStorage.GetResourceAmount(resourceAmount.resource),
                available = available,
                index = connectedStorages.IndexOf(storage)
            });

            totalAvailable += available;
        }

        if (amountToAdd > totalAvailable)
        {
            Debug.LogError(
                $"Trying to distribute {amountToAdd} {resourceAmount.resource.name}, but only {totalAvailable} fits.");

            amountToAdd = totalAvailable;
        }

        while (amountToAdd > 0)
        {
            // Lowest amount first.
            tempStorages.Sort((a, b) => a.amount.CompareTo(b.amount));

            // Ignore full storages.
            List<TempStorage> active = tempStorages.FindAll(s => s.available > 0);

            if (active.Count == 0)
                break;

            if (active.Count == 1)
            {
                int give = Mathf.Min(amountToAdd, active[0].available);

                amountToAddToGhostStorage[active[0].index] += give;
                active[0].amount += give;
                active[0].available -= give;

                amountToAdd -= give;
                continue;
            }

            int lowestAmount = active[0].amount;

            List<TempStorage> group = active.FindAll(s => s.amount == lowestAmount);

            int nextAmount = int.MaxValue;
            foreach (TempStorage s in active)
            {
                if (s.amount > lowestAmount)
                {
                    nextAmount = s.amount;
                    break;
                }
            }

            if (nextAmount == int.MaxValue)
                nextAmount = lowestAmount + amountToAdd;

            int difference = nextAmount - lowestAmount;
            int needed = difference * group.Count;

            if (amountToAdd >= needed)
            {
                foreach (TempStorage storage in group)
                {
                    int give = Mathf.Min(difference, storage.available);

                    amountToAddToGhostStorage[storage.index] += give;

                    storage.amount += give;
                    storage.available -= give;

                    amountToAdd -= give;
                }
            }
            else
            {
                int addEach = amountToAdd / group.Count;
                int extra = amountToAdd % group.Count;

                foreach (TempStorage storage in group)
                {
                    int give = Mathf.Min(addEach, storage.available);

                    if (extra > 0 && give < storage.available)
                    {
                        give++;
                        extra--;
                    }

                    amountToAddToGhostStorage[storage.index] += give;

                    storage.amount += give;
                    storage.available -= give;

                    amountToAdd -= give;
                }
            }
        }

        return amountToAddToGhostStorage;
    }

    private List<int> BalanceTake(ResourceAmount resourceAmount)
    {
        int amountToTake = resourceAmount.amount;

        List<StorageManager> storages = GetStoragesWithGiveResource(resourceAmount.resource);

        List<int> amountToTakeFromStorage = new List<int>();
        for (int i = 0; i < connectedStorages.Count; i++)
            amountToTakeFromStorage.Add(0);

        List<TempStorage> tempStorages = new List<TempStorage>();

        int totalAvailable = 0;

        foreach (StorageManager storage in storages)
        {
            int amount = storage.storage.GetResourceAmount(resourceAmount.resource);

            tempStorages.Add(new TempStorage()
            {
                storage = storage,
                amount = amount,
                index = connectedStorages.IndexOf(storage)
            });

            totalAvailable += amount;
        }

        if (amountToTake > totalAvailable)
        {
            Debug.LogError(
                $"Trying to take {amountToTake} {resourceAmount.resource.name}, but only {totalAvailable} exists.");

            amountToTake = totalAvailable;
        }

        while (amountToTake > 0)
        {
            // Highest amount first.
            tempStorages.Sort((a, b) => b.amount.CompareTo(a.amount));

            // Ignore empty storages.
            List<TempStorage> active = tempStorages.FindAll(s => s.amount > 0);

            if (active.Count == 0)
                break;

            if (active.Count == 1)
            {
                int take = Mathf.Min(amountToTake, active[0].amount);

                amountToTakeFromStorage[active[0].index] += take;

                active[0].amount -= take;
                amountToTake -= take;

                continue;
            }

            int highestAmount = active[0].amount;

            List<TempStorage> group = active.FindAll(s => s.amount == highestAmount);

            int nextAmount = -1;

            foreach (TempStorage storage in active)
            {
                if (storage.amount < highestAmount)
                {
                    nextAmount = storage.amount;
                    break;
                }
            }

            if (nextAmount == -1)
                nextAmount = highestAmount - amountToTake;

            int difference = highestAmount - nextAmount;
            int needed = difference * group.Count;

            if (amountToTake >= needed)
            {
                foreach (TempStorage storage in group)
                {
                    int take = Mathf.Min(difference, storage.amount);

                    amountToTakeFromStorage[storage.index] += take;

                    storage.amount -= take;
                    amountToTake -= take;
                }
            }
            else
            {
                int takeEach = amountToTake / group.Count;
                int extra = amountToTake % group.Count;

                foreach (TempStorage storage in group)
                {
                    int take = Mathf.Min(takeEach, storage.amount);

                    amountToTakeFromStorage[storage.index] += take;

                    storage.amount -= take;
                    amountToTake -= take;
                }

                // Distribute any remaining one by one.
                foreach (TempStorage storage in group)
                {
                    if (extra == 0)
                        break;

                    if (storage.amount > 0)
                    {
                        amountToTakeFromStorage[storage.index]++;

                        storage.amount--;
                        amountToTake--;
                        extra--;
                    }
                }
            }
        }

        return amountToTakeFromStorage;
    }

    private class TempStorage
    {
        public StorageManager storage;
        public int amount;
        public int available;
        public int index;
    }

    private List<StorageManager> GetStoragesWithGiveResource(ResourceScript resource)
    {
        List<StorageManager> storagesWithResource = new List<StorageManager>();
        foreach (StorageManager storage in connectedStorages)
        {
            if (storage.TryGetComponent<StationProcesser>(out StationProcesser processor))
            {
                foreach (ResourceAmount inputResource in processor.scriptableProcesser.inputResources)
                {
                    if (inputResource.resource == resource)
                    {
                        storagesWithResource.Add(storage);
                        break;
                    }
                }
            }else if (storage.TryGetComponent<City>(out City city))
            {
                foreach (ResourceScript inputResource in city.allowedItemsToSell.Keys)
                {
                    if (inputResource == resource)
                    {
                        storagesWithResource.Add(storage);
                        break;
                    }
                }
            }
        }
        return storagesWithResource;
    }

    private List<StorageManager> GetStoragesWithTakeResource(ResourceScript resource)
    {
        List<StorageManager> storagesWithResource = new List<StorageManager>();
        foreach (StorageManager storage in connectedStorages)
        {
            if (storage.TryGetComponent<StationProcesser>(out StationProcesser processor))
            {
                foreach (ResourceAmount inputResource in processor.scriptableProcesser.outputResources)
                {
                    if (inputResource.resource == resource)
                    {
                        storagesWithResource.Add(storage);
                        break;
                    }
                }
            }
        }
        return storagesWithResource;
    }

    public void RemoveResource(ResourceAmount amountToRemove)
    {
        List<int> amountToAddToGhostStorage =  BalanceTake(amountToRemove);
        for (int i = 0; i < amountToAddToGhostStorage.Count; i++)
        {
            connectedStorages[i].storage.RemoveResource(new ResourceAmount { resource = amountToRemove.resource, amount = amountToAddToGhostStorage[i] });
            connectedStorages[i].ghostStorage.RemoveResource(new ResourceAmount { resource = amountToRemove.resource, amount = amountToAddToGhostStorage[i] });
        }
    }
}