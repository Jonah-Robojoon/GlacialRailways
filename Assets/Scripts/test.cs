using UnityEngine;
using UnityEngine.Tilemaps;

public class test : MonoBehaviour
{
    public Tilemap tilemap;
    public TileBase grassTile;

    void Start()
    {
        Vector3Int position = new Vector3Int(5, 3, 0);

        tilemap.SetTile(position, grassTile);
    }
}
