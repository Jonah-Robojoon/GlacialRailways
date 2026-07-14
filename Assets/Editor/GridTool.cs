using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public class GridTool: EditorWindow
{
    private const float CellSize = 32f;
    private const float CellSpacing = 2f;

    private int gridWidth = 4;
    private int gridHeight = 8;

    private GridPointData currentData;
    private HashSet<Vector2Int> selectedPoints = new();

    private Vector2 scrollPosition;

    [MenuItem("Tools/MultiTileTool")]
    public static void OpenWindow()
    {

        GridTool window = GetWindow<GridTool>("Grid Point Editor");

        window.minSize = new Vector2(400f, 400f);
    }

    private void OnGUI()
    {
        DrawToolbar();

        EditorGUILayout.Space(5f);

        DrawGridInformation();

        EditorGUILayout.Space(5f);

        DrawGrid();

        EditorGUILayout.Space(10f);

        DrawBottomButtons();
    }

    private void DrawToolbar()
    {
        EditorGUILayout.LabelField("SelectedAsset", EditorStyles.boldLabel);

        EditorGUI.BeginChangeCheck();

        GridPointData newData = (GridPointData)EditorGUILayout.ObjectField(
            "Current Data",
            currentData,
            typeof(GridPointData),
            false
        );

        if (EditorGUI.EndChangeCheck())
        {
            currentData = newData;

            if (currentData != null)
            {
                LoadFromAsset();
            }
        }

        using (new EditorGUILayout.HorizontalScope())
        {

            GUI.enabled = currentData != null;

            if (GUILayout.Button("Load Asset"))
            {
                LoadFromAsset();
            }

            GUI.enabled = true;
        }
    }

    private void DrawGridInformation()
    {
        EditorGUILayout.LabelField("Grid Settings", EditorStyles.boldLabel);

        EditorGUILayout.LabelField( $"Height: {gridHeight}");
        EditorGUILayout.LabelField($"Width: {gridWidth}");
    }

    private void DrawGrid()
    {
        EditorGUILayout.LabelField("Grid", EditorStyles.boldLabel);

        float gridPixelWidth =
            gridWidth * (CellSize + CellSpacing);

        float gridPixelHeight =
            gridHeight * (CellSize + CellSpacing);

        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

        Rect gridRect = GUILayoutUtility.GetRect(
            gridPixelWidth,
            gridPixelHeight
        );

        Event currentEvent = Event.current;

        for (int y = 0; y < gridHeight; y++)
        {
            for (int x = 0; x < gridWidth; x++)
            {
                Vector2Int point = new Vector2Int(x, y);

                Rect cellRect = new Rect(
                    gridRect.x + x * (CellSize + CellSpacing),
                    gridRect.y + (gridHeight - 1 - y) *
                    (CellSize + CellSpacing),
                    40f,
                    40f
                );

                DrawCell(cellRect, point);

                if (currentEvent.type == EventType.MouseDown &&
                    currentEvent.button == 0 &&
                    cellRect.Contains(currentEvent.mousePosition))
                {
                    TogglePoint(point);
                    currentEvent.Use();
                }
            }
        }

        EditorGUILayout.EndScrollView();
    }

    private void DrawCell(Rect cellRect, Vector2Int point)
    {
        bool isSelected = selectedPoints.Contains(point);

        Color originalColor = GUI.backgroundColor;

        GUI.backgroundColor = isSelected
            ? new Color(0.3f, 0.8f, 0.4f)
            : new Color(0.35f, 0.35f, 0.35f);

        GUI.Box(
            cellRect,
            $"",
            EditorStyles.miniButton
        );

        GUI.backgroundColor = originalColor;
    }

    private void TogglePoint(Vector2Int point)
    {
        if (!selectedPoints.Add(point))
        {
            selectedPoints.Remove(point);
        }

        Repaint();
    }

    private void DrawBottomButtons()
    {
        using (new EditorGUILayout.HorizontalScope())
        {
            GUI.enabled = currentData != null;

            if (GUILayout.Button("Save", GUILayout.Height(30f)))
            {
                SaveToAsset();
            }

            GUI.enabled = true;

            if (GUILayout.Button("Clear Selection", GUILayout.Height(30f)))
            {
                if (EditorUtility.DisplayDialog(
                    "Clear selected points",
                    "Are you sure you want to clear all selected points?",
                    "Clear",
                    "Cancel"))
                {
                    selectedPoints.Clear();
                    Repaint();
                }
            }
        }

        if (currentData == null)
        {
            EditorGUILayout.HelpBox(
                "Create or select a GridPointData asset before saving.",
                MessageType.Info
            );
        }
    }

    private void SaveToAsset()
    {
        if (currentData == null)
        {
            EditorUtility.DisplayDialog(
                "No asset selected",
                "Create or select a GridPointData asset first.",
                "OK"
            );

            return;
        }

        Undo.RecordObject(currentData, "Save Grid Points");

        currentData.gridWidth = gridWidth;
        currentData.gridHeight = gridHeight;
        currentData.selectedPoints = new List<Vector2Int>(
            selectedPoints
        );

        EditorUtility.SetDirty(currentData);
        AssetDatabase.SaveAssets();

        ShowNotification(
            new GUIContent(
                $"Saved {selectedPoints.Count} points"
            )
        );
    }

    private void LoadFromAsset()
    {
        if (currentData == null)
        {
            return;
        }

        gridWidth = Mathf.Max(1, currentData.gridWidth);
        gridHeight = Mathf.Max(1, currentData.gridHeight);

        selectedPoints = currentData.selectedPoints != null
            ? new HashSet<Vector2Int>(currentData.selectedPoints)
            : new HashSet<Vector2Int>();

        RemovePointsOutsideGrid();
        Repaint();
    }

    private void RemovePointsOutsideGrid()
    {
        selectedPoints.RemoveWhere(point =>
            point.x < 0 ||
            point.y < 0 ||
            point.x >= gridWidth ||
            point.y >= gridHeight
        );
    }


}
