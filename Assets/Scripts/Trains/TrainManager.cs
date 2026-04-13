using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class TrainManager : MonoBehaviour
{
    public Dictionary<int, TrainData> trains = new Dictionary<int, TrainData>();

    private int nextTrainId = 0;

    private void Update()
    {
        if (Keyboard.current.tKey.wasPressedThisFrame)
        {
            AddTrain();
        }
    }

    private void AddTrain()
    {
        nextTrainId ++;
        TrainData newTrain = new TrainData {ID = nextTrainId};
        trains.Add(nextTrainId, newTrain);
    }
}
