using UnityEngine;

public class LocoMotiveEditor : MonoBehaviour
{
    [SerializeField]private GameObject LocomotiveSprite;
    [SerializeField] private GameObject Button;

    public void EnableTrain()
    {
        LocomotiveSprite.SetActive(true);
        Button.SetActive(false);
    }
}
