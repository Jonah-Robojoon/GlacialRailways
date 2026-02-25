using UnityEngine;
using UnityEngine.InputSystem;

public class TestBezierScript : MonoBehaviour
{
    [SerializeField] private GameObject Begin;
    [SerializeField] private GameObject End;

    [SerializeField] private Vector3 ControlPoint1;
    [SerializeField] private Vector3 ControlPoint2;

    [SerializeField] private InputAction InputAction;
    
    [Header("Curve Settings")]
    [SerializeField] private float minHandleLength = 0.3f;
    [SerializeField] private float maxHandleLength = 0.5f;
    [SerializeField] private bool snapToAngles = true;
    [SerializeField] private float angleSnapIncrement = 45f;

    [SerializeField] private bool customRotation = false;

    void OnEnable()
    {
        InputAction.Enable();
    }
    void OnDisable()
    {
        InputAction.Disable();
    }
    void Update()
    {
        if (InputAction.ReadValue<float>() > 0.5f)
        {
            Debug.Log("Control key is being held down.");
        }
    }

    private void OnDrawGizmos() 
    {
        DrawPoints();

        if (Begin != null && End != null)
        {
            CalculateControlPoints();

            Vector3 p0 = Begin.transform.position;
            Vector3 p1 = ControlPoint1;
            Vector3 p2 = ControlPoint2;
            Vector3 p3 = End.transform.position;
            Vector3 prevPoint = p0;
            for (int i = 1; i <= 20; i++)
            {
                float t = i / 20f;
                Vector3 pointOnCurve = GetCubicBezierPoint(p0, p1, p2, p3, t);
                Gizmos.DrawLine(prevPoint, pointOnCurve);
                prevPoint = pointOnCurve;
            }
        }
    }

    private void CalculateControlPoints()
    {
        Vector3 startPos = Begin.transform.position;
        Vector3 endPos = End.transform.position;
        Vector3 direction = (endPos - startPos);
        float distance = direction.magnitude;
        
        if (distance < 0.01f)
        {
            ControlPoint1 = startPos;
            ControlPoint2 = endPos;
            return;
        }

        direction.Normalize();

        // Get the forward directions of both objects
        Vector3 startForward = Begin.transform.right;
        Vector3 endForward = End.transform.right;

        // Calculate the angle between the start direction and the line connecting points
        float startAngle = Vector3.Angle(startForward, direction);
        float handleLength;

        if (!customRotation)
        {
            endForward = Quaternion.Euler(0, 0, startAngle) * direction;
            handleLength = distance * 0.35f * (startAngle / 45);
        }
        //else
        //{
        //    float endAngle = Vector3.Angle(-endForward, direction);

        //    float startAngleFactor = Mathf.Clamp01(1f - (startAngle / 180f));
        //    float endAngleFactor = Mathf.Clamp01(1f - (endAngle / 180f));

        //    handleLength = Mathf.Lerp(minHandleLength, maxHandleLength, startAngleFactor + endAngleFactor) * distance;
        //}

        handleLength = distance * 0.35f * (startAngle / 45);





        // Calculate control points along the tangent directions
        ControlPoint1 = startPos + startForward * handleLength;
        ControlPoint2 = endPos - endForward * handleLength;

        Debug.Log(startAngle + " = ");

        // Snapping Might be removed later
        //if (snapToAngles && distance < 5f) // Only snap when close
        //{
        //    Vector3 finalDirection = (endPos - ControlPoint2).normalized;
        //    float angle = Mathf.Atan2(finalDirection.y, finalDirection.x) * Mathf.Rad2Deg;
        //    float snappedAngle = Mathf.Round(angle / angleSnapIncrement) * angleSnapIncrement;
        //    float snappedRad = snappedAngle * Mathf.Deg2Rad;
            
        //    Vector3 snappedDirection = new Vector3(Mathf.Cos(snappedRad), Mathf.Sin(snappedRad), finalDirection.z);
        //    ControlPoint2 = endPos - snappedDirection * handleLength;
        //}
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

    private void DrawPoints()
    {
        Gizmos.color = Color.red;
        if (Begin != null)
            Gizmos.DrawSphere(Begin.transform.position, 0.1f);
        if (End != null)
            Gizmos.DrawSphere(End.transform.position, 0.1f);

        Gizmos.color = Color.blue;
        if (ControlPoint1 != null)
            Gizmos.DrawSphere(ControlPoint1, 0.1f);
        if (ControlPoint2 != null)
            Gizmos.DrawSphere(ControlPoint2, 0.1f);

        Gizmos.color = Color.black;
        if (Begin != null && ControlPoint1 != null)
            Gizmos.DrawLine(Begin.transform.position, ControlPoint1);
        if (ControlPoint1 != null && ControlPoint2 != null)
            Gizmos.DrawLine(End.transform.position, ControlPoint2);

        Gizmos.color = Color.green;
    }
}
