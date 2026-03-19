using UnityEngine;

public class TestUIinspawn : MonoBehaviour
{
    [SerializeField] private GameObject uiPrefab;
    [SerializeField] private GameObject button;
    [SerializeField] private Transform parent;
    public void SpawnUI()
    {
        Vector2 spawn = new Vector2(-176f,-2.8f);
        GameObject uiElement = Instantiate(uiPrefab,parent);
        uiElement.GetComponent<RectTransform>().anchoredPosition = new Vector2(-176f, -2.8f);
        Destroy(button);
    }
}
