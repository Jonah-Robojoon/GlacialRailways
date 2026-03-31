using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using System.Runtime.CompilerServices;

public class AddonSelect : MonoBehaviour
{
    [SerializeField]private BaseBuildig _AddoBuilding;

    private Queue<Vector2> position = new Queue<Vector2>();
    private List<GameObject> Addonselecting = new List<GameObject>();
    private List<GameObject> AddonUI = new List<GameObject>();
    private List<GameObject> AddonButtons = new List<GameObject>();
    [SerializeField] private GameObject AddonAddDataUIPrefab;
    [SerializeField] private Transform AddonAddDataUIParent;
    [SerializeField]private Transform Addonsection;
    [SerializeField] private GameObject selectingcanva;
    [SerializeField]private GameObject AddonButtonPrefab;
    void Start()
    {
        ResetPostion();
    }

    public void AddBuilding(BaseBuildig d)
    {
        if  (_AddoBuilding != null)
        {
           if (d != _AddoBuilding)
            {
                _AddoBuilding = d;
                foreach (var addonUI in AddonUI)
                {
                    Destroy(addonUI);
                }
                foreach (var addonButton in AddonButtons)
                {
                    Destroy(addonButton);
                }
                ResetPostion();
                LoadAddon();
                AddButtons();
            }
        }
        AddButtons();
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
            Debug.Log("buo: " + addonSearchData.ID);
            addonUISelect.AddonSpawn(addonSearchData.ID);
            addonUISelect.onAddonSelected += SelectedAddon;
        }
        selectingcanva.SetActive(true);

    }
    private void SelectedAddon(int id)
    {
        foreach (var AddonButton in AddonButtons)
        {
            Destroy(AddonButton);
        }
        GameObject uiElement = Instantiate(AddonManager.Instance.AddonUIData[id].selectedPrefab, AddonAddDataUIParent);
        uiElement.GetComponent<RectTransform>().anchoredPosition = position.Dequeue();
        Addon war = uiElement.GetComponentInChildren<Addon>();
        Debug.Log("AddonSelect: " + war);
        if (war is IProductionSpeedBuff buff)
        {
            Debug.Log("AddonSelect: " + buff);
            _AddoBuilding.AddProductionSpeedBuff(buff);
        }
        selectingcanva.SetActive(false);
        foreach (var addonselect in Addonselecting)
        {
            Destroy(addonselect);
        }
        AddonUI.Add(uiElement);
        _AddoBuilding.AddonId.Add(id);
        AddButtons();
    }
    private void LoadAddon()
    {
        foreach (var addonId in _AddoBuilding.AddonId)
        {
            GameObject uiElement = Instantiate(AddonManager.Instance.AddonUIData[addonId].selectedPrefab, AddonAddDataUIParent);
            uiElement.GetComponent<RectTransform>().anchoredPosition = position.Dequeue();
            Addon war = uiElement.GetComponentInChildren<Addon>();
            _AddoBuilding.subsribeToUpgrade();
            AddonUI.Add(uiElement);
        }
    }
    private void AddButtons()
    {
        foreach (Vector2 pos in position)
        {
            Debug.Log("AddonSelect: " + pos);
            GameObject a = Instantiate(AddonButtonPrefab, AddonAddDataUIParent);
            Debug.Log("AddonSelect: " + a);
            a.GetComponent<RectTransform>().anchoredPosition = pos;
            AddonButtons.Add(a);
            ButtonAddon buttonAddon = a.GetComponentInChildren<ButtonAddon>();
            buttonAddon.AddonButtonClicked += SelectingAddon;
        }
    }
    private void ResetPostion()
    {
        position.Clear();
        position.Enqueue(new Vector2(-216f, -2.8f));
        position.Enqueue(new Vector2(-176f, -2.8f));
        position.Enqueue(new Vector2(-216f, -57f));
        position.Enqueue(new Vector2(-176f, -57f));
    }
}

