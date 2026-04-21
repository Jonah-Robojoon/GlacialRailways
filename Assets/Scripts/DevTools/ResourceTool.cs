using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine.InputSystem;

public class ResourceTool : MonoBehaviour
{
    [SerializeField] private int _resourceAmount;
    [SerializeField] private int _oreID;
    [SerializeField] private OreDataMap _oreDataMap;    
    private Dictionary <Vector3Int,ResourceLayerData> OreData = new Dictionary<Vector3Int, ResourceLayerData>();

    void Start()
    {
        LoadOreData();
    }
    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            OnClick();
        }
        if (Keyboard.current.sKey.wasPressedThisFrame)
        {
            SaveOreData();
        }
        if (Keyboard.current.bKey.wasPressedThisFrame)
        {
            BakeToAsset(_oreDataMap);
        }
    }
    private void OnClick()
    {
        Vector2 Mouseworld = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector3Int tilePos = GridManager.instance.grid.WorldToCell(Mouseworld);
        if (tilePos != null)
        {
            ResourceLayerData resourceLayerData = new ResourceLayerData
            {
                AmountID = _resourceAmount,
                OreID = _oreID
            };
            OreData[tilePos] = resourceLayerData;
        }
    }
    public void BakeToAsset(OreDataMap asset)
    {
        Debug.Log("Baking Ore Data to Asset...");
        asset.oreDataList.Clear();

        foreach (var kvp in OreData)
        {
            OreSavaData saveData = new OreSavaData
            {
                Vertor3Tilepos = new List<int> { kvp.Key.x, kvp.Key.y, kvp.Key.z },
                AmountID = kvp.Value.AmountID,
                OreID = kvp.Value.OreID
            };

            asset.oreDataList.Add(saveData);
        }

#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(asset);
        UnityEditor.AssetDatabase.SaveAssets();
#endif
    }
    private void SaveOreData()
    {
        List<OreSavaData> OreSavaDataList = new List<OreSavaData>();
        foreach (var kvp in OreData)
        {
            OreSavaData saveData = new OreSavaData
            {
                Vertor3Tilepos = new List<int> { kvp.Key.x, kvp.Key.y, kvp.Key.z },
                AmountID = kvp.Value.AmountID,
                OreID = kvp.Value.OreID
            };
            OreSavaDataList.Add(saveData);
        }
        SaveSystem.Instance.SaveSection("Game", "OreData", OreSavaDataList);
    }
    private void LoadOreData()
    {
        List<OreSavaData> OreSavaDataList = SaveSystem.Instance.LoadSection<List<OreSavaData>>("Game", "OreData");
        if (OreSavaDataList == null)
        {
            Debug.Log("No Ore Data found to load.");
            return;
        }
        foreach (var saveData in OreSavaDataList)
        {
            Vector3Int tilePos = new Vector3Int(saveData.Vertor3Tilepos[0], saveData.Vertor3Tilepos[1], saveData.Vertor3Tilepos[2]);
            ResourceLayerData resourceLayerData = new ResourceLayerData
            {
                AmountID = saveData.AmountID,
                OreID = saveData.OreID
            };
            OreData[tilePos] = resourceLayerData;

        }
    }
     void OnDrawGizmos()
    {
        foreach (var kvp in OreData)
        {
            Vector3 worldPos = GridManager.instance.grid.GetCellCenterWorld(kvp.Key);
            switch (kvp.Value.AmountID)
            {
                case 1:
                    Gizmos.color = Color.red;
                    Gizmos.DrawSphere(worldPos, 0.2f);
                    break;
                case 2:
                    Gizmos.color = Color.yellow;
                    Gizmos.DrawSphere(worldPos, 0.2f);
                    break;
                case 3:
                    Gizmos.color = Color.brown;
                    Gizmos.DrawSphere(worldPos, 0.2f);
                    break;
                default:
                    Gizmos.color = Color.white;
                    Gizmos.DrawSphere(worldPos, 0.2f);
                    break;
            }
        }
    }
}
public class ResourceLayerData
{
    public int AmountID;
    public int OreID;
}
public class  ResourceData
{
    public int AmountOfOre;
    public int OreID;
    public ResourceData(int amountOfOre, int oreID)
    {
        AmountOfOre = amountOfOre;
        OreID = oreID;
    }
}
[System.Serializable]
public class OreSavaData
{
    public List<int> Vertor3Tilepos = new List<int>();
    public int AmountID;
    public int OreID;
}
