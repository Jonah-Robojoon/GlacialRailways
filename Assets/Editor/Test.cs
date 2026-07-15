using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class Test : EditorWindow
{
    [SerializeField]private VisualTreeAsset visualTreeAsset;

    [MenuItem("Window/Test Window")]
    public static void OpenWindow()
    {
        Test window = GetWindow<Test>("Test Window");
        window.titleContent = new GUIContent("Test");
        window.minSize = new Vector2(300f, 150f);
    }
    public void CreateGUI()
    {
        rootVisualElement.Clear();

        visualTreeAsset.CloneTree(rootVisualElement);
    }


}
