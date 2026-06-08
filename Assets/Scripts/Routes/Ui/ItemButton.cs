using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemButton : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI InputField;
    [SerializeField] private Dropdown Dropdown;
    [SerializeField] private Toggle Toggle;

    public void UpdateData(ResourceAmount resourceAmount, bool Add)
    {
        InputField.text = resourceAmount.amount.ToString();
        for (var i = 0; i < Dropdown.options.Count; i++)
        {
            if (Dropdown.options[i].text == resourceAmount.resource.name)
            {
                Dropdown.value = i;
            }
        }
        Toggle.isOn = Add;
    }

    public void ButtonPressed()
    {
        //RouteUIManager.instance.currentSelectedStationPos = stationPos;
    }
}
