using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class TrainSelect : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI Name;
    [SerializeField] private Image Sprite;


    private Locomotive LocalLocomotive;

    public void Instantiate(Locomotive locomotive)
    {
        LocalLocomotive = locomotive;
        Name.text = locomotive.Name;
    }
    public void SelectTrain()
    {
        RouteUIManager.instance.SelectedLocomotive = LocalLocomotive;
        RouteUIManager.instance.CloseTrainSelect();
    }
}
