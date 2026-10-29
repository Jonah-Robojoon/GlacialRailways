using UnityEngine;

public class SelectRouteWindow : MonoBehaviour
{
    [SerializeField] GameObject SelectRouteWindowObject;
    private int id;
    public void OpenWindow(int windowId)
    {
        id = windowId;
        SelectRouteWindowObject.SetActive(true);
    }
    public void Select()
    {
        RouteUIManager.instance.ApplyEdits();
        RouteUIManager.instance.SlelectRoute(id);
        CloseWindow();
    }
    public void IgnoreChanges()
    {
        RouteUIManager.instance.IgnoreChanges();
        RouteUIManager.instance.SlelectRoute(id);
        CloseWindow();
    }
    public void CloseWindow()
    {
        id = -1;
        SelectRouteWindowObject.SetActive(false);
    }
}
