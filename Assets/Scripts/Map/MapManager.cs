using UnityEngine;

public class MapManager : MonoBehaviour
{
    [Header("Manager components")]
    [SerializeField] private TilesManager tilesManager;

    [Space(5)]
    [Header("Mediator")]
    [SerializeField] private Mediator mediator;

    public delegate void UpdateTowerFlow();
    public static event UpdateTowerFlow OnUpdateTowerFlow;


    void Start()
    {
        if (tilesManager == null)
        {
            tilesManager = TilesManager.Instance;
        }

        if (mediator == null)
        {
            mediator = Mediator.instance;
        }
    }

    public bool CreateTower(Vector3 position)
    {

        // Can't create a tower if the TilesManager doesn't exist
        if (tilesManager == null) return false;

        if (!tilesManager.CanPlaceTowerAndPlace(position)) return false;
        
        //Mounir addition :3 l'event update flow
        OnUpdateTowerFlow?.Invoke();
        return true;
    }

    public bool CheckTile(Vector3 position)
    {
        if (tilesManager == null) return false;

        return tilesManager.CanPlaceTower(position);
    }

}
