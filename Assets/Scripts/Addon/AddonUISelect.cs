using System;
using UnityEngine;

public class AddonUISelect : MonoBehaviour
{

    [SerializeField] private Addon addonid;
    
    public event Action<int> onAddonSelected;

    public void AddonSelected()
    {
        onAddonSelected?.Invoke((int)addonid.AddonID);
    }
}
