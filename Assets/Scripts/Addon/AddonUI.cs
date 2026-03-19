using System;
using TMPro;
using UnityEngine;

public class AddonUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _addonName;
    public event Action OnUpgradeButtonClicked;
    public void SetAddonName(string name)
    {
        _addonName.text = name;
    }
    public void UpgradeButtonClicked()
    {
        OnUpgradeButtonClicked?.Invoke();
    }
}
