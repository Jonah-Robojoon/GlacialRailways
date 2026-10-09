using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TrainButton : MonoBehaviour
{
    [SerializeField] private TMP_Text NummerText;

    public List<Sprite> SelectSprite = new List<Sprite>();
    public TrainSprite Pos;
    public enum TrainSprite
    {
        Front,
        Middel,
        Back
    }
    public int minAmount;
    public int maxAmount;

    private int SelectedSprite;

    private void Start()
    {
        SelectedSprite = minAmount;
        NummerText.text = SelectedSprite.ToString();
        ChangeImage();
    }

    public void IncreaseNummer()
    {
        if (SelectedSprite >= maxAmount)
        {
            return;
        }
        SelectedSprite += 1;
        NummerText.text = SelectedSprite.ToString();
        ChangeImage();
    }
    public void DecreaseNummer()
    {
        if (SelectedSprite <= minAmount)
        {
            return;
        }
        SelectedSprite -= 1;
        NummerText.text = SelectedSprite.ToString();
        ChangeImage();
    }
    private void ChangeImage()
    {
        Sprite NewImage = SelectSprite[SelectedSprite];
        LocoMotiveEditor.instance.SetTrainArt(NewImage, Pos);

    }




}
