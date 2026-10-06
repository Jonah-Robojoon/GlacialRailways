using UnityEngine;

public class TempButton : MonoBehaviour
{
    [SerializeField] private Sprite backSprite;
    [SerializeField] private Sprite frontSprite;
    [SerializeField] private Sprite middelSprite;

    public void OnButtonClick()
    {
        LocoMotiveEditor.instance.SetTrainArt(backSprite, frontSprite, middelSprite);
    }
}