using System.Collections.Generic;
using UnityEngine;

public class TrackManager : MonoBehaviour
{
    public static TrackManager Instance;

    public Dictionary<Vector2, TrackData> TrackDataMap = new Dictionary<Vector2, TrackData>();

    private void Awake()
    {
        Instance = this;
    }







    public void AddTrack(Vector2 position, TrackData trackData)
    {
        TrackDataMap[position] = trackData;
    }
    public void RemoveTrack(Vector2 position)
    {
        if (TrackDataMap.ContainsKey(position))
        {
            TrackDataMap.Remove(position);
        }
    }
    public void ChangeTrack(Vector2 position, TrackData trackData)
    {
        if (TrackDataMap.ContainsKey(position))
        {
            TrackDataMap[position] = trackData;
        }
    }
    public TrackData GetTrackData(Vector2 position)
    {
        if (TrackDataMap.TryGetValue(position, out TrackData trackData))
        {
            return trackData;
        }
        return default(TrackData);
    }
}
