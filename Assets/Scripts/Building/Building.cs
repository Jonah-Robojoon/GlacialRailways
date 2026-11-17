using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
public class Building : MonoBehaviour
{
    public static Building instance;


    [SerializeField] private GameObject _buildingBlueprint;
    [SerializeField] private GameObject gridObject;

    private List<Vector2> showTiles = new List<Vector2>();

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
    public bool _destroyDone = true;

    private void Start()
    {
        BluePrint = Instantiate(_buildingBlueprint, Vector3.zero, Quaternion.identity);
        BluePrint.SetActive(false);
    }

    private void SpawnStation(GameObject Spawning, Quaternion Rotation, Vector3 Postion, List<Vector2> tilePlacements)
    {
        if (Spawning == null)
        {
            Debug.LogError("Spawning prefab is null!");
            return;
        }
        GameObject spawnedBuilding = Instantiate(Spawning, Postion, Rotation);
        Debug.Log($"Spawning building at position: {Postion} with rotation: {Rotation.eulerAngles.z}");
        //Instantiate(_buildEffect, help, Quaternion.identity);
        spawnedBuilding.GetComponent<Station>().occupiedTiles = tilePlacements;
        if (_buildingPrefab.GetComponent<Station>().stationData.buildingType != BuildingType.Track)
        {
            foreach (Vector2 tile in tilePlacements)
            {
                Buildings[GridManager.instance.grid.WorldToCell(tile)] = spawnedBuilding;

            }
        }

        gridObject.SetActive(false);
    }

    private void DestroyBuilding(GameObject building)
    {
        List<Vector2> occupiedTiles = building.GetComponent<Station>().occupiedTiles;
        foreach (Vector2 tile in occupiedTiles)
        {
            Buildings.Remove(GridManager.instance.grid.WorldToCell(tile));
            GridManager.instance.GetTileData(GridManager.instance.grid.WorldToCell(tile)).occupied = false;
            GridManager.instance.GetTileData(GridManager.instance.grid.WorldToCell(tile)).buildingOccupied = false;
            GridManager.instance.GetTileData(GridManager.instance.grid.WorldToCell(tile)).trackOccupied = false;
        }

        if (building.TryGetComponent<StorageManager>(out StorageManager storageManager))
        {
            foreach (DispersePoint dispersePoint in storageManager.connectedDispersePoints)
            {
                dispersePoint.connectedStorages.Remove(storageManager);
            }
        }

        Destroy(building);
    }
    private void Blueprint(GameObject Prefab, Quaternion Rotation, Vector3 Position)
    {
            BluePrint.GetComponent<SpriteRenderer>().sprite = Prefab.GetComponent<SpriteRenderer>().sprite;
            BluePrint.transform.position = Position;
            BluePrint.transform.rotation = Rotation;
    }
    private void BuildMode(GameObject Placing)
    {
        List<Vector2> occupiedTiles = _buildingPrefab.GetComponent<Station>().stationData.occupiedTiles;
        List<Vector2> updatedTiles = new List<Vector2>();
        Vector2 pivitPoint = _buildingPrefab.GetComponent<Station>().stationData.pivitPoint;
        Vector2 Mouseworldpos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        Vector2 updatedPivitPoint = pivitPoint + Mouseworldpos;

        for (int i = 0; i < occupiedTiles.Count; i++)
        {
            // go to cursor
            Vector2 updatedTile = occupiedTiles[i] + Mouseworldpos - pivitPoint;

            Vector2 rotatedTile = RotatePointAroundPivot(updatedTile, Mouseworldpos, BluePrintRotation.eulerAngles.z);
            updatedTiles.Add(rotatedTile);
        }
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            BluePrintRotation = Quaternion.Euler(0, 0, BluePrintRotation.eulerAngles.z - 90);
        }

        Vector3Int snapTile = GridManager.instance.grid.WorldToCell(updatedTiles.FirstOrDefault());
        Vector3 offset = GridManager.instance.grid.GetCellCenterWorld(snapTile) - new Vector3(updatedTiles.FirstOrDefault().x, updatedTiles.FirstOrDefault().y, 0);

        Vector2 placementPos = Mouseworldpos + new Vector2(offset.x, offset.y);

        Blueprint(Placing, BluePrintRotation, placementPos);

        showTiles = updatedTiles;

        foreach (Vector2 tile in updatedTiles)
        {
            if (GridManager.instance.GetTileData(GridManager.instance.grid.WorldToCell(tile)).occupied || GridManager.instance.GetTileData(GridManager.instance.grid.WorldToCell(tile)).buildingOccupied)
            {
                return; 
            }
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            List<Vector2> finalTilePlacements = new List<Vector2>();
            foreach (Vector2 tile in updatedTiles)
            {
                Debug.Log( "NAME: " + _buildingPrefab.name);
                if (_buildingPrefab.name != "dispersePoint" && _buildingPrefab.GetComponent<Station>().stationData.buildingType != BuildingType.Track)
                {
                    GridManager.instance.GetTileData(GridManager.instance.grid.WorldToCell(tile)).occupied = true;
                    GridManager.instance.GetTileData(GridManager.instance.grid.WorldToCell(tile)).buildingOccupied = true;
                }
                if (_buildingPrefab.GetComponent<Station>().stationData.buildingType == BuildingType.Track)
                {
                    GridManager.instance.GetTileData(GridManager.instance.grid.WorldToCell(tile)).trackOccupied = true;
                }
                if (_buildingPrefab.name == "dispersePoint")
                {
                    GridManager.instance.GetTileData(GridManager.instance.grid.WorldToCell(tile)).buildingOccupied = true;
                }
                finalTilePlacements.Add(GridManager.instance.grid.GetCellCenterWorld(GridManager.instance.grid.WorldToCell(tile)));

                if (_buildingPrefab.name == "dispersePoint")
                {
                    Vector2 tilePos = GridManager.instance.grid.GetCellCenterWorld(GridManager.instance.grid.WorldToCell(tile));
                    if (TrackManager.Instance.TrackDataMap.TryGetValue(tilePos, out TrackData track))
                    {
                        //track.isStation = true;
                        TrackManager.Instance.ChangeTrack(tilePos, track);
                    }
                }
            }
            if (_buildingPrefab.name == "dispersePoint")
            {
                StationData stationData = new StationData
                {
                    angle = transform.rotation.eulerAngles.z,
                    position = transform.position,
                    StationName = _buildingPrefab.name,
                };
                StationManager.Instance.AddStation(placementPos, stationData);
            }

            _buildingDone = true;
            SpawnStation(Placing, BluePrintRotation, placementPos, finalTilePlacements);
        }
    }

    //private TrackData PlaceTrackPiece(Vector2 TilePos, float rotation)
    //{
    //    TrackData trackData = new TrackData
    //    {
    //        position = TilePos,
    //        connections = new List<Vector2>(),
    //        trackObjects = new List<GameObject>(),
    //        rotation = rotation,
    //        isStation = true,
    //    };

    //    float rotationZ = rotation + -90;
    //    float AbsRotationZ = Mathf.Abs(rotationZ);

    //    if (AbsRotationZ == 0 || AbsRotationZ == 180 || AbsRotationZ == 90 || AbsRotationZ == 270 || AbsRotationZ == 360)
    //    {
    //        trackData = TrackCalculator.Instance.GetNewTrackData(TilePos, trackData, TrackCalculator.Type.stationStraight, rotationZ);
    //    }
    //    else
    //    {
    //        trackData = TrackCalculator.Instance.GetNewTrackData(TilePos, trackData, TrackCalculator.Type.stationDiagnal, ((rotationZ + 135) % 360));
    //    }

    //    return trackData;
    //}

    private Vector2 RotatePointAroundPivot(Vector2 point, Vector2 pivot, float angle)
    {
        float rad = angle * Mathf.Deg2Rad;
        float cos = Mathf.Cos(rad);
        float sin = Mathf.Sin(rad);
        Vector2 dir = point - pivot;
        Vector2 rotatedDir = new Vector2(dir.x * cos - dir.y * sin, dir.x * sin + dir.y * cos);
        return rotatedDir + pivot;
    }

    private void DestroyMode()
    {
        Vector2 Mouseworldpos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        if (Mouseworldpos != null)
        {

            Vector3Int Tilepos = GridManager.instance.grid.WorldToCell(Mouseworldpos);
            GameObject building = GetBuilding(Tilepos);
            if (building != null)
            {
                if (Mouse.current.leftButton.isPressed)
                {
                    DestroyBuilding(building);
                }
            }
        }
    }
    public GameObject GetBuilding(Vector3Int pos)
    {
        Buildings.TryGetValue(pos, out GameObject data);
        return data;
    }
    public void BuildModeCaller(GameObject Placing)
    {
        Debug.Log("BuildModeCaller called with Placing: " + Placing.name);
        BluePrint.SetActive(true);
        StopDestroying();
        _buildingPrefab = Placing;
        _buildingDone = false;
        gridObject.SetActive(true);
    }
    public void DestroyModeCaller()
    {
        StopBuilding();
        _destroyDone = false;
        gridObject.SetActive(true);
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
            StopDestroying();
        }
        if (_destroyDone == false)
        {
            DestroyMode();
        }
    }
    public void StopBuilding()
    {
        gridObject.SetActive(false);
        _buildingDone = true;
        BluePrint.SetActive(false);
    }
    public void StopDestroying()
    {
        gridObject.SetActive(false);
        _destroyDone = true;
    }

    private void OnDrawGizmos()
    {
        foreach (Vector2 tile in showTiles)
        {
            Vector3 worldPos = new Vector3(tile.x, tile.y, 0);
            Gizmos.color = Color.green;
            Gizmos.DrawCube(worldPos, new Vector3(0.1f,0.1f, 0));
        }

    }

}
