using UnityEngine;

public class ProductionSpeedAddon : MonoBehaviour, IProductionSpeedBuff, IUpgrade
{
    [SerializeField] private AddonUI addonUI;
    private string addonName = "SpeedAddon";
    private float productionSpeedBuff = 0.1f; // Example buff value, can be adjusted as needed
   void Start()
    {
        addonUI.SetAddonName(addonName);
        addonUI.OnUpgradeButtonClicked += Upgrade;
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
        Debug.Log("Upgraded " + addonName + " addon. New production speed buff: " + productionSpeedBuff);
    }
    
}
