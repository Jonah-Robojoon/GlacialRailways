using System.Collections.Generic;
using UnityEngine;

public class SpawnTrackOnStart : MonoBehaviour
{
    [SerializeField] private List<int> connectionPoints = new List<int>();
    [SerializeField] private bool destroyAfterSpawn = true;
    void Start()
    {
        float angle = transform.eulerAngles.z;
        if (connectionPoints.Count == 0) return;
        Debug.Log($"Spawning track at position: {transform.position} with rotation: {angle}");

        int angleIndex = Mathf.RoundToInt(angle / 45f) % 8; 
        for (int i = 0; i < connectionPoints.Count; i++)
        {
            connectionPoints[i] = ((connectionPoints[i] - angleIndex) % 8 + 8) % 8;
        }
        Debug.Log($"Connection points after rotation: {string.Join(", ", connectionPoints)}");

        TrackData trackData = new TrackData(
            new Vector2(transform.position.x, transform.position.y),
            connectionPoints,
            new Dictionary<Vector2, subPointData>(),
            new List<SelectedPoint>(),
            new List<TrackCalculator.Type>(),
            new List<GameObject>()
        );

        TrackManager.Instance.AddTrackPiece(new Vector2(transform.position.x, transform.position.y), trackData);
        if (destroyAfterSpawn)
        {
            Destroy(gameObject);
        }
    }
}
