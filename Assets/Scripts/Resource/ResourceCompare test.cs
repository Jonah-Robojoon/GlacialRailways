using UnityEngine;
using UnityEngine.InputSystem;

public class ResourceComparetest : MonoBehaviour
{
    public ResourceScript resource1;
    public ResourceScript resource2;



    // Update is called once per frame
    void Update()
    {
    
        if (resource1 == null || resource2 == null)
        {
            Debug.LogWarning("Please assign both ResourceScript references in the inspector.");
            return;
        }
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (resource1 == resource2)
            {
                Debug.Log("Resources are the same.");
            }
            else
            {
                Debug.Log("Resources are different.");
            }
        }   
    }
}
