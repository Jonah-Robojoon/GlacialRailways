using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class TrackUpgrader : MonoBehaviour
{
    //[Serializable]
    //private struct TrackArtData
    //{
    //    public GameObject StraightArtTrackPrefab;
    //    public GameObject CurvedArtTrackPrefab;
    //    public GameObject diagonaArtlTrackPrefab;
    //}

    //[SerializeField] private List<TrackArtData> trackArtTiers = new List<TrackArtData>();
    //private void Update()
    //{
    //    if (Keyboard.current.uKey.wasPressedThisFrame)
    //    {
    //        Vector3 MouseScreenPos = Mouse.current.position.ReadValue();
    //        Vector2 MousePos = Camera.main.ScreenToWorldPoint(MouseScreenPos);
    //        Vector3Int cellPosition = GridManager.instance.grid.WorldToCell(MousePos);
    //        MousePos = GridManager.instance.grid.GetCellCenterWorld(cellPosition);

    //        UpgradeTrack(MousePos);
    //    }
    //}

    //private void UpgradeTrack(Vector2 position)
    //{
    //    if (TrackManager.Instance.TrackDataMap.ContainsKey(position))
    //    {
    //        TrackData trackData = TrackManager.Instance.TrackDataMap[position];

    //        if (trackData.trackTier >= trackArtTiers.Count - 1)
    //        {
    //            Debug.Log($"Track at position {position} is already at the maximum tier.");
    //            return;
    //        }
    //        trackData.trackTier++;

    //        for (int i = 0; i < trackData.trackObjects.Count; i++)
    //        {
    //            Destroy(trackData.trackObjects[i]);
    //        }
    //        trackData.trackObjects.Clear();

    //        for (int i = 0; i < trackData.trackObjectData.Count; i++)
    //        {
    //            Debug.Log($"Upgrading track at position {position} with type {trackData.trackObjectData[i].type} and rotation {trackData.trackObjectData[i].rotation}");
    //            GameObject artPrefabToInstantiate = null;
    //            switch (trackData.trackObjectData[i].type)
    //            {
    //                case TrackCalculator.Type.straight:
    //                    artPrefabToInstantiate = trackArtTiers[trackData.trackTier].StraightArtTrackPrefab;
    //                    break;
    //                case TrackCalculator.Type.curve:
    //                    artPrefabToInstantiate = trackArtTiers[trackData.trackTier].CurvedArtTrackPrefab;
    //                    break;
    //                case TrackCalculator.Type.diagonal:
    //                    artPrefabToInstantiate = trackArtTiers[trackData.trackTier].diagonaArtlTrackPrefab;
    //                    break;
    //            }

    //            if (artPrefabToInstantiate != null) 
    //            {
    //                GameObject artTrackobject = Instantiate(artPrefabToInstantiate, new Vector3(position.x, position.y, 0), Quaternion.identity);
    //                artTrackobject.transform.rotation = Quaternion.Euler(0, 0, trackData.trackObjectData[i].rotation);
    //                if (trackData.trackObjectData[i].type == TrackCalculator.Type.curve && trackData.trackObjectData[i].flippedCurve)
    //                {
    //                    artTrackobject.transform.localScale = new Vector3(-1, 1, 1) * TrackCalculator.Instance.gridSize * 2;
    //                }
    //                else
    //                {
    //                    artTrackobject.transform.localScale = new Vector3(1, 1, 1) * TrackCalculator.Instance.gridSize * 2;
    //                }
    //                if (trackData.trackObjects == null)
    //                {
    //                    trackData.trackObjects = new List<GameObject>();
    //                }
    //                trackData.trackObjects.Add(artTrackobject);
    //            }
    //        }
    //        TrackManager.Instance.TrackDataMap[position] = trackData;
    //    }
    //}
}
