using System.Collections.Generic;
using TreeEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class Resourcemapmaker : MonoBehaviour
{
    public bool IsActive = false;

    [SerializeField]private ResourceBakingAsset ResourceBakingAsset;
    [SerializeField]private ResourceScript SelectedResource;

    public Dictionary<Vector3Int, Resourcemapdata> resourceMap = new Dictionary<Vector3Int, Resourcemapdata>();

    public static Resourcemapmaker Instance { get; private set; }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Start()
    {
        LoadOreData();
    }
   
    void Update()
    {
        Debug.Log(resourceMap.Count);
        if (IsActive == true)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                OnClickIncrease();
            }
            if (Mouse.current.rightButton.wasPressedThisFrame)
            {
                OnClicklower();
            }
            if (Keyboard.current.sKey.wasPressedThisFrame)
            {
                SaveOreData();
            }
            if (Keyboard.current.bKey.wasPressedThisFrame)
            {
                BakeToAsset(ResourceBakingAsset);
            }
            if (Keyboard.current.lKey.wasPressedThisFrame)
            {
                resourceMap.Clear();
            }
        }
    }
    private void OnClickIncrease()
    {
        Vector2 Mouseworld = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector3Int tilePos = GridManager.instance.grid.WorldToCell(Mouseworld);
        if (tilePos != null)
        {

           if (resourceMap.ContainsKey(tilePos))
            {
                Resourcemapdata SelectedData = resourceMap[tilePos];
                if (SelectedData != null)
                {
                    SelectedData.Spawnrate++;
                    if (SelectedData.Spawnrate > 3)
                    {
                        SelectedData.Spawnrate = 3;
                    }
                    resourceMap[tilePos] = SelectedData;
                    Debug.Log($"Tile Position: {tilePos}, Resource Amount: {SelectedData.resource}, Ore ID: {SelectedData.Spawnrate}");
                }
            }
            else
            {
                int Basicspawnrate = 1;

                Resourcemapdata resourcemapdata = new Resourcemapdata
                {
                    resource = SelectedResource,
                    Spawnrate = Basicspawnrate
                };
                resourceMap[tilePos] = resourcemapdata;
                Debug.Log($"Tile Position: {tilePos}, Resource Amount: {SelectedResource}, Ore ID: {Basicspawnrate}");
            }

        }
    }

    public void BakeToAsset(ResourceBakingAsset asset)
    {
        Debug.Log("Baking Ore Data to Asset...");
        asset.ResourceBakingMap.Clear();

        foreach (var kvp in resourceMap)
        {
            Debug.Log($"Tile Position: {kvp.Key}, Resource: {kvp.Value.resource.name}, Spawnrate: {kvp.Value.Spawnrate}");
            ResourcemapsaveData saveData = new ResourcemapsaveData
            {
                Vertor3Tilepos = new List<int> { kvp.Key.x, kvp.Key.y, kvp.Key.z },
                ResourceID = kvp.Value.resource.name,
                Spawnrate = kvp.Value.Spawnrate
            };

            asset.ResourceBakingMap.Add(saveData);
        }


#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(asset);
        UnityEditor.AssetDatabase.SaveAssets();

#endif
    }

    private void OnClicklower()
    {
        Vector2 Mouseworld = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector3Int tilePos = GridManager.instance.grid.WorldToCell(Mouseworld);
        if (tilePos != null)
        {
            if (resourceMap.ContainsKey(tilePos))
            {
                Resourcemapdata SelectedData = resourceMap[tilePos];
                if (SelectedData != null)
                {
                    SelectedData.Spawnrate--;
                    if (SelectedData.Spawnrate <= 0)
                    {
                        resourceMap.Remove(tilePos);
                        Debug.Log($"Tile Position: {tilePos} removed from resource map.");
                    }
                    else
                    {
                        resourceMap[tilePos] = SelectedData;
                        Debug.Log($"Tile Position: {tilePos}, id: {SelectedData.resource}, Resource Amount: {SelectedData.Spawnrate}");
                    }
                }
            }
            else
            {
                int Basicspawnrate = 0;

                Resourcemapdata resourcemapdata = new Resourcemapdata
                {
                    resource = SelectedResource,
                    Spawnrate = Basicspawnrate
                };
                resourceMap[tilePos] = resourcemapdata;
                Debug.Log($"Tile Position: {tilePos}, Resource Amount: {SelectedResource}, Ore ID: {Basicspawnrate}");
            }
        }
    }
    private void SaveOreData()
    {
        List<ResourcemapsaveData> OreSavaDataList = new List<ResourcemapsaveData>();
        foreach (var kvp in resourceMap)
        {

            ResourcemapsaveData saveData = new ResourcemapsaveData
            {
                Vertor3Tilepos = new List<int> { kvp.Key.x, kvp.Key.y, kvp.Key.z },
                ResourceID = kvp.Value.resource.name,
                Spawnrate = kvp.Value.Spawnrate
            };
            OreSavaDataList.Add(saveData);
        }
        SaveSystem.Instance.SaveSection("Game", "OreData", OreSavaDataList);
    }
    private void LoadOreData()
    {
        List<ResourcemapsaveData> OreSavaDataList = SaveSystem.Instance.LoadSection<List<ResourcemapsaveData>>("Game", "OreData");
        if (OreSavaDataList == null)
        {
            Debug.Log("No Ore Data found to load.");
            return;
        }
        foreach (var saveData in OreSavaDataList)
        {
            Vector3Int tilePos = new Vector3Int(saveData.Vertor3Tilepos[0], saveData.Vertor3Tilepos[1], saveData.Vertor3Tilepos[2]);
            Resourcemapdata resourceLayerData = new Resourcemapdata
            {
                Spawnrate = saveData.Spawnrate,
                resource = ResourceManager.Instance.GetResourceByName(saveData.ResourceID)
            };
            Resourcemapmaker.Instance.resourceMap[tilePos] = resourceLayerData;

        }
    }

    private void OnDrawGizmos()
    {
        foreach (var kvp in resourceMap)
        {
            Vector3 worldPos = GridManager.instance.grid.GetCellCenterWorld(kvp.Key);
            switch(kvp.Value.Spawnrate)
            {
                case 1:
                    Gizmos.color = Color.green;
                    break;
                case 2:
                    Gizmos.color = Color.yellow;
                    break;
                case 3:
                    Gizmos.color = Color.red;
                    break;

                default:
                    Gizmos.color = Color.white;
                    break;
            }
            Gizmos.DrawSphere(worldPos, 0.2f);
        }
    }


}


[System.Serializable]
public class Resourcemapdata{
    public ResourceScript resource;
    public int Spawnrate;
}

[System.Serializable]
public class ResourcemapsaveData
{
    public List<int> Vertor3Tilepos = new List<int>();
    public string ResourceID;
    public int Spawnrate;
}
