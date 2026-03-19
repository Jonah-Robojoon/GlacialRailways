using UnityEngine;
using UnityEngine.InputSystem;

public class LOD : MonoBehaviour
{
    [SerializeField] private InputAction LODInputAction;
    [SerializeField] private Material material;
    [SerializeField] private float scrollSpeed;

    [SerializeField]private float _pixelationCount;
    
    void Start()
    {
        
    }
    void OnEnable()
    {
        LODInputAction.Enable();
    }
    void OnDisable()
    {
        LODInputAction.Disable();
    }
    
    void Update()
    {
        Debug.Log(LODInputAction.ReadValue<Vector2>());
        Vector2 scrolldir = LODInputAction.ReadValue<Vector2>();
        float dirfloat = scrolldir.y;
        _pixelationCount += dirfloat * scrollSpeed * Time.deltaTime;
        material.SetFloat("_Pixelation", _pixelationCount);
    }
}
