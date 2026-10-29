using UnityEngine;

public class TrainAddWindow : MonoBehaviour
{
    [SerializeField] GameObject SelectTrainObject;
    public void OpenWindow()
    {
        SelectTrainObject.SetActive(true);
    }
    public void Select()
    {
        RouteUIManager.instance.ApplyEdits();
        RouteUIManager.instance.AddTrainToRoute();
        CloseWindow();
    }
    public void IgnoreChanges()
    {
        RouteUIManager.instance.IgnoreChanges();
        CloseWindow();
    }
    public void CloseWindow()
    {
        SelectTrainObject.SetActive(false);
    }
}
