using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class TrainButton : MonoBehaviour
{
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
        ChangeImage();
    }

    public void IncreaseNummer()
    {
        //add safty
        SelectedSprite += 1;
        ChangeImage();
    }
    public void DecreaseNummer()
    {
        //add safty
        SelectedSprite -= 1;
        ChangeImage();
    }
    private void ChangeImage()
    {
        Sprite NewImage = SelectSprite[SelectedSprite];
        LocoMotiveEditor.instance.SetTrainArt(NewImage, Pos);

    }




}
