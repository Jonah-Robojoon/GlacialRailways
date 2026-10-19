using UnityEngine;

public class KeepSizeToScreen : MonoBehaviour
{
    Camera mainCamera;

    private void Start()
    {
        mainCamera = Camera.main;
    }
    void Update()
    {
        Vector3 scale = transform.localScale;
        scale.x = mainCamera.orthographicSize / 4;
        scale.y = mainCamera.orthographicSize / 4;
        transform.localScale = scale;
    }
}
