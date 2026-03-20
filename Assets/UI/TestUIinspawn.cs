using UnityEngine;

public class TestUIinspawn : MonoBehaviour
{
    [SerializeField] private GameObject uiPrefab;
    [SerializeField] private Transform parent;
    public void SpawnUI()
    {
        GameObject uiElement = Instantiate(uiPrefab,parent);
    }
}
