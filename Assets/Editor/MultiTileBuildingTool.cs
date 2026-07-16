using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

public class MultiTileBuildingTool : EditorWindow
{
    [SerializeField] private VisualTreeAsset visualTree;

    List<ButtonData> Grid = new List<ButtonData>();

    private Action<GridData> onFinished;

    //ui elements

    private Button CreateGrid;

    private IntegerField GridHeight;
    private IntegerField GridLength;

    private VisualElement GridContent;



    [MenuItem("Tools/Building Maker")]
    public static void Open()
    {
        MultiTileBuildingTool window = CreateWindow<MultiTileBuildingTool>();

        window.titleContent = new GUIContent("Grid Maker");
        window.minSize = new Vector2(400, 300);

        window.Show();
    }
    public void CreateGUI()
    {
        VisualElement root = new VisualElement();

        rootVisualElement.Add(root);

        visualTree.CloneTree(root);

        root.style.flexGrow = 1;

        CreateGrid = root.Q<Button>("CreateGrid");
        CreateGrid.RegisterCallback<ClickEvent>(BuildGrid);


        GridHeight = root.Q<IntegerField>("GridHeight");
        GridLength = root.Q<IntegerField>("GridLength");

        GridContent = root.Q<VisualElement>("GridContent");

    }
    private void BuildGrid(ClickEvent a)
    {
        int width = Mathf.Max(1, GridLength.value);
        int height = Mathf.Max(1, GridHeight.value);

        GridContent.Clear();
        Grid.Clear();

        GridContent.style.flexDirection = FlexDirection.Row;
        GridContent.style.flexWrap = Wrap.Wrap;

        const float cellSize = 25f;
        GridContent.style.width = width * (cellSize + 7f);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {

                Button button = new Button();

                button.style.width = cellSize;
                button.style.height = cellSize;

                button.style.backgroundColor = Color.green;

                ButtonData tog = new ButtonData(button, x, y);
                button.clicked += () =>
                {
                    if (tog.IsActive == true)
                    {
                        tog.IsActive = false;
                        button.style.backgroundColor = Color.red;
                    }
                    else
                    {
                        button.style.backgroundColor = Color.green;
                    }
                };
                Grid.Add(tog);
                GridContent.Add(button);
            }
        }
    }










}

[System.Serializable]
public class GridData
{
    float withCord;
    float HeightCord;
}
[System.Serializable]
public class ButtonData
{
    public ButtonData(Button button_, float x, float y)
    {
        button = button_;
        withCord = x;
        HeightCord = y;
    }

    public bool IsActive = true;
    Button button;
    float withCord;
    float HeightCord;
}


