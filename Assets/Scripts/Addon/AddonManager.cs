using UnityEngine;
using System.Collections.Generic;

public class AddonManager : MonoBehaviour
{
    public static AddonManager Instance;

    public List<AddonSearchData> Addons = new List<AddonSearchData>();

    public Dictionary<int, AddonSearchData> AddonUIData = new Dictionary<int, AddonSearchData>();


    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void convertAddonListtoDictionary()
    {
        AddonUIData.Clear();
        foreach (AddonSearchData data in Addons)
        {
            AddonUIData.Add(data.ID, data);
        }
    }
    void Start()
    {
        convertAddonListtoDictionary();
    }

    public List<AddonSearchData>SearchAddon(bool generic,AddonSpecificBuilding building, AddonSpecificIndustry industry)
    {
        List<AddonSearchData> result = new List<AddonSearchData>();
        foreach (AddonSearchData data in Addons)
        {
            if (data.genericAddon == false)
            {
                if (data.buildingType != building)
                {
                    continue;
                }
                if (data.buildingType == building)
                {
                    result.Add(data);
                    continue;
                }
            }
            if (data.genericAddon == true)
            {
                if (data.industryType != industry)
                {
                    continue;
                }
                if (data.industryType == industry)
                {
                    result.Add(data);
                    continue;
                }
                if (data.industryType == AddonSpecificIndustry.None)
                {
                    result.Add(data);
                    continue;
                }
            }
        }
        return result;
    }


}
