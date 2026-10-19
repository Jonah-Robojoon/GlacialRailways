using UnityEngine;

public class WheelScript : MonoBehaviour
{
   
    public void Increase()
    {
        LocoMotiveEditor.Instance.IncreaseWheel();
    }
    public void Decrease()
    {
        LocoMotiveEditor.Instance.DecreaseWheel();
    }
}
