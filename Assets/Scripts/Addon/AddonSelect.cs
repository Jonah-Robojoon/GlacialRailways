using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class AddonSelect : MonoBehaviour
{
    [SerializeField]private BaseBuildig _AddoBuilding;

    private Dictionary<int, AddonAddDataUI> Addons = new Dictionary<int, AddonAddDataUI>();
    private Queue<Vector2> position = new Queue<Vector2>();
    [SerializeField] private GameObject AddonAddDataUIPrefab;
    [SerializeField] private Transform AddonAddDataUIParent;
    void Start()
    {
        position.Enqueue(new Vector2(-216f, -2.8f));
        position.Enqueue(new Vector2(-176f, -2.8f));
        position.Enqueue(new Vector2(-216f, -57f));
        position.Enqueue(new Vector2(-176f, -57f));
    }
    void Update()
    {
        if (Keyboard.current.hKey.wasPressedThisFrame)
        {
            GameObject uiElement = Instantiate(AddonAddDataUIPrefab, AddonAddDataUIParent);
            uiElement.GetComponent<RectTransform>().anchoredPosition = position.Dequeue();
            ProductionSpeedAddon war = uiElement.GetComponentInChildren<ProductionSpeedAddon>();
            Debug.Log("AddonSelect: " + war);
            _AddoBuilding.AddProductionSpeedBuff(war);

        }
    }
    public void AddBuilding(BaseBuildig d)
    {
       _AddoBuilding = d;
    }


}
