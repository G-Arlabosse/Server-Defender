using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;
using UnityEngine.UIElements;

public class PlayerCore : MonoBehaviour
{
    
    [Header("Player components")]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private CameraManager cameraManager;

    [Space(5)]
    [Header("Mediator")]
    [SerializeField] private Mediator mediator;

    private Inventory<TowerType> inventory = new Inventory<TowerType>(
        new Dictionary<TowerType, int>
        {
            { TowerType.WALL, 8 },
            { TowerType.SHOT, 4 },
            { TowerType.STOMP, 3 }
        });

    private int money = 100;


    void Start()
    {
        

        if (playerController == null)
        {
            playerController = GetComponent<PlayerController>();
            Assert.IsNotNull(playerController, "PlayerController component is missing from the GameObject.");
        }

        if (cameraManager == null)
        {
            cameraManager = GetComponent<CameraManager>();
            Assert.IsNotNull(cameraManager, "CameraManager component is missing from the GameObject.");
        }

        if (mediator == null)
        {
            mediator = Mediator.instance;
        }

    }


    private Vector3 selectedPosition = Vector3.zero;
    public bool clickOnTile(Vector3 position)
    {
        if (GraphEditorUI.Instance != null &&
            GraphEditorUI.Instance.IsPointerOverUI(Input.mousePosition)) return false;
        if (UIEventMap.Instance != null && UIEventMap.Instance.IsPointerOverUI()) return false;

        return true;
    }
    public bool clickOnTile()
    {
        selectedPosition = cameraManager.GetPositionFromMouse();
        return clickOnTile(selectedPosition);
    }

    public bool CreateTower(TowerType type)
    {
        //TODO à changer pour récupérer le coup de la tour
        int towerCost = 5;

        // Check si on peut payer la tour
        //TODO Mettre l'option pour les tours grisées si on peut pas les acheter
        bool success = towerCost < money && mediator.CreateTower(selectedPosition, type);;
        
        if (success)
        {
            money -= towerCost;
            inventory.RemoveItem(type);
            if (PlayerUIManager.instance != null)
                PlayerUIManager.instance.ChangeMoneyValue(money);
        }

        cameraManager.unlock = true;
        return success;
    }

    

    public void AddMoney(int adding)
    {
        money += adding;
        if (PlayerUIManager.instance != null)
            PlayerUIManager.instance.ChangeMoneyValue(money);
    }


    public void WantToCreate()
    {
        PlayerUIManager.instance.ChangeSortingOrder(6);
        if (!cameraManager.unlock && cameraManager.MouseInOnRightEdge())
        {
            
            return;
        }
    
        Vector3 position = cameraManager.GetPositionFromMouse();

        if (position == Vector3.zero)
            return;


        if (mediator.CheckTile(position))
        {
            cameraManager.MoveHighlight();
            cameraManager.unlock = false;
            selectedPosition = position;

            PlayerUIManager.instance.ShowTowerButton(inventory.items, this);
        }
        else
        {
            cameraManager.unlock = true;
            PlayerUIManager.instance.HideTowerButton();
        }
 
    }

    public void DontWantToCreate()
    {
        cameraManager.unlock = true;
        PlayerUIManager.instance.HideTowerButton();
    }
}
