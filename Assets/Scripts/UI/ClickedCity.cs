using Mono.Cecil;
using System.Collections.Generic;
using System.Xml.Schema;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ClickedCity : MonoBehaviour
{
    [SerializeField] private GameObject cityDisplayPrefab;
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

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            InstantiateStorageDisplay(MousePos);
        }
        else
        {
            if (oldStorageDisplay != null)
            {
                UpdateStorageDisplays();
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
                if (building.GetComponent<StorageManager>() == null || building.GetComponent<City>() == null)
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

                //spawnTrainMakers(building);

                GameObject storageDisplay = Instantiate(cityDisplayPrefab, building.transform.position + Vector3.up * 0.3f, new Quaternion(0f, 0f, 0f, 1f));
                storageDisplay.transform.SetParent(building.transform, true);

                City city = building.GetComponent<City>();

                Transform requestItems = storageDisplay.transform.Find("Canvas/Input/ProgressBars");
                if (requestItems == null)
                {
                    Debug.LogError("ProgressBars transform not found.");
                }
                else
                {
                    foreach (ResourceScript resource in city.requestItems.Keys)
                    {
                        Debug.Log($"Resource: {resource.resourceName}, Amount: {city.requestItems[resource].amountPerMinute}");
                        GameObject itemDisplay = Instantiate(itemDisplayPrefab, requestItems);
                        itemDisplay.transform.SetParent(requestItems, false);
                        itemDisplay.transform.GetChild(2).GetComponent<Image>().sprite = resource.resourceUISprite;
                        Debug.Log("storage has " + city.resourcePoints[resource].amount + " of " + resource.resourceName);
                        itemDisplay.transform.GetChild(1).GetComponent<Slider>().value = city.resourcePoints[resource].amount / (city.requestItems[resource].amountPerMinute * city.amountToSeeStorageMultiplier);
                        itemDisplay.transform.Find("Slider/Input/ProgressBars");

                        inputResources.Add(resource);
                    }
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

    private void UpdateStorageDisplays()
    {
        GameObject building = oldStorageDisplay.transform.parent.gameObject;
        City city = building.GetComponent<City>();

        if (city == null)
        {
            Debug.Log("a");
        }

        for (int i = 0; i < inputResources.Count; i++)
        {
            GameObject itemDisplay = oldStorageDisplay.transform.Find("Canvas/Input/ProgressBars").GetChild(i).gameObject;
            if (itemDisplay == null)
            {
                Debug.Log("c");
            }
            itemDisplay.transform.GetChild(1).GetComponent<Slider>().value = city.resourcePoints[inputResources[i]].amount / (city.requestItems[inputResources[i]].amountPerMinute * city.amountToSeeStorageMultiplier);
        }

        GameObject nextLevelPercentage = oldStorageDisplay.transform.Find("Canvas/Input/UpgradeInput/Percentage").gameObject;
        TextMeshProUGUI percentageText = nextLevelPercentage.GetComponent<TextMeshProUGUI>();
        percentageText.text = city.percentageToNextLevel + "%";
        //updateTrainMarkers();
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
