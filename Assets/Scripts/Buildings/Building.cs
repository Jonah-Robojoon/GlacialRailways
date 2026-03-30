using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Building : MonoBehaviour
{
    [SerializeField]private GameObject _buildingPrefab;
    public void SpawnStation(GameObject Spawning)
    {
        Vector2 Mouseworldpos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector3Int Tilepos = GridManager.instance.grid.WorldToCell(Mouseworldpos);
        Vector3 spawnpos = GridManager.instance.grid.GetCellCenterWorld(Tilepos);

        Instantiate(Spawning, spawnpos, Quaternion.identity);
    }
    private void Update()
    {
    }


}
