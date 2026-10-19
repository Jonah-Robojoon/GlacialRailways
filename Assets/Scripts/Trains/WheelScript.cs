using TMPro;
using UnityEngine;

public class WheelScript : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI text;
    private int ExtraWheels = 0;

    public void Initialise(int extraWheels)
    {
        ExtraWheels = extraWheels;
        SetAmount(0);
    }
    public void Increase()
    {
        LocoMotiveEditor.Instance.IncreaseWheel();
    }
    public void Decrease()
    {
        LocoMotiveEditor.Instance.DecreaseWheel();
    }
    public void SetAmount(int amount)
    {
        int newAmount = amount + ExtraWheels;
        text.text = newAmount.ToString();
    }
}
