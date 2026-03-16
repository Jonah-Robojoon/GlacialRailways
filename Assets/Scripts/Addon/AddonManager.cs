using UnityEngine;
using System.Collections.Generic;

public class AddonManager : MonoBehaviour
{
    public static AddonManager Instance;

    public List<AddonSearchData> Addons = new List<AddonSearchData>();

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
    public void AddAddon(AddonSearchData addon)
    {
        if (!Addons.Contains(addon))
        {
            Addons.Add(addon);
        }
    }
    public List<AddonSearchData>SearchAddon(AddonSearchData input)
    {
        List<AddonSearchData> result = new List<AddonSearchData>();
        foreach (AddonSearchData data in Addons)
        {
            if (data.genericAddon == false)
            {
                if (data.buildingType != input.buildingType)
                {
                    continue;
                }
                if (data.buildingType == input.buildingType)
                {
                    result.Add(data);
                    continue;
                }
            }
            if (data.genericAddon == true)
            {
                if (data.industryType != input.industryType)
                {
                    continue;
                }
                if (data.industryType == input.industryType)
                {
                    result.Add(data);
                    continue;
                }
                if (data.industryType == SpecificAddonIndustry.None)
                {
                    result.Add(data);
                    continue;
                }
            }
        }
        return result;
    }


}
