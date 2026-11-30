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

            Assert.IsNotNull(playerCore, "PlayerCore component is missing from the GameObject.");
        }
    }

    public bool CreateTower(Vector3 position)
    {
        // Can't create a tower if the MapCommunicant is not assigned
        if (mapCommunicant == null) return false;


        return mapCommunicant.CreateTower(position);
    }

    

    public EventHandle getPlayerMoneyAdding()
    {
        return playerCore.AddMoney;
    }

}
