using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class ResourceManager : MonoBehaviour
{
    public List<ResourceScript> resources = new List<ResourceScript>();

    public static ResourceManager Instance { get; private set; }
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public ResourceScript GetResourceByName(string resourceName)
    {
        return resources.Find(resource => resource.name == resourceName);
    }

}
