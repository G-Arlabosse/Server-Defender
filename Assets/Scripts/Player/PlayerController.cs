using UnityEngine;
using UnityEngine.Assertions;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private PlayerCore playerCore;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        if (playerCore == null)
        {
            playerCore = GetComponent<PlayerCore>();
            Assert.IsNotNull(playerCore, "PlayerCore component is missing from the GameObject.");
        }
    }

    
    private void OnSelect()
    {
        playerCore.WantToCreate();
    }

    private void OnDeselect()
    {
        playerCore.DontWantToCreate();
    }

    private void OnExit()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
        Application.Quit();
    }

    private void OnPlaceWall()
    {
        playerCore.WantToCreate();
        playerCore.CreateTower(TowerType.WALL);

    }
}
