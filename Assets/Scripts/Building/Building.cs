using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
public class Building : MonoBehaviour
{
    public static Building instance;


    [SerializeField] private GameObject _buildingBlueprint;



    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }


    [SerializeField] private GameObject _buildingPrefab;

    private GameObject BluePrint;
    private Quaternion BluePrintRotation;


    //[SerializeField]private ParticleSystem _buildEffect;

    public Dictionary<Vector3Int, GameObject> Buildings = new Dictionary<Vector3Int, GameObject>();

    private bool _buildingDone = true;
    private bool _destroyDone = true;

    private void SpawnStation(GameObject Spawning, Quaternion Rotation, Vector3 Postion)
    {
        if (Spawning == null)
        {
            Debug.LogError("Spawning prefab is null!");
            return;
        }
        Vector3 help = new Vector3(Postion.x, Postion.y, 0);
        var l = Instantiate(Spawning, help, Rotation);
        Debug.Log($"Spawning building at position: {help} with rotation: {Rotation.eulerAngles.z}");
        //Instantiate(_buildEffect, help, Quaternion.identity);

        Buildings[GridManager.instance.grid.WorldToCell(help)] = l;
    }
    private void DestroyBuilding(Vector3Int pos)
    {
        if (Buildings.TryGetValue(pos, out GameObject building))
        {
            Destroy(building);
            Buildings.Remove(pos);
            //GridManager.instance.GetTileData(pos).occupied = false;
        }
    }
    private void Blueprint(GameObject Prefab, Quaternion Rotation, Vector3 Position)
    {
        if (BluePrint == null)
        {
            BluePrint = Instantiate(Prefab, Position, Rotation);
        }
        else
        {
            BluePrint.transform.position = Position;
            BluePrint.transform.rotation = Rotation;
        }
    }
    private void BuildMode(GameObject Placing)
    {

        Vector2 Mouseworldpos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector3Int Tilepos = GridManager.instance.grid.WorldToCell(Mouseworldpos);
        Vector3 spawnpos = GridManager.instance.grid.GetCellCenterWorld(Tilepos);
        Quaternion Rotation = BluePrintRotation;

        Sprite blueprintsprite = Placing.GetComponent<SpriteRenderer>().sprite;
        if (blueprintsprite != null)
        {
            _buildingBlueprint.GetComponent<SpriteRenderer>().sprite = blueprintsprite;
        }
        

        Blueprint(_buildingBlueprint, Rotation, spawnpos);
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            BluePrintRotation = Quaternion.Euler(0, 0, BluePrintRotation.eulerAngles.z + 45);
        }
        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            BluePrintRotation = Quaternion.Euler(0, 0, BluePrintRotation.eulerAngles.z - 45);
        }
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (GridManager.instance.GetTileData(Tilepos).occupied == false)
            {
                _buildingDone = true;
                //GridManager.instance.GetTileData(Tilepos).occupied = true;
                Destroy(BluePrint);
                BluePrint = null;
                SpawnStation(Placing, Rotation, spawnpos);
            }
            else
            {
                Debug.Log("Tile is already occupied!");
            }
        }
    }
    //private void DestroyMode()
    //{
    //    Vector2 Mouseworldpos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
    //    Vector3Int Tilepos = GridManager.instance.grid.WorldToCell(Mouseworldpos);

    //    if (Mouse.current.leftButton.wasPressedThisFrame)
    //    {
    //        _destroyDone = true;
    //        DestroyBuilding(Tilepos);
    //    }
    //}
    public GameObject GetBuilding(Vector3Int pos)
    {
        Buildings.TryGetValue(pos, out GameObject data);
        return data;
    }
    public void BuildModeCaller(GameObject Placing)
    {
        _buildingPrefab = Placing;
        _buildingDone = false;
    }
    private void Update()
    {

        if (_buildingDone == false)
        {
            BuildMode(_buildingPrefab);
        }
        if (Keyboard.current.xKey.isPressed)
        {
            StopBuilding();
        }
        //if (Keyboard.current.dKey.isPressed)
        //{
        //    _destroyDone = false;
        //}
        //if (_destroyDone == false)
        //{
        //    //DestroyMode();
        //}
    }
    public void StopBuilding()
    {
        _buildingDone = true;
        Destroy(BluePrint);
        BluePrint = null;
    }

}
