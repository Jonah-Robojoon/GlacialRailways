using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

public class ModifierManager : MonoBehaviour
{
    public static ModifierManager Instance { get; private set; }

    public static event Action UpdateData;

    public void AddModifier(ScriptableProcesser key)
    {
        ModifierData data = new ModifierData { ExtraProducionModifier = 0f, ProductionAmountModifier = 0f, ProductionSpeedModifier = 0f, ProductionTimeModifier = 0f };


        if (!Modifiers.ContainsKey(key))
        {
            Modifiers.Add(key, data);
        }
    }
    public List<ScriptableProcesser> allProsecesrs = new List<ScriptableProcesser>();

    private Dictionary<ScriptableProcesser, ModifierData> Modifiers = new Dictionary<ScriptableProcesser, ModifierData>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
        }
    }
    private void Start()
    {
        foreach(var i in allProsecesrs)
        {
            AddModifier(i);
        }
    }

    public ModifierData GetModifier(ScriptableProcesser key)
    {
        ModifierData data = Modifiers[key];
        return data;
    }
    public void AddModifierLater(ScriptableProcesser key,float extra,float amount,float speed,float time)
    {
        Modifiers[key].ExtraProducionModifier += extra;
        Modifiers[key].ExtraProducionModifier += amount;
        Modifiers[key].ExtraProducionModifier += speed;
        Modifiers[key].ExtraProducionModifier += time;
        UpdateData?.Invoke();
    }
}

[System.Serializable]
public class ModifierData 
{
    public float ExtraProducionModifier;
    public float ProductionSpeedModifier;
    public float ProductionTimeModifier;
    public float ProductionAmountModifier;
}

    
