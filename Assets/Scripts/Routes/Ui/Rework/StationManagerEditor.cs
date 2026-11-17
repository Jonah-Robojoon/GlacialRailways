using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class StationManagerEditor : MonoBehaviour
{










    public bool IsObjectInsideCamera(Vector3 position)
    {
        Vector3 viewportPos = Camera.main.WorldToViewportPoint(position);

        return viewportPos.x >= 0 && viewportPos.x <= 1 &&
               viewportPos.y >= 0 && viewportPos.y <= 1 &&
               viewportPos.z > 0;
    }
}
