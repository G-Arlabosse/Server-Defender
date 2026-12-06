using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.EventSystems;

public class PlayerCommunicant : MonoBehaviour
{
    [SerializeField] private PlayerCore playerCore;

    [SerializeField] private MapCommunicant mapCommunicant;
    [SerializeField] private EnemiesCommunicant enemiesCommunicant;


    private void Start()
    {
        if (playerCore == null)
        {
            playerCore = GetComponent<PlayerCore>();
        }
    }

    public bool CreateTower(TowerType type)
    {
        // Can't create a tower if the MapCommunicant is not assigned
        if (mapCommunicant == null) return false;


        return mapCommunicant.CreateTower(type);
    }

    public bool checkTile(Vector3 position)
    {
        if (mapCommunicant == null) return false;
        
        return mapCommunicant.CheckTile(position);
    }

    

    public EventHandle getPlayerMoneyAdding()
    {
        return playerCore.AddMoney;
    }

}
