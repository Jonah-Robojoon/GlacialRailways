using UnityEngine;

public class AddBluePrint : MonoBehaviour
{
    public Transform parentTransform;

    public GameObject bluePrintPrefab;

    public void AddBlue()
    {
        GameObject newBluePrint = Instantiate(bluePrintPrefab, parentTransform);
        newBluePrint.transform.localPosition = Vector3.zero;
        newBluePrint.transform.SetSiblingIndex(transform.GetSiblingIndex());
        newBluePrint.GetComponent<BluePrintScript>().SetId(TrainUI.Instance.AddBluePrint());
    }





}
