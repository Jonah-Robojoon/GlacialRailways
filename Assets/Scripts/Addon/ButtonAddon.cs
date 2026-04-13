using System;
using UnityEngine;

public class ButtonAddon : MonoBehaviour
{

    public event Action AddonButtonClicked;

    public void AddonSelected()
    {

        AddonButtonClicked?.Invoke();

    }

}
