using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class AspectRatioFitterUI : MonoBehaviour
{
    public float targetAspect = 16f / 9f;

    RectTransform rect;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
        UpdateSize();
    }

    void Update()
    {
        UpdateSize();
    }

    void UpdateSize()
    {
        float screenAspect = (float)Screen.width / Screen.height;

        float width, height;

        if (screenAspect > targetAspect)
        {
            // Screen is wider than 16:9
            height = Screen.height;
            width = height * targetAspect;
        }
        else
        {
            // Screen is taller than 16:9
            width = Screen.width;
            height = width / targetAspect;
        }

        rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
        rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
    }
}