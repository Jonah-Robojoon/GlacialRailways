using UnityEngine;
using UnityEngine.InputSystem;

public class TestBezierScript : MonoBehaviour
{
    [SerializeField] private GameObject Begin;
    [SerializeField] private GameObject End;

    [SerializeField] private Vector3 ControlPoint1;
    [SerializeField] private Vector3 ControlPoint2;

    [SerializeField] private InputAction InputAction;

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

        float distance = Vector2.Distance(Begin.transform.position, End.transform.position);
        float handleLength = distance * 0.35f;

        ControlPoint1 = Begin.transform.position + Begin.transform.right * handleLength;
        ControlPoint2 = End.transform.position + End.transform.right * handleLength;

        if (Begin != null && End != null && ControlPoint1 != null && ControlPoint2 != null)
        {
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
