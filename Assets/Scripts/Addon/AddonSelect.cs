using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using System.Runtime.CompilerServices;

public class AddonSelect : MonoBehaviour
{
    [SerializeField]private BaseBuildig _AddoBuilding;

    private Dictionary<int, AddonAddDataUI> Addons = new Dictionary<int, AddonAddDataUI>();
    private Queue<Vector2> position = new Queue<Vector2>();
    private List<GameObject> Addonselecting = new List<GameObject>();
    [SerializeField] private GameObject AddonAddDataUIPrefab;
    [SerializeField] private Transform AddonAddDataUIParent;
    [SerializeField]private Transform Addonsection;
    [SerializeField] private GameObject selectingcanva;
    void Start()
    {
        position.Enqueue(new Vector2(-216f, -2.8f));
        position.Enqueue(new Vector2(-176f, -2.8f));
        position.Enqueue(new Vector2(-216f, -57f));
        position.Enqueue(new Vector2(-176f, -57f));
    }

    public void AddBuilding(BaseBuildig d)
    {
       _AddoBuilding = d;
    }
    public void SelectingAddon()
    {
        List<AddonSearchData> addonSearchDatas = AddonManager.Instance.SearchAddon(true,AddonSpecificBuilding.None,AddonSpecificIndustry.None );
        Debug.Log("AddonSelect: " + addonSearchDatas.Count);
        foreach (var addonSearchData in addonSearchDatas)
        {
            GameObject selecting = Instantiate(addonSearchData.selectingprefab, Addonsection);
            Addonselecting.Add(selecting);
            AddonUISelect addonUISelect = selecting.GetComponentInChildren<AddonUISelect>();
            addonUISelect.onAddonSelected += SelectedAddon;
        }
        selectingcanva.SetActive(true);

    }
    private void SelectedAddon(int id)
    {
        GameObject uiElement = Instantiate(AddonManager.Instance.AddonUIData[id].selectedPrefab, AddonAddDataUIParent);
        uiElement.GetComponent<RectTransform>().anchoredPosition = position.Dequeue();
        Addon war = uiElement.GetComponentInChildren<Addon>();
        Debug.Log("AddonSelect: " + war);
        if (war is IProductionSpeedBuff buff)
        {
            Debug.Log("AddonSelect: " + buff);
            _AddoBuilding.AddProductionSpeedBuff(buff);
        }
    }


}
