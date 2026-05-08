using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

public class RouteBuilder : MonoBehaviour
{
    [SerializeField] private bool Enabled = false;

    [SerializeField] private float selectionRadius = 1f;

    private Vector2 debugMousePos;

    private void Update()
    {
        if (!Enabled) return;
        Vector3 MouseScreenPos = Mouse.current.position.ReadValue();
        Vector2 MousePos = Camera.main.ScreenToWorldPoint(MouseScreenPos);
        debugMousePos = MousePos;
    }

    private float GetAngleBetweenPoints(Vector2 from, Vector2 to)
    {
        Vector2 direction = to - from;
        return Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
    }

    void OnDrawGizmos()
    {
        if (!Enabled) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(debugMousePos, selectionRadius);
    }
}
