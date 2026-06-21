using UnityEngine;

public class SellingPoint : MonoBehaviour
{
    [SerializeField] private Storage storage;
    void Start()
    {
        storage.AddWagons(1,0,100000);
    }

    // Update is called once per frame
    void Update()
    {
        if (storage.ResourceCount.Count > 0)
        {
            foreach (var resource in storage.ResourceCount)
            {
                int amounttoSell = resource.Value;
                if (amounttoSell > 0)
                {
                    ResourceAmount resourceAmount = new ResourceAmount { resource = resource.Key, amount = amounttoSell };
                    storage.RemoveResource(resourceAmount);
                    Debug.Log($"Sold {amounttoSell} of {resource.Key}");
                }
            } // Missing brace added here
        }
    }
}
