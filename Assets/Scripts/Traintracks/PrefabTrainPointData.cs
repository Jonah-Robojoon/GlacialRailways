using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class PrefabTrainPointData : MonoBehaviour
{
    public List<Transform> connections;
    public int pointRotationNumber;

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        foreach (var connection in connections)
        {
            Gizmos.DrawLine(transform.position, new Vector3(connection.position.x, connection.position.y, 0));
        }

    }
}


