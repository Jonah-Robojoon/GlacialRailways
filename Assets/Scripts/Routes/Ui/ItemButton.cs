using Mono.Cecil;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ItemButton : MonoBehaviour
{
    [SerializeField] private TMP_InputField InputField;
    [SerializeField] private TMP_Dropdown Dropdown;

    [SerializeField] private Image icon;

    public bool AllowChanged = false;
    public bool Import;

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

        //if (resource.resource != allowedResources.FirstOrDefault())
        //{`
        //    Debug.Log("UPDATE TYPE"); // alowed changes is still set to false
        //    UpdateType();
        //}
    }

    public void UpdateAmount(string amount)
    {
        if (!AllowChanged) return;

        ResourceAmount newResource = new ResourceAmount() { amount = resourceAmount.amount, resource = resourceAmount.resource };
        newResource.amount = amount == "" ? 0 : int.Parse(amount);

        RouteUIManager.instance.UpdateItem(resourceAmount, newResource, Import, false);
    }

    public void UpdateType()
    {
        if (!AllowChanged) return;
        ResourceAmount newResource = new ResourceAmount() { amount = resourceAmount.amount, resource = resourceAmount.resource };
        newResource.resource = ResourceManager.Instance.GetResourceByName(Dropdown.options[Dropdown.value].text);
        Debug.Log("Selected resource: " + newResource.resource.name);
        RouteUIManager.instance.UpdateItem(resourceAmount, newResource, Import, false);
    }
}
