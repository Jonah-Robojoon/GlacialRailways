using Unity.VisualScripting;
using UnityEngine;

public class BluePrintScript : MonoBehaviour
{
    int id;

    public void SetId(int newId)
    {
        id = newId;
    }
    public void DeleteBlueprint()
    {
        TrainUI.Instance.RemoveBlueprint(id);
        Destroy(gameObject);
    }
    public void SelectBlueprint()
    {
        TrainUI.Instance.SelectBlueprint(id);
    }


}
