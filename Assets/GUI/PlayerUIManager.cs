using System;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerUIManager : MonoBehaviour
{
    [SerializeField] private UIDocument playerDocument;

    private Label moneyValue;
    private Label lifeValue;

    static public PlayerUIManager instance;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        instance = this;

        if (playerDocument == null)
        {
            playerDocument = GetComponent<UIDocument>();
            
            Assert.IsNotNull(playerDocument, "player UI document is null");
        }

        moneyValue = (Label) playerDocument.rootVisualElement.Q("MoneyValue");
        lifeValue = (Label) playerDocument.rootVisualElement.Q("LifeValue");

    }

    

    public void ChangeMoneyValue(int newValue)
    { moneyValue.text = newValue.ToString(); }

    public void ChangeLifeValue(int newValue)
    { lifeValue.text = newValue.ToString(); }
}
