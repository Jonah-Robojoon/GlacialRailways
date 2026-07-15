using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEditor.UIElements;

[CustomEditor(typeof(Money))]
public class MoneyInspector : Editor
{
    public VisualTreeAsset VisualTree;

    private Money money;

    private Button AddMoneyButton;
    private Button DeleteMoneyButton;

    private IntegerField Amount;

    private void OnEnable()
    {
        money = (Money)target;
    }

    public override VisualElement CreateInspectorGUI()
    {
        VisualElement root = new VisualElement();

        VisualTree.CloneTree(root);


        AddMoneyButton = root.Q<Button>("Add");
        AddMoneyButton.RegisterCallback<ClickEvent>(OnAddMoneyButtonClicked);
        DeleteMoneyButton = root.Q<Button>("Delete");
        DeleteMoneyButton.RegisterCallback<ClickEvent>(OnDeleteMoneyButtonClicked);
        Amount = root.Q<IntegerField>("amountToAdd");


        return root;
    }
     
    private void OnAddMoneyButtonClicked(ClickEvent add)
    {
        money.AddMoney(Amount.value);
    }
    private void OnDeleteMoneyButtonClicked(ClickEvent Delete)
    {
        money.RemoveMoney(Amount.value);
    }



}
