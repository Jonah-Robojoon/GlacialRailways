using UnityEngine;
using System.Collections;

public abstract class BaseBuildig : MonoBehaviour
{
    [SerializeField]private Storage storage;




    public virtual void Start()
    {
        // Initialization code for the building can go here
    }
    public virtual void Update()
    {
        
    }
    private void CalculateProduction()
    {


    }
}
