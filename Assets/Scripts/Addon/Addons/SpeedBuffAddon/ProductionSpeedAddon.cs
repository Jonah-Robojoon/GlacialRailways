using System;
using UnityEngine;

public class ProductionSpeedAddon : Addon, IProductionSpeedBuff, IUpgrade
{
    [SerializeField] private AddonUI addonUI;
    private string addonName = "SpeedAddon";
    private float productionSpeedBuff = 0.1f; // Example buff value, can be adjusted as needed
    int upgradelevel = 1;



    public event Action OnUpgradeButtonClicked;
    void Start()
    {
        addonUI.SetAddonName(addonName);
        addonUI.OnUpgradeButtonClicked += Upgrade;
    }
    void Awake()
    {
        AddonID = 1;
    }
    void OnDestroy()
    {
        addonUI.OnUpgradeButtonClicked -= Upgrade;
    }
    public void ProductionSpeedBuff(ref float buff)
    {
        buff += productionSpeedBuff;
    }
    public void Upgrade()
    {
        productionSpeedBuff += 0.05f;
        upgradelevel++;
        Debug.Log("Upgraded " + addonName + " to level " + upgradelevel + ". New production speed buff: " + productionSpeedBuff);

        OnUpgradeButtonClicked?.Invoke();
    }
    
}
