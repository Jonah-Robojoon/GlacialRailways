using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TechTreeLineRendere : Graphic
{
    public List<TechTreeLineData> TechTreeLine = new List<TechTreeLineData>();

    [SerializeField] private float thickness = 5f;

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        foreach (TechTreeLineData lineData in TechTreeLine)
        {
            if (lineData.BeginPoint == null)
                continue;

            foreach (Transform target in lineData.PointsToGoTo)
            {
                if (target == null)
                    continue;

                // Convert world positions into this Graphic's local coordinates
                Vector2 startPoint =
                    transform.InverseTransformPoint(lineData.BeginPoint.position);

                Vector2 endPoint =
                    transform.InverseTransformPoint(target.position);

                AddLine(vh, startPoint, endPoint);
            }
        }
    }

    private void AddLine(
        VertexHelper vh,
        Vector2 startPoint,
        Vector2 endPoint)
    {
        Vector2 direction = endPoint - startPoint;

        if (direction.sqrMagnitude < 0.001f)
            return;

        // Direction perpendicular to the line
        Vector2 perpendicular =
            new Vector2(-direction.y, direction.x).normalized
            * thickness * 0.5f;

        int startIndex = vh.currentVertCount;

        AddVertex(vh, startPoint - perpendicular);
        AddVertex(vh, startPoint + perpendicular);
        AddVertex(vh, endPoint + perpendicular);
        AddVertex(vh, endPoint - perpendicular);

        // Rectangle = two triangles
        vh.AddTriangle(
            startIndex,
            startIndex + 1,
            startIndex + 2);

        vh.AddTriangle(
            startIndex,
            startIndex + 2,
            startIndex + 3);
    }

    private void AddVertex(VertexHelper vh, Vector2 position)
    {
        UIVertex vertex = UIVertex.simpleVert;

        vertex.position = position;
        vertex.color = color;

        vh.AddVert(vertex);
    }
}


[System.Serializable]
public class TechTreeLineData
{
    public Transform BeginPoint;
    public List<Transform> PointsToGoTo = new List<Transform>();
}

