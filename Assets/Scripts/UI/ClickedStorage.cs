using Mono.Cecil;
using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ClickedStorage : MonoBehaviour
{
    [SerializeField] private GameObject storageDisplayPrefab;
    [SerializeField] private GameObject itemDisplayPrefab;

    private GameObject oldStorageDisplay;
    private GameObject currentBuilding;
    private List<ResourceScript> inputResources = new List<ResourceScript>();
    void Update()
    {

        Vector3 MouseScreenPos = Mouse.current.position.ReadValue();
        Vector2 MousePos = Camera.main.ScreenToWorldPoint(MouseScreenPos);

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            InstantiateStorageDisplay(MousePos);
        }
        else
        {
            if (oldStorageDisplay != null)
            {
                UpdateItemDisplays();
            }
        }
    }

    private void InstantiateStorageDisplay(Vector2 MousePos)
    {
        if (MousePos != null)
        {
            Vector3Int Tilepos = GridManager.instance.grid.WorldToCell(MousePos);
            Building.instance.Buildings.TryGetValue(Tilepos, out GameObject building);
            if (building != null)
            {
                if (building.GetComponent<StorageManager>() == null)
                {
                    return;
                }
                currentBuilding = building;
                inputResources.Clear();
                GameObject storageDisplay = Instantiate(storageDisplayPrefab, building.transform.position + Vector3.up * 0.3f, new Quaternion(0f, 0f, 0f, 1f));
                storageDisplay.transform.SetParent(building.transform, true);

                StationProcesser stationProcesser = building.GetComponent<StationProcesser>();

                Transform inputItems = storageDisplay.transform.Find("Canvas/Input/InputItems");
                Transform outputItems = storageDisplay.transform.Find("Canvas/Input/OutputItems");
                if (inputItems != null)
                {
                    Debug.LogError("InputItems transform found.");
                }

                if (stationProcesser.scriptableProcesser.extractor)
                {
                    Destroy(inputItems.gameObject);
                }
                else
                {
                    foreach (ResourceAmount resourceAmount in stationProcesser.scriptableProcesser.inputResources)
                    {
                        Debug.Log($"Resource: {resourceAmount.resource.resourceName}, Amount: {resourceAmount.amount}");
                        GameObject itemDisplay = Instantiate(itemDisplayPrefab, inputItems);
                        itemDisplay.transform.SetParent(inputItems, false);
                        itemDisplay.transform.GetChild(1).GetComponent<Image>().sprite = resourceAmount.resource.resourceUISprite;
                        itemDisplay.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "0";

                        inputResources.Add(resourceAmount.resource);
                    }
                }

                foreach (ResourceAmount resourceAmount in stationProcesser.scriptableProcesser.outputResources)
                {
                    Debug.Log($"Resource: {resourceAmount.resource.resourceName}, Amount: {resourceAmount.amount}");
                    GameObject itemDisplay = Instantiate(itemDisplayPrefab, outputItems);
                    itemDisplay.transform.SetParent(outputItems, false);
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
            }
            else
            {
                Destroy(oldStorageDisplay);
                inputResources.Clear();
            }
        }
    }

    private void UpdateItemDisplays()
    {
        Transform inputItems = oldStorageDisplay.transform.Find("Canvas/Input/InputItems");
        Transform outputItems = oldStorageDisplay.transform.Find("Canvas/Input/OutputItems");

        StationProcesser stationProcesser = currentBuilding.GetComponent<StationProcesser>();

        currentBuilding.GetComponent<StorageManager>().storage.GetAllResources().ForEach(resourceAmount =>
        {
            bool resourceFound = false;
            if (!stationProcesser.scriptableProcesser.extractor)
            {
                for (int i = 0; i < stationProcesser.scriptableProcesser.inputResources.Count; i++)
                {
                    ResourceAmount inputResource = stationProcesser.scriptableProcesser.inputResources[i];
                    Transform inputItem = inputItems.GetChild(i);
                    if (resourceAmount.resource == inputResource.resource)
                    {
                        inputItem.GetChild(0).GetComponent<TextMeshProUGUI>().text = resourceAmount.amount.ToString();
                        resourceFound = true;
                        break;
                    }
                }
                if (!resourceFound)
                {
                    Debug.LogWarning($"Resource {resourceAmount.resource.resourceName} not found in input resources.");
                }
            }

            resourceFound = false;
            for (int i = 0; i < stationProcesser.scriptableProcesser.outputResources.Count; i++)
            {
                ResourceAmount outputResource = stationProcesser.scriptableProcesser.outputResources[i];
                Transform outputItem = outputItems.GetChild(i);
                if (resourceAmount.resource == outputResource.resource)
                {
                    outputItem.GetChild(0).GetComponent<TextMeshProUGUI>().text = resourceAmount.amount.ToString();
                    resourceFound = true;
                    break;
                }
            }
            if (!resourceFound)
            {
                Debug.LogWarning($"Resource {resourceAmount.resource.resourceName} not found in output resources.");
            }
        });
    }
}
