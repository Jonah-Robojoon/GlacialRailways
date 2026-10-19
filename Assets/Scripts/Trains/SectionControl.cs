using UnityEngine;
using TMPro;

public class SectionControl : MonoBehaviour
{
    [SerializeField] private TMP_Text NameText;
    [SerializeField] private TMP_Text BuildCost;
    [SerializeField] private TMP_Text MaintenanceCost;

    private SectionType sectionType;
    private int Id;
    public enum SectionType
    {
        Locomotive,
        Section,
    }
    public void Spawn(SectionType type, int id)
    {
        sectionType = type;
        Id = id;
        UpdateUI();
    }
    private void UpdateUI()
    {
        if (sectionType == SectionType.Section)
        {
            Section section = SectionsScript.Instance.GetSectionById(Id);
            NameText.text = section.Name;
            BuildCost.text = section.Buildcost.ToString();
            MaintenanceCost.text = section.MaintenanceCost.ToString();
        }
        else if (sectionType == SectionType.Locomotive)
        {
            Locomotive locomotive = SectionsScript.Instance.GetTrainById(Id);
            NameText.text = locomotive.Name;
            BuildCost.text = locomotive.Buildcost.ToString();
            MaintenanceCost.text = locomotive.MaintenanceCost.ToString();
        }
    }



    public void AddSection()
    {
        if (sectionType == SectionType.Section)
        {
            Section section = SectionsScript.Instance.GetSectionById(Id);
            TrainUI.Instance.AddSection(section);
        }
        else if (sectionType == SectionType.Locomotive)
        {
            Locomotive locomotive = SectionsScript.Instance.GetTrainById(Id);
            TrainUI.Instance.AddLocomotive(locomotive);
        }
    }




}
