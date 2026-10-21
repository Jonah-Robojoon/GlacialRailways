using UnityEngine;

public class TrainSelect : MonoBehaviour
{
    private Locomotive LocalLocomotive;

    public void Instantiate(Locomotive locomotive)
    {
        LocalLocomotive = locomotive;
    }
    public void SelectTrain()
    {
        RouteUIManager.instance.SelectedLocomotive = LocalLocomotive;
    }
}
