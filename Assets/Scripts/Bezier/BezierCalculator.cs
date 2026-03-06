using System.Collections.Generic;
using UnityEngine;

public class BezierCalculator : MonoBehaviour
{
    static public BezierCalculator instance;
    private Vector2 drawControlPoint1;
    private Vector2 drawControlPoint2;

    void Awake()
    {
        instance = this;
    }

    public List<Vector2> GetBezierPathPoints(TrackPointData startData, TrackPointData endData, bool CustomRotation, bool flippedTrack, out float endAngle)
    {
        Vector2 p1;
        Vector2 p2;
        float endCalculatedAngle;

        CalculateControlPoints(startData, endData, CustomRotation, flippedTrack, out p1, out p2, out endCalculatedAngle);

        drawControlPoint1 = p1;
        drawControlPoint2 = p2;

        List<Vector2> bezierPoints = new List<Vector2>();

        Vector2 p0 = startData.Position;
        Vector2 p3 = endData.Position;
        Vector3 prevPoint = p0;
        for (int i = 1; i <= 20; i++)
        {
            float t = i / 20f;
            Vector3 pointOnCurve = GetCubicBezierPoint(p0, p1, p2, p3, t);
            bezierPoints.Add(pointOnCurve);
            prevPoint = pointOnCurve;
        }
        endAngle = endCalculatedAngle;
        return bezierPoints;
    }

    private void CalculateControlPoints(TrackPointData startData, TrackPointData endData, bool CustomRotation, bool flippedTrack, out Vector2 returnControlPoint1, out Vector2 returnControlPoint2, out float endCalculatedAngle)
    {
        Vector2 startPos = startData.Position;
        Vector2 endPos = endData.Position;


        Vector2 direction = (endPos - startPos);
        Vector2 ControlPoint1;
        Vector2 ControlPoint2;

        float distance = direction.magnitude;

        direction.Normalize();

        // Get the forward directions of both objects
        Vector2 startForward = Quaternion.Euler(0, 0, startData.angle) * transform.right;
        Vector2 endForward = Quaternion.Euler(0, 0, endData.angle) * transform.right;


        if (flippedTrack)
        {
            startForward = -startForward;
            endForward = -endForward;
        }

        float startAngleHalf = Vector3.Angle(startForward, direction);
        float startAngle = Vector3.SignedAngle(startForward, direction, Vector3.forward);
        if (startAngle < 0) startAngle += 360f;
        float handleLength;

        if (!CustomRotation)
        {
            endForward = Quaternion.Euler(0, 0, startAngle) * direction;
        }

        handleLength = distance * 0.35f * (startAngleHalf / 45);

        // Calculate control points along the tangent directions
        ControlPoint1 = startPos + startForward * handleLength;
        ControlPoint2 = endPos - endForward * handleLength;

        returnControlPoint1 = ControlPoint1;
        returnControlPoint2 = ControlPoint2;
        endCalculatedAngle = Mathf.Atan2(endForward.y, endForward.x) * Mathf.Rad2Deg;
        return;
    }

    private Vector3 GetCubicBezierPoint(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        float u = 1 - t;
        float tt = t * t;
        float uu = u * u;
        float uuu = uu * u;
        float ttt = tt * t;

        Vector3 point = uuu * p0; // (1-t)^3 * p0
        point += 3 * uu * t * p1; // 3(1-t)^2 * t * p1
        point += 3 * u * tt * p2; // 3(1-t) * t^2 * p2
        point += ttt * p3;        // t^3 * p3

        return point;
    }

    private void OnDrawGizmos()
    {

        if (drawControlPoint1 != Vector2.zero && drawControlPoint2 != Vector2.zero)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawSphere(drawControlPoint1, 0.2f);
            Gizmos.DrawSphere(drawControlPoint2, 0.2f);
        }
    }

}
