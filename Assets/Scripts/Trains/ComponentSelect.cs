using UnityEngine;

public class ComponentSelect : MonoBehaviour
{
    private ComponentType Component;

    public void Initialise(ComponentType component)
    {
        Component = component;
    }
    public void Clicked()
    {
        LocoMotiveEditor.Instance.NewComponentType(Component);
    }



}
