using UnityEngine;
using UnityEngine.UI;

public class LocoMotiveEditor : MonoBehaviour
{
    [SerializeField] private GameObject backTrain;
    [SerializeField] private GameObject frontTrain;
    [SerializeField] private GameObject middelTrain;

    public static LocoMotiveEditor instance;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }

    private void UpdateTrainArt()
    {
        float backpos;
        float frontpos;

        Image Back = backTrain.GetComponent<Image>();
        Image Front = frontTrain.GetComponent<Image>();
        Image Middel =middelTrain.GetComponent<Image>();

        Back.SetNativeSize();
        Front.SetNativeSize();
        Middel.SetNativeSize();

        backpos = middelTrain.GetComponent<RectTransform>().sizeDelta.x / 2 + backTrain.GetComponent<RectTransform>().sizeDelta.x / 2;
        frontpos = middelTrain.GetComponent<RectTransform>().sizeDelta.x / 2 + frontTrain.GetComponent<RectTransform>().sizeDelta.x / 2;

        backTrain.GetComponent<RectTransform>().anchoredPosition = new Vector2(-backpos, 0);
        frontTrain.GetComponent<RectTransform>().anchoredPosition = new Vector2(frontpos, 0);
    }
    public void SetTrainArt(Sprite back, Sprite front, Sprite middel)
    {
        backTrain.GetComponent<Image>().sprite = back;
        frontTrain.GetComponent<Image>().sprite = front;
        middelTrain.GetComponent<Image>().sprite = middel;
        UpdateTrainArt();
    }
}
