using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ClickedTrain : MonoBehaviour
{
    [SerializeField] private GameObject storageDisplayPrefab;
    [SerializeField] private GameObject itemDisplayPrefab;

    [SerializeField] private float selectionRadius = 1.0f;

    private List<ResourceScript> inputResources = new List<ResourceScript>();
    private GameObject oldStorageDisplay;
    private GameObject currentTrainObject;
    private int currentTrainID;

    void Update()
    {

        Vector3 MouseScreenPos = Mouse.current.position.ReadValue();
        Vector2 MousePos = Camera.main.ScreenToWorldPoint(MouseScreenPos);

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (TryToSelectClosestTrain(MousePos, out int trainID))
            {
                InstantiateStorageDisplay(trainID);
            }
            else
            {
                Destroy(oldStorageDisplay);
                currentTrainObject = null;
                inputResources.Clear();
            }
        }
        else
        {
            if (oldStorageDisplay != null)
            {
                UpdateItemDisplays();
            }
        }
    }

    private bool TryToSelectClosestTrain(Vector2 MousePos, out int finalTrainID)
    {
        float closestTrainDistance = 0;
        int closestTrainID = 0;
        bool foundTrainInRadius = false;

        foreach (TrainData train in TrainManager.instance.trainDataMap.Values)
        {
            float distance = Vector2.Distance(train.currentPosition, MousePos);
            if ((distance < closestTrainDistance) || (distance < selectionRadius))
            {
                closestTrainDistance = distance;
                closestTrainID = train.ID;
                foundTrainInRadius = true;
            }
        }

        if (foundTrainInRadius)
        {
            finalTrainID = closestTrainID;
            return true;
        }
        else
        {
            finalTrainID = 0;
            return false;
        }
    }

    private void InstantiateStorageDisplay(int trainID)
    {
        inputResources.Clear();

        TrainData currentTrain = TrainManager.instance.trainDataMap[trainID];
        GameObject trainObject = TrainManager.instance.trainObjects[trainID];

        GameObject storageDisplay = Instantiate(storageDisplayPrefab, currentTrain.currentPosition + Vector2.up * 0.3f, new Quaternion(0f, 0f, 0f, 1f));

        Transform storageContainer = storageDisplay.transform.Find("Canvas/Input/StorageContainer");

        foreach (ResourceAmount resourceAmount in trainObject.GetComponentInChildren<Storage>().GetAllResources())
        {
            Debug.Log($"Resource: {resourceAmount.resource.resourceName}, Amount: {resourceAmount.amount}");
            GameObject itemDisplay = Instantiate(itemDisplayPrefab, storageContainer);
            itemDisplay.transform.SetParent(storageContainer, false);
            itemDisplay.transform.GetChild(1).GetComponent<Image>().sprite = resourceAmount.resource.resourceUISprite;
            itemDisplay.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "0";

            inputResources.Add(resourceAmount.resource);
        }

        RectTransform childRects = storageDisplay.GetComponentInChildren<RectTransform>();
        foreach (RectTransform child in childRects)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(child);
        }


        Destroy(oldStorageDisplay);
        oldStorageDisplay = storageDisplay;
        currentTrainID = trainID;
        currentTrainObject = trainObject;
    }

    private void UpdateItemDisplays()
    {
        Storage currentStorage = currentTrainObject.GetComponentInChildren<Storage>();
        Transform storageContainer = oldStorageDisplay.transform.Find("Canvas/Input/StorageContainer");
        Vector2 currentTrainPosition = TrainManager.instance.trainDataMap[currentTrainID].currentPosition;

        List<int> inputResourcesIndexNotNotFound = new List<int>();
        for (int i = 0; i < inputResources.Count; i++)
        {
            inputResourcesIndexNotNotFound.Add(i);
        }

        oldStorageDisplay.transform.position = currentTrainPosition + Vector2.up * 0.3f;

        //for (int i = 0; i < inputResources.Count; i++)
        //{
        //    ResourceScript resource = inputResources[i];
        //    int amount = currentStorage.GetResourceAmount(resource);
        //    Transform itemDisplay = storageContainer.GetChild(i);
        //    itemDisplay.GetChild(0).GetComponent<TextMeshProUGUI>().text = amount.ToString();
        //}

        foreach (ResourceAmount resourceAmount in currentStorage.GetAllResources())
        {
            bool resourceFound = false;
            for (int i = 0; i < inputResources.Count; i++)
            {
                ResourceScript resource = inputResources[i];

                if (resource == resourceAmount.resource)
                {
                    resourceFound = true;
                    inputResourcesIndexNotNotFound.Remove(i);
                    Transform itemDisplay = storageContainer.GetChild(i);
                    itemDisplay.GetChild(0).GetComponent<TextMeshProUGUI>().text = resourceAmount.amount.ToString();
                }
            }

            if (!resourceFound)
            {
                GameObject itemDisplay = Instantiate(itemDisplayPrefab, storageContainer);
                itemDisplay.transform.SetParent(storageContainer, false);
                itemDisplay.transform.GetChild(1).GetComponent<Image>().sprite = resourceAmount.resource.resourceUISprite;
                itemDisplay.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = resourceAmount.amount.ToString();

                RectTransform childRects = oldStorageDisplay.GetComponentInChildren<RectTransform>();
                foreach (RectTransform child in childRects)
                {
                    LayoutRebuilder.ForceRebuildLayoutImmediate(child);
                }

                inputResources.Add(resourceAmount.resource);
            }
        }

        for (int i = 0; i < inputResourcesIndexNotNotFound.Count; i++)
        {
            Destroy(storageContainer.GetChild(inputResourcesIndexNotNotFound[i]).gameObject);
            inputResources.RemoveAt(inputResourcesIndexNotNotFound[i]);

            RectTransform childRects = oldStorageDisplay.GetComponentInChildren<RectTransform>();
            foreach (RectTransform child in childRects)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(child);
            }
        }
    }
}
