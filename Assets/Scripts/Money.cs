using UnityEngine;
using TMPro;
using Unity.VisualScripting;
using UnityEngine.InputSystem;

public class Money : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI amountOfMoneyText;
    public static Money Instance;
    public static int CurrentMoney = 1000;

    public int EditorCurrentMoney;

    private void Awake()
    {
        Instance = this;
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        EditorCurrentMoney = CurrentMoney;
    }
    void Start()
    {
        if (amountOfMoneyText != null)
        {
            amountOfMoneyText.text = CurrentMoney.ToString();
        }
    }
    public void AddMoney(int amount)
    {
        CurrentMoney += amount;
        if (amountOfMoneyText != null)
        {
            amountOfMoneyText.text = CurrentMoney.ToString();
        }
        EditorCurrentMoney = CurrentMoney;
    }
    public void RemoveMoney(int amount)
    {
        CurrentMoney -= amount;
        if (amountOfMoneyText != null)
        {
            amountOfMoneyText.text = CurrentMoney.ToString();
        }
        EditorCurrentMoney = CurrentMoney;
    }
    public bool CanAfford(int amount)
    {
        if (CurrentMoney >= amount)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}

