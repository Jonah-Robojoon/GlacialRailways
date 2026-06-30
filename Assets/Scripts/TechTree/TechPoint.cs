using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;


public class TechPoint : MonoBehaviour
{
    public bool IsUnlocked { get; private set; } = false;
    public bool Bought { get; private set; } = false;


    public GameObject boughtSprite;
    public GameObject unlockedSprite;

    [SerializeField] private List<TechPoint> After = new List<TechPoint>();

    public void IsBought()
    {
        Bought = true;
        foreach (var techPoint in After)
        {
            techPoint.IsUnlocked = true;
        }
        // Update the visual representation of the tech point




        // add the benefits of the tech point to the player1









    }
}
