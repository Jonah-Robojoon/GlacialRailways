using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting.YamlDotNet.Core.Tokens;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

public class BuildingMakerWindow : EditorWindow
{

    [SerializeField] private VisualTreeAsset visualTree;

    private TextField Name;
    private IntegerField Cost;
    private ObjectField BuildingSprite;
    private ObjectField UISprite;

    private Button CreateGrid;
    private Button CreateBuiding;


    private List<Vector2> GridList = new List<Vector2>();
    private Vector2 PivotPoint;
    private Label gridInfo;

    [MenuItem("Tools/Building Maker")]
    public static void Open()
    {
        GetWindow<BuildingMakerWindow>("Building Maker");
    }

    public void CreateGUI()
    {
        VisualElement root = new VisualElement();

        rootVisualElement.Add(root);

        visualTree.CloneTree(root);

        root.style.flexGrow = 1;

        Name = root.Q<TextField>("Name");
        Cost = root.Q<IntegerField>("Cost");

        BuildingSprite = root.Q<ObjectField>("BuildingSprite");
        BuildingSprite.objectType = typeof(Sprite);
        BuildingSprite.allowSceneObjects = false;

        UISprite = root.Q<ObjectField>("UISprite");
        UISprite.objectType = typeof(Sprite);
        UISprite.allowSceneObjects = false;

        CreateGrid = root.Q<Button>("CreateGrid");
        CreateGrid.RegisterCallback<ClickEvent>(OpenGridMaker);

        CreateBuiding = root.Q<Button>("CreateBuilding");
        CreateBuiding.RegisterCallback<ClickEvent>(CreateBuilding);

    }

    private void OpenGridMaker(ClickEvent l)
    {
        MultiTileBuildingTool.Open(OnGridCreated, OnPivotCreated);
    }

    private void OnGridCreated(List<Vector2> returnedGrid)
    {
        GridList = returnedGrid;
    }

    private void OnPivotCreated(Vector2 pivot)
    {
        PivotPoint = pivot;
    }
    private void CreateBuilding(ClickEvent l)
    {
        Sprite UISprite1 = UISprite.value as Sprite;

        Sprite BuildingSprite1 = BuildingSprite.value as Sprite;


        ScriptableStationData asset = ScriptableObject.CreateInstance<ScriptableStationData>();

        asset.BuildingCost = Cost.value;
        asset.uiSprite = UISprite1;
        asset.buildingSprite = BuildingSprite1;

        asset.pivitPoint = PivotPoint;
        asset.occupiedTiles = GridList;


        string path = AssetDatabase.GenerateUniqueAssetPath($"Assets/Scripts/Building/BuildingPresets/Data/{Name.value}.asset");

        AssetDatabase.CreateAsset(asset, path);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Close();
    }




}
