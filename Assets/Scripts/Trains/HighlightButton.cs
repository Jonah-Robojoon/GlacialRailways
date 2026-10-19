using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HighlightButton : MonoBehaviour,IPointerEnterHandler, IPointerExitHandler
{
    private Image image;
    private Material partMaterial;
    private ComponentPlace componentPlace;

    public void initialise(ComponentPlace place)
    {
        componentPlace = place;
    }
    public void Clicked()
    {
        LocoMotiveEditor.Instance.NewComponentPlace(componentPlace);
    }
    private void Awake()
    {
        image = GetComponent<Image>();

        partMaterial = new Material(image.material);
        image.material = partMaterial;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        partMaterial.SetFloat("_Hover", 1f);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        partMaterial.SetFloat("_Hover", 0f);
    }
    

    private void OnDestroy()
    {
        if (partMaterial != null)
            Destroy(partMaterial);
    }
}

