using NUnit.Framework;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

public class StorageManager : MonoBehaviour
{
    public Storage storage;
    public Storage ghostStorage;

    public List<DispersePoint> connectedDispersePoints = new List<DispersePoint>();

    [SerializeField] private GameObject storageDisplayPrefab;
    private GameObject storageDisplayInstance;

    private TextMeshPro ghostStorageDisplay;
    private TextMeshPro storageDisplay;

    private void Start()
    {
        //storageDisplayInstance = Instantiate(storageDisplayPrefab, transform);
        //ghostStorageDisplay = storageDisplayInstance.transform.Find("GhostStorage").GetComponent<TextMeshPro>();
        //storageDisplay = storageDisplayInstance.transform.Find("Storage").GetComponent<TextMeshPro>();
        MakeStorage();
        ConnectDispersePoints();
    }

    private void Update()
    {
        //UpdateStorageDisplay();
    }

    private void MakeStorage()
    {
        storage.AddWagons(1, 0, 1000);
        ghostStorage.AddWagons(1, 0, 1000);
    }
    private void ConnectDispersePoints()
    {
        List<Vector2> occupiedTiles = GetComponent<Station>().occupiedTiles;
        foreach (Vector2 tile in occupiedTiles)
        {
            Vector3Int tilePos = GridManager.instance.grid.WorldToCell(new Vector3(tile.x, tile.y, 0));
            List<Vector3Int> neigbors = GridManager.instance.GetNeighbors(tilePos);
            for (int i = 0; i < neigbors.Count; i++)
            {
                if (Building.instance.Buildings.TryGetValue(neigbors[i], out GameObject neigborObject))
                {
                    if (neigborObject == null) continue;
                    if (neigborObject == this.gameObject) continue;
                    if (neigborObject.TryGetComponent<DispersePoint>(out DispersePoint displeresePointScript))
                    {
                        displeresePointScript.UpdateScript();
                    }
                }
            }
        }
    }

    void UpdateStorageDisplay()
    {
        if (ghostStorage != null)
        {
            List<ResourceAmount> ghostResources = ghostStorage.GetAllResources();

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Ghost Storage:");

            foreach (ResourceAmount resourceAmount in ghostResources)
            {
                sb.AppendLine($"{resourceAmount.resource.name}: {resourceAmount.amount}");
            }

            ghostStorageDisplay.text = sb.ToString();
        }
        else
        {
            ghostStorageDisplay.text = "Ghost Storage: N/A";
            Debug.LogWarning("Ghost storage is not assigned.");
        }
        if (storage != null)
        {
            List<ResourceAmount> Resources = storage.GetAllResources();

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Storage:");

            foreach (ResourceAmount resourceAmount in Resources)
            {
                sb.AppendLine($"{resourceAmount.resource.name}: {resourceAmount.amount}");
            }

            storageDisplay.text = sb.ToString();
        }
        else
        {
            storageDisplay.text = "Storage: N/A";
            Debug.LogWarning("Storage is not assigned.");
        }
    }
}
