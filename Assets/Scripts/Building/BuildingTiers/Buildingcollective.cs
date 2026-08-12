using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Buildingcollective : MonoBehaviour
{

    [SerializeField] private List<ScriptableStationData> BuildingTiers;

    [SerializeField] private GameObject standartBuilding;

    private int SelectedTier;

    //private void BeginBuilding()
    //{
    //    BuildingPrefab selectedtier = BuildingTiers[SelectedTier];
    //    StationProcesser sta = standartBuilding.GetComponent<StationProcesser>();
    //    SpriteRenderer render = standartBuilding.GetComponent<SpriteRenderer>();
    //    render.sprite = selectedtier.uiSprite;
    //    sta._buildingPrefab = selectedtier;
    //}


    //public void Update()
    //{
    //    if (Keyboard.current.eKey.wasPressedThisFrame)
    //    {
    //        SelectedTier++;
    //        if (SelectedTier > BuildingTiers.Count)
    //        {
    //            SelectedTier = 0;
    //        }
    //    }
    //    if (Keyboard.current.qKey.wasPressedThisFrame)
    //    {
    //        SelectedTier--;
    //        if (SelectedTier < 0)
    //        {
    //            SelectedTier = 0;
    //        }
    //    }
    //    if (Mouse.current.leftButton.wasPressedThisFrame)
    //    {
    //        BeginBuilding();
    //    }
    //    if (Keyboard.current.iKey.wasPressedThisFrame)
    //    {
    //        Debug.Log($"amount + {SelectedTier} ");
    //    }

    //}


}
