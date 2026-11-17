
using UnityEngine;
using System.Collections.Generic;

public class RouteIntaractiveUI : MonoBehaviour
{


    public List<Station> Stations = new List<Station>();


    public static RouteIntaractiveUI Instance { get; private set; }

    public void Awake()
    {
        Instance = this;
    }
    public void AddStation(Station station) 
    { 
        if (!Stations.Contains(station))
        {
            Stations.Add(station);
        }
    }


}
