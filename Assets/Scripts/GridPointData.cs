using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "GridPointData",
    menuName = "Tech Tree/Grid Point Data")]
public class GridPointData : ScriptableObject
{
    [Min(1)]
    public int gridWidth = 10;

    [Min(1)]
    public int gridHeight = 10;

    public List<Vector2Int> selectedPoints = new();
}