using UnityEngine;

public class SaveWindow : MonoBehaviour
{
    [SerializeField] GameObject SaveWindowObject;

    private int id;

    public void OpenWindow(int windowId)
    {
        id = windowId;
        SaveWindowObject.SetActive(true);
    }
    public void Save()
    {
        TrainUI.Instance.SaveBluePrint();
        TrainUI.Instance.SelectBlueprint(id);

        CloseWindow();
    }

    public void IgnoreChanges()
    {
        TrainUI.Instance.IgonoreChanges();
        TrainUI.Instance.SelectBlueprint(id);
        CloseWindow();
    }


    public void CloseWindow()
    {
        id = -1;
        SaveWindowObject.SetActive(false);
    }

}
