using Unity.VisualScripting;
using UnityEngine;

public class EnemiesCommunicant : MonoBehaviour
{

    [SerializeField] PlayerCommunicant playerCommunicant;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public EventHandle getPlayerMoneyAdding()
    {
        return playerCommunicant.getPlayerMoneyAdding();
    }
}
