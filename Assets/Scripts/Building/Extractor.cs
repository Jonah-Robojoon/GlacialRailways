using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class Extractor : MonoBehaviour
{

    private List<Vector3Int> orePositions = new List<Vector3Int>();
    private Vector3Int _mineTilePos;
    [SerializeField] private ResourceScript _resource;

    private void Update()
    {
        if (Keyboard.current.aKey.wasPressedThisFrame)
        {
            SetTilePos();
            orePositions = GridManager.instance.ListOfOre(_resource, _mineTilePos);

            foreach (Vector3Int pos in orePositions)
            {
                Debug.Log(GridManager.instance.GetOreData(pos).amount);
            }
        }
    }

    private void SetTilePos()
    {
        _mineTilePos = GridManager.instance.grid.WorldToCell(transform.position);
    }
}
