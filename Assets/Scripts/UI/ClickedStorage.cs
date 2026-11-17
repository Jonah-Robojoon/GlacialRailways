
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public class ClickedStorage : MonoBehaviour
{
    public bool active;
    [SerializeField] private GameObject storageDisplayPrefab;
    [SerializeField] private GameObject itemDisplayPrefab;

    [SerializeField] private GameObject trainMakerPrefab;

    private Dictionary<int, GameObject> trainMakers = new Dictionary<int, GameObject>();

    private GameObject oldStorageDisplay;
    private GameObject currentBuilding;
    private List<ResourceScript> inputResources = new List<ResourceScript>();
    void Update()
    {

        Vector3 MouseScreenPos = Mouse.current.position.ReadValue();
        Vector2 MousePos = Camera.main.ScreenToWorldPoint(MouseScreenPos);

        if (Mouse.current.leftButton.wasPressedThisFrame && active)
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

        active = !IsMouseOverUI();
    }

    private bool IsMouseOverUI()
    {
        // 1. Controleer of de EventSystem aanwezig is
        if (EventSystem.current == null) return false;

        // 2. Haal de nieuwe Input Module op
        InputSystemUIInputModule uiModule = EventSystem.current.currentInputModule as InputSystemUIInputModule;
        if (uiModule == null) return false;

        // 3. Vraag de module of de laatste raycast van de muis geldig was (oftewel: heeft het UI geraakt?)
        // Pointer.current pakt automatisch de actieve muis of touch
        if (Pointer.current != null)
        {
            return uiModule.GetLastRaycastResult(Pointer.current.deviceId).isValid;
        }

        return false;
    }

    private void InstantiateStorageDisplay(Vector2 MousePos)
    {
        if (MousePos != null)
        {
            Vector3Int Tilepos = GridManager.instance.grid.WorldToCell(MousePos);
            Building.instance.Buildings.TryGetValue(Tilepos, out GameObject building);
            if (building != null)
            {
                if (building.GetComponent<StorageManager>() == null || building.GetComponent<City>() != null)
                {
                    return;
                }

                currentBuilding = building;
                inputResources.Clear();
                foreach (GameObject trainMaker in trainMakers.Values)
                {
                    Destroy(trainMaker);
                }
                trainMakers.Clear();

                spawnTrainMakers(building);

                GameObject storageDisplay = Instantiate(storageDisplayPrefab, building.transform.position + Vector3.up * 0.3f, new Quaternion(0f, 0f, 0f, 1f));
                storageDisplay.transform.SetParent(building.transform, true);

                storageDisplay.GetComponentInChildren<Canvas>().worldCamera = Camera.main;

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

                foreach (GameObject trainMaker in trainMakers.Values)
                {
                    Destroy(trainMaker);
                }
                trainMakers.Clear();
            }
        }
    }

    private void UpdateItemDisplays()
    {
        Transform inputItems = oldStorageDisplay.transform.Find("Canvas/Input/InputItems");
        Transform outputItems = oldStorageDisplay.transform.Find("Canvas/Input/OutputItems");

        StationProcesser stationProcesser = currentBuilding.GetComponent<StationProcesser>();

        Transform progressBar = oldStorageDisplay.transform.Find("Canvas/Input/ProgressBar/Slider");
        progressBar.GetComponent<Slider>().value = stationProcesser.timeSinceLastMine / stationProcesser.scriptableProcesser.baseProductionTime;

        currentBuilding.GetComponent<StorageManager>().storage.GetAllResources().ForEach(resourceAmount =>
        {
            if (!stationProcesser.scriptableProcesser.extractor)
            {
                for (int i = 0; i < stationProcesser.scriptableProcesser.inputResources.Count; i++)
                {
                    ResourceAmount inputResource = stationProcesser.scriptableProcesser.inputResources[i];
                    Transform inputItem = inputItems.GetChild(i);
                    if (resourceAmount.resource == inputResource.resource)
                    {
                        inputItem.GetChild(0).GetComponent<TextMeshProUGUI>().text = resourceAmount.amount.ToString();
                        break;
                    }
                }
            }

            for (int i = 0; i < stationProcesser.scriptableProcesser.outputResources.Count; i++)
            {
                ResourceAmount outputResource = stationProcesser.scriptableProcesser.outputResources[i];
                Transform outputItem = outputItems.GetChild(i);
                if (resourceAmount.resource == outputResource.resource)
                {
                    outputItem.GetChild(0).GetComponent<TextMeshProUGUI>().text = resourceAmount.amount.ToString();
                    break;
                }
            }
        });

        updateTrainMarkers();
    }

    private void updateTrainMarkers()
    {

        if (currentBuilding.GetComponent<StorageManager>().storage.RequestGive != null)
        {
            foreach (int trainID in currentBuilding.GetComponent<StorageManager>().storage.RequestGive.Keys)
            {
                TrainManager.instance.trainDataMap.TryGetValue(trainID, out TrainData trainData);
                if (!trainMakers.ContainsKey(trainID))
                {
                    GameObject trainMaker = Instantiate(trainMakerPrefab, trainData.currentPosition + Vector2.up * 0.5f, Quaternion.identity);
                    trainMakers.Add(trainID, trainMaker);
                }
                else
                {
                    GameObject trainMaker = trainMakers[trainID];
                    trainMaker.transform.position = trainData.currentPosition + Vector2.up * 0.5f;

                }
            }
        }

        if (trainMakers.Count > 0)
        {
            List<int> keysToRemove = new List<int>();

            foreach (int markerKey in trainMakers.Keys)
            {
                if (!currentBuilding.GetComponent<StorageManager>().storage.RequestGive.ContainsKey(markerKey))
                {
                    keysToRemove.Add(markerKey);
                }
            }

            foreach (int key in keysToRemove)
            {
                Destroy(trainMakers[key]);
                trainMakers.Remove(key);
            }
        }
    }

    private void spawnTrainMakers(GameObject building)
    {
        StorageManager storageManager = building.GetComponent<StorageManager>();

        if (storageManager.storage.RequestGive != null)
        {
            foreach (int trainID in storageManager.storage.RequestGive.Keys)
            {
                TrainManager.instance.trainDataMap.TryGetValue(trainID, out TrainData trainData);
                if (!trainMakers.ContainsKey(trainID))
                {
                    GameObject trainMaker = Instantiate(trainMakerPrefab, trainData.currentPosition + Vector2.up * 0.5f, Quaternion.identity);
                    trainMakers.Add(trainID, trainMaker);
                }
            }
        }

        if (trainMakers.Count > 0)
        {
            foreach (int markerKey in trainMakers.Keys)
            {
                if (!storageManager.storage.RequestGive.ContainsKey(markerKey))
                {
                    Destroy(trainMakers[markerKey]);
                    trainMakers.Remove(markerKey);
                }
            }
        }
    }
}
