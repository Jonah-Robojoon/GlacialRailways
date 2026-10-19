using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "ComponentType", menuName = "Scriptable Objects/ComponentType")]
public class ComponentType : ScriptableObject
{
    public int ComponentTypeID;
    public List<LocomotiveComponent> TypeVariants = new List<LocomotiveComponent>();
}
