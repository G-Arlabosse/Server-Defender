using System;
using System.ComponentModel;
using UnityEngine;
using System.Collections;
using UnityEngine.UIElements;
using System.Collections.Generic;

public class PlayerUIManager : MonoBehaviour
{
    [SerializeField] private UIDocument playerDocument;

    private Label moneyValue;
    private Label lifeValue;

    private VisualElement TowerContainer;

    static public PlayerUIManager instance;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        instance = this;

        if (playerDocument == null)
        {
            playerDocument = GetComponent<UIDocument>();
            
            //Assert.IsNotNull(playerDocument, "player UI document is null");
        }

        moneyValue = (Label) playerDocument.rootVisualElement.Q("MoneyValue");
        lifeValue = (Label) playerDocument.rootVisualElement.Q("LifeValue");

        TowerContainer = playerDocument.rootVisualElement.Q("ButtonContainer");
        TowerContainer.visible = false;

        ShowTowerButton( new Dictionary<TowerType, int>{{TowerType.WALL, 4}, {TowerType.SHOT, 2}});

    }

    

    public void ChangeMoneyValue(int newValue)
    { moneyValue.text = newValue.ToString(); }

    public void ChangeLifeValue(int newValue)
    { lifeValue.text = newValue.ToString(); }


    public void ShowTowerButton(Dictionary<TowerType, int> towerList)
    {
        TowerContainer.Clear();

        foreach(TowerType type in towerList.Keys)
        {
            var button = new Button();
            button.RegisterCallback<ClickEvent>(evt => ReturnType(type));
            button.text = type.ToString() + " - " + towerList[type];
            TowerContainer.Add(button);
        }

        TowerContainer.visible = true;
    }


    private void ReturnType(TowerType towerType) { print(towerType); }
}
