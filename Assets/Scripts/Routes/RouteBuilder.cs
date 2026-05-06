using UnityEngine;
using UnityEngine.InputSystem;

public class RouteBuilder : MonoBehaviour
{
    [SerializeField] private bool Enabled = true;

    [SerializeField] private float selectionRadius = 1f;

    private void Update()
    {
        if (!Enabled) return;
        Vector3 MouseScreenPos = Mouse.current.position.ReadValue();
        Vector2 MousePos = Camera.main.ScreenToWorldPoint(MouseScreenPos);  
    }
}
