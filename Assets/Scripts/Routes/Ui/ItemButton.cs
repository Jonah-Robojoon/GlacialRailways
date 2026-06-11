using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemButton : MonoBehaviour
{
    [SerializeField] private TMP_InputField InputField;
    [SerializeField] private TMP_Dropdown Dropdown;
    [SerializeField] private Toggle Toggle;

    private ResourceAmount resourceAmount;

    public void UpdateData(ResourceAmount resource, bool Add)
    {
        resourceAmount = resource;
        InputField.text = resource.amount.ToString();
        for (var i = 0; i < Dropdown.options.Count; i++)
        {
            if (Dropdown.options[i].text == resource.resource.name)
            {
                Dropdown.value = i;
            }
        }
        Toggle.isOn = Add;
    }

    public void SetAddRemove(bool toggle)
    {
        Debug.Log("Toggle: " + toggle);
        RouteUIManager.instance.UpdateItem(resourceAmount, toggle);
    }
}
