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
    [SerializeField] private Toggle Toggle;

    [SerializeField] private Sprite inportSprite;
    [SerializeField] private Sprite exportSprite;

    [SerializeField] private Image icon;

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
        SetSprite(Add);

        //if (resource.resource != allowedResources.FirstOrDefault())
        //{`
        //    Debug.Log("UPDATE TYPE"); // alowed changes is still set to false
        //    UpdateType();
        //}
    }

    public void SetAddRemove(bool toggle)
    {
        if (!AllowChanged) return;
        Debug.Log("Toggle: " + toggle);

        ResourceAmount newResource = resourceAmount;
        RouteUIManager.instance.UpdateItem(resourceAmount, newResource, toggle, true);
    }

    public void UpdateAmount(string amount)
    {
        if (!AllowChanged) return;
        resourceAmount.amount = amount == "" ? 0 : int.Parse(amount);

        ResourceAmount newResource = resourceAmount;
        RouteUIManager.instance.UpdateItem(resourceAmount, newResource, Toggle, false);
    }
    
    public void UpdateType()
    {
        if (!AllowChanged) return;
        ResourceAmount newResource = resourceAmount;
        newResource.resource = ResourceManager.Instance.GetResourceByName(Dropdown.options[Dropdown.value].text);
        Debug.Log("Selected resource: " + newResource.resource.name);
        RouteUIManager.instance.UpdateItem(resourceAmount, newResource, Toggle, false);
    }

    public void SetSprite(bool toggle)
    {
        if (toggle)
        {
            icon.sprite = inportSprite;
        }
        else
        {
            icon.sprite = exportSprite;
        }
    }
}
