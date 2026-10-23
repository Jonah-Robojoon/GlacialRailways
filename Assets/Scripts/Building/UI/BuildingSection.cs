using UnityEngine;
using TMPro;

public class BuildingSection : MonoBehaviour
{
   private int sectionIndex;
   [SerializeField] private TextMeshProUGUI sectionNameText;

    public void SetSection(int index, string name)
    {
        sectionIndex = index;
        sectionNameText.text = name;
    }
    public void ClickedSection()
    {
        Debug.LogWarning("Section: " + sectionNameText.text + " clicked");
        BuildingUI.instance.OpenSection(sectionIndex);
    }

}
