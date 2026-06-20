using Mono.Cecil;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemButton : MonoBehaviour
{
    [SerializeField] private TMP_InputField InputField;
    [SerializeField] private TMP_Dropdown Dropdown;
    [SerializeField] private Toggle Toggle;

    public bool AllowChanged = false;

    private ResourceAmount resourceAmount;

    public void UpdateData(ResourceAmount resource, bool Add, List<ResourceScript> allowedResources)
    {
        Debug.Log("amount: " + resource.amount);
        resourceAmount = resource;
        InputField.text = resource.amount.ToString();

        Dropdown.options.Clear();
        List<string> options = new List<string>();
        foreach (ResourceScript allowerdResource in allowedResources)
        {
            options.Add(allowerdResource.name);
        }
        Dropdown.AddOptions(options);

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
        if (!AllowChanged) return;
        Debug.Log("Toggle: " + toggle);
        RouteUIManager.instance.UpdateItem(resourceAmount, toggle, true);
    }

    public void UpdateAmount(string amount)
    {
        if (!AllowChanged) return;
        resourceAmount.amount = amount == "" ? 0 : int.Parse(amount);
        RouteUIManager.instance.UpdateItem(resourceAmount, Toggle, false);
    }
    
    public void UpdateType()
    {
        if (!AllowChanged) return;
        resourceAmount.resource = ResourceManager.Instance.GetResourceByName(Dropdown.options[Dropdown.value].text);
        RouteUIManager.instance.UpdateItem(resourceAmount, Toggle, false);
    }
}
