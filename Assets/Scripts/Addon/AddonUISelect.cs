using System;
using UnityEngine;

public class AddonUISelect : MonoBehaviour
{

    private int addonID;
    private Vector2 Spawnpos;

    public event Action<int> onAddonSelected;

    public void AddonSelected()
    {

      onAddonSelected?.Invoke(addonID);

    }
    public void AddonSpawn(int ID)
    {
        addonID = ID;
    }
}
