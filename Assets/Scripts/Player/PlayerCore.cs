using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.Tilemaps;

public class PlayerCore : MonoBehaviour
{

    [SerializeField] private PlayerCommunicant playerCommunicant;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private CameraManager cameraManager;

    private int money = 100;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (playerCommunicant == null)
        {
            playerCommunicant = GetComponent<PlayerCommunicant>();
            Assert.IsNotNull(playerCommunicant, "PlayerCommunicant component is missing from the GameObject.");
        }
        if (playerController == null)
        {
            playerController = GetComponent<PlayerController>();
            Assert.IsNotNull(playerController, "PlayerController component is missing from the GameObject.");
        }

    }


    private Vector3 selectedPosition = Vector3.zero;
    public bool clickOnTile(Vector3 position)
    {
        if (GraphEditorUI.Instance != null &&
            GraphEditorUI.Instance.IsPointerOverUI(Input.mousePosition)) return false;
        

        return true;
    }

    public void CreateTower(TowerType type)
    {
        if (selectedPosition == Vector3.zero)
            return;
        
        int towerCost = 5; 


        if (money < towerCost) 
            return;

        bool success = playerCommunicant.CreateTower(selectedPosition);

        if (success)
        {
            
            money -= towerCost;
            if (PlayerUIManager.instance != null)
                PlayerUIManager.instance.ChangeMoneyValue(money);
        }

    }

    public void AddMoney(int adding)
    {
        money += adding;
        if (PlayerUIManager.instance != null)
            PlayerUIManager.instance.ChangeMoneyValue(money);
    }


}
